using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class ChunkMesh : MonoBehaviour
{
    public const int SIZE = 16;
    public const int HEIGHT = 64;

    public Vector2 chunkCoord;

    // Block data stored in 3D array - no GameObjects!
    public BlockType[,,] blocks = new BlockType[SIZE, HEIGHT, SIZE];

    private MeshFilter meshFilter;
    private MeshCollider meshCollider;

    private List<Vector3> vertices = new();
    private List<int> triangles = new();
    private List<Vector2> uvs = new();
    private List<Color> colors = new();

    // Block type to color mapping
    private static readonly Dictionary<BlockType, Color> blockColors = new()
    {
        { BlockType.Air, Color.clear },
        { BlockType.Grass, new Color(0.2f, 0.8f, 0.2f) },      // Green
        { BlockType.Dirt, new Color(0.6f, 0.4f, 0.2f) },       // Brown
        { BlockType.Stone, new Color(0.5f, 0.5f, 0.5f) },      // Gray
        { BlockType.Wood, new Color(0.6f, 0.3f, 0.1f) },       // Dark brown
        { BlockType.Leaves, new Color(0.1f, 0.6f, 0.1f) },     // Dark green
        { BlockType.Water, new Color(0.2f, 0.4f, 0.9f, 0.7f) }, // Blue (semi-transparent)
        { BlockType.Sand, new Color(0.9f, 0.85f, 0.5f) },      // Yellow
        { BlockType.Snow, new Color(0.95f, 0.95f, 1f) },       // White
    };

    void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshCollider = GetComponent<MeshCollider>();
    }

    public void Initialise(Vector2 coord)
    {
        chunkCoord = coord;
        // Clear blocks array
        blocks = new BlockType[SIZE, HEIGHT, SIZE];
    }

    public ChunkMeshData Unload()
    {
        var data = new ChunkMeshData(chunkCoord, blocks);
        Destroy(gameObject);
        return data;
    }

    public void LoadFrom(ChunkMeshData data)
    {
        chunkCoord = data.Coordinate;
        blocks = data.Blocks;
        BuildMesh();
    }

    public void SetBlock(int x, int y, int z, BlockType type)
    {
        if (InBounds(x, y, z))
            blocks[x, y, z] = type;
    }

    public BlockType GetBlock(int x, int y, int z)
    {
        if (InBounds(x, y, z))
            return blocks[x, y, z];
        return BlockType.Air;
    }

    public bool InBounds(int x, int y, int z)
    {
        return x >= 0 && x < SIZE && y >= 0 && y < HEIGHT && z >= 0 && z < SIZE;
    }

    // Call this after setting all blocks
    public void BuildMesh()
    {
        vertices.Clear();
        triangles.Clear();
        uvs.Clear();
        colors.Clear();

        for (int x = 0; x < SIZE; x++)
        {
            for (int y = 0; y < HEIGHT; y++)
            {
                for (int z = 0; z < SIZE; z++)
                {
                    var blockType = blocks[x, y, z];
                    if (blockType == BlockType.Air)
                        continue;

                    // Only add faces that are exposed to air
                    if (IsAir(x, y + 1, z)) AddFace(x, y, z, Vector3.up, blockType);
                    if (IsAir(x, y - 1, z)) AddFace(x, y, z, Vector3.down, blockType);
                    if (IsAir(x + 1, y, z)) AddFace(x, y, z, Vector3.right, blockType);
                    if (IsAir(x - 1, y, z)) AddFace(x, y, z, Vector3.left, blockType);
                    if (IsAir(x, y, z + 1)) AddFace(x, y, z, Vector3.forward, blockType);
                    if (IsAir(x, y, z - 1)) AddFace(x, y, z, Vector3.back, blockType);
                }
            }
        }

        var mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs.ToArray();
        mesh.colors = colors.ToArray();
        mesh.RecalculateNormals();

        meshFilter.mesh = mesh;
        meshCollider.sharedMesh = mesh;
    }

    bool IsAir(int x, int y, int z)
    {
        // Treat out-of-bounds as air (so chunk edges render)
        if (!InBounds(x, y, z))
            return true;
        return blocks[x, y, z] == BlockType.Air;
    }

    void AddFace(int x, int y, int z, Vector3 direction, BlockType blockType)
    {
        int vertexIndex = vertices.Count;

        // Get the 4 corners of this face
        Vector3[] faceVerts = GetFaceVertices(x, y, z, direction);
        vertices.AddRange(faceVerts);

        // Two triangles make a quad (reversed winding for correct normals)
        triangles.Add(vertexIndex);
        triangles.Add(vertexIndex + 2);
        triangles.Add(vertexIndex + 1);
        triangles.Add(vertexIndex);
        triangles.Add(vertexIndex + 3);
        triangles.Add(vertexIndex + 2);

        // Simple UVs
        uvs.Add(new Vector2(0, 0));
        uvs.Add(new Vector2(1, 0));
        uvs.Add(new Vector2(1, 1));
        uvs.Add(new Vector2(0, 1));

        // Add color for each vertex (4 verts per face)
        var color = blockColors.GetValueOrDefault(blockType, Color.magenta);
        colors.Add(color);
        colors.Add(color);
        colors.Add(color);
        colors.Add(color);
    }

    Vector3[] GetFaceVertices(int x, int y, int z, Vector3 dir)
    {
        Vector3 pos = new Vector3(x, y, z);

        if (dir == Vector3.up)
            return new[] {
                pos + new Vector3(0, 1, 0),
                pos + new Vector3(1, 1, 0),
                pos + new Vector3(1, 1, 1),
                pos + new Vector3(0, 1, 1)
            };
        if (dir == Vector3.down)
            return new[] {
                pos + new Vector3(0, 0, 1),
                pos + new Vector3(1, 0, 1),
                pos + new Vector3(1, 0, 0),
                pos + new Vector3(0, 0, 0)
            };
        if (dir == Vector3.right)
            return new[] {
                pos + new Vector3(1, 0, 0),
                pos + new Vector3(1, 0, 1),
                pos + new Vector3(1, 1, 1),
                pos + new Vector3(1, 1, 0)
            };
        if (dir == Vector3.left)
            return new[] {
                pos + new Vector3(0, 0, 1),
                pos + new Vector3(0, 0, 0),
                pos + new Vector3(0, 1, 0),
                pos + new Vector3(0, 1, 1)
            };
        if (dir == Vector3.forward)
            return new[] {
                pos + new Vector3(1, 0, 1),
                pos + new Vector3(0, 0, 1),
                pos + new Vector3(0, 1, 1),
                pos + new Vector3(1, 1, 1)
            };
        // Back
        return new[] {
            pos + new Vector3(0, 0, 0),
            pos + new Vector3(1, 0, 0),
            pos + new Vector3(1, 1, 0),
            pos + new Vector3(0, 1, 0)
        };
    }

    // Convert world hit point to block coordinates
    public static Vector3Int WorldToBlock(Vector3 hitPoint, Vector3 hitNormal)
    {
        // Offset slightly into the block (opposite of normal)
        Vector3 blockCenter = hitPoint - hitNormal * 0.5f;
        return new Vector3Int(
            Mathf.FloorToInt(blockCenter.x),
            Mathf.FloorToInt(blockCenter.y),
            Mathf.FloorToInt(blockCenter.z)
        );
    }

    // Get position to place a new block (adjacent to hit)
    public static Vector3Int GetPlacePosition(Vector3 hitPoint, Vector3 hitNormal)
    {
        Vector3 placePos = hitPoint + hitNormal * 0.5f;
        return new Vector3Int(
            Mathf.FloorToInt(placePos.x),
            Mathf.FloorToInt(placePos.y),
            Mathf.FloorToInt(placePos.z)
        );
    }
}

public class ChunkMeshData
{
    public Vector2 Coordinate;
    public BlockType[,,] Blocks;

    public ChunkMeshData(Vector2 coordinate, BlockType[,,] blocks)
    {
        Coordinate = coordinate;
        // Copy the array so changes don't affect saved data
        Blocks = (BlockType[,,])blocks.Clone();
    }
}
