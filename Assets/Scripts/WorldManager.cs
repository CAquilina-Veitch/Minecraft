using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class WorldManager : SingletonBehaviour<WorldManager>
{
    [SerializeField] private StructureManager structures;
    [SerializeField] private ChunkMesh chunkPrefab;
    [SerializeField] private Material chunkMaterial;

    public Dictionary<Vector2, ChunkMesh> loadedChunks = new();
    public Dictionary<Vector2, ChunkMeshData> savedChunks = new();

    [SerializeField] float[] Seed;

    [SerializeField] float xzScalingMap1 = 0.05f;
    [SerializeField] float xzScalingMap2 = 0.05f;
    [SerializeField] float xzScalingMap3 = 0.01f;
    [SerializeField] int waterLevel = 20;
    [SerializeField] int treePopulation = 200;
    [SerializeField] int sandLevel = 23;
    [SerializeField] int snowLevel = 55;
    [SerializeField] int mountainYScaling = 200;

    [SerializeField] GameObject player;
    [SerializeField] Vector2 currentChunkCoord = Vector2.zero;
    Vector2 lastChunkCoord = Vector2.zero;
    [SerializeField] int renderDistance = 7;
    [SerializeField] int unloadDistance = 9;

    // Chunk loading queue
    [SerializeField] int chunksPerFrame = 2;
    private Queue<Vector2> chunkLoadQueue = new();
    private HashSet<Vector2> queuedChunks = new();

    void Start()
    {
        treePopulation = 200;
        waterLevel = 20;
        sandLevel = 23;
        snowLevel = 46;

        Seed[0] = xzScalingMap1;
        Seed[1] = Random.Range(1, 1000);
        Seed[2] = Random.Range(1, 1000);
        Seed[3] = xzScalingMap2;
        Seed[4] = Random.Range(1, 1000);
        Seed[5] = Random.Range(1, 1000);
        Seed[6] = 25;
        Seed[7] = xzScalingMap3;
        Seed[8] = Random.Range(1, 1000);
        Seed[9] = Random.Range(1, 1000);
        Seed[10] = mountainYScaling;

        structures.LoadTrees();

        // Queue initial chunks
        QueueChunksAroundPlayer();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
            Init();

        // Process queued chunks (limited per frame)
        ProcessChunkQueue();

        // Spawn player once first chunk under them is ready
        if (!player.GetComponent<PlayerScript>().hasSpawned && loadedChunks.ContainsKey(Vector2.zero))
            player.GetComponent<PlayerScript>().spawnPlayer();
    }

    void FixedUpdate()
    {
        currentChunkCoord = new Vector2(
            Mathf.FloorToInt(player.transform.position.x / 16),
            Mathf.FloorToInt(player.transform.position.z / 16)
        );

        if (lastChunkCoord != currentChunkCoord)
        {
            QueueChunksAroundPlayer();
            UnloadDistantChunks();
            lastChunkCoord = currentChunkCoord;
        }
    }

    void ProcessChunkQueue()
    {
        int processed = 0;
        while (chunkLoadQueue.Count > 0 && processed < chunksPerFrame)
        {
            var coord = chunkLoadQueue.Dequeue();
            queuedChunks.Remove(coord);

            // Skip if already loaded
            if (loadedChunks.ContainsKey(coord))
                continue;

            // Skip if too far now
            if (Vector2.Distance(coord, currentChunkCoord) > unloadDistance)
                continue;

            if (savedChunks.ContainsKey(coord))
                LoadChunk(savedChunks[coord]);
            else
                GenerateChunk(coord);

            processed++;
        }
    }

    void QueueChunksAroundPlayer()
    {
        // Sort by distance - load closest chunks first
        var chunksToQueue = new List<Vector2>();

        for (int x = -renderDistance; x <= renderDistance; x++)
        {
            for (int z = -renderDistance; z <= renderDistance; z++)
            {
                var coord = new Vector2(x, z) + currentChunkCoord;

                if (loadedChunks.ContainsKey(coord))
                    continue;
                if (queuedChunks.Contains(coord))
                    continue;

                chunksToQueue.Add(coord);
            }
        }

        // Sort by distance to player
        chunksToQueue.Sort((a, b) =>
            Vector2.Distance(a, currentChunkCoord).CompareTo(
            Vector2.Distance(b, currentChunkCoord)));

        foreach (var coord in chunksToQueue)
        {
            chunkLoadQueue.Enqueue(coord);
            queuedChunks.Add(coord);
        }
    }

    void UnloadDistantChunks()
    {
        var toUnload = new List<Vector2>();

        foreach (var coord in loadedChunks.Keys)
        {
            if (Vector2.Distance(coord, currentChunkCoord) <= unloadDistance)
                continue;
            toUnload.Add(coord);
        }

        foreach (var coord in toUnload)
        {
            savedChunks[coord] = loadedChunks[coord].Unload();
            loadedChunks.Remove(coord);
        }
    }

    void LoadChunk(ChunkMeshData data)
    {
        var chunk = Instantiate(chunkPrefab, new Vector3(data.Coordinate.x * 16, 0, data.Coordinate.y * 16), Quaternion.identity);
        chunk.GetComponent<MeshRenderer>().material = chunkMaterial;
        chunk.LoadFrom(data);
        loadedChunks[data.Coordinate] = chunk;
    }

    void Init()
    {
        // Clear existing chunks
        foreach (var chunk in loadedChunks.Values)
            if (chunk != null) Destroy(chunk.gameObject);
        loadedChunks.Clear();
        savedChunks.Clear();
        chunkLoadQueue.Clear();
        queuedChunks.Clear();

        structures.LoadTrees();
        QueueChunksAroundPlayer();
    }

    void GenerateChunk(Vector2 chunkCoord)
    {
        var chunk = Instantiate(chunkPrefab, new Vector3(chunkCoord.x * 16, 0, chunkCoord.y * 16), Quaternion.identity);
        chunk.GetComponent<MeshRenderer>().material = chunkMaterial;
        chunk.Initialise(chunkCoord);
        loadedChunks[chunkCoord] = chunk;

        for (int x = 0; x < ChunkMesh.SIZE; x++)
        {
            for (int z = 0; z < ChunkMesh.SIZE; z++)
            {
                GenerateColumn(chunk, chunkCoord, x, z);
            }
        }

        chunk.BuildMesh();
    }

    void GenerateColumn(ChunkMesh chunk, Vector2 chunkCoord, int localX, int localZ)
    {
        float worldX = chunkCoord.x * 16 + localX;
        float worldZ = chunkCoord.y * 16 + localZ;

        float y1 = Mathf.PerlinNoise((worldX * Seed[0]) + Seed[1], (worldZ * Seed[0]) + Seed[2]) * Seed[6];
        float y2 = Mathf.PerlinNoise((worldX * Seed[3]) + Seed[4], (worldZ * Seed[3]) + Seed[5]) * Seed[6];
        float y3 = Mathf.PerlinNoise((worldX * Seed[7]) + Seed[8], (worldZ * Seed[7]) + Seed[9]) * Seed[10];
        int surfaceY = (int)((y1 + y2 + y3) / 3);

        var surfaceType = surfaceY <= sandLevel ? BlockType.Sand
                        : surfaceY >= snowLevel ? BlockType.Snow
                        : BlockType.Grass;

        for (int y = 0; y <= surfaceY; y++)
        {
            BlockType type;
            if (y == surfaceY)
                type = surfaceType;
            else if (y > surfaceY - 4)
                type = BlockType.Dirt;
            else
                type = BlockType.Stone;

            chunk.SetBlock(localX, y, localZ, type);
        }

        if (surfaceY < waterLevel)
        {
            for (int y = surfaceY + 1; y <= waterLevel; y++)
                chunk.SetBlock(localX, y, localZ, BlockType.Water);
        }

        if (surfaceY > sandLevel && surfaceY < snowLevel)
        {
            if (Random.Range(0, treePopulation) == 1)
                GenerateTree(chunk, localX, surfaceY + 1, localZ);
        }
    }

    void GenerateTree(ChunkMesh chunk, int x, int y, int z)
    {
        int treeType = Random.Range(0, structures.treeTypes.Length);

        foreach (var offset in structures.treeTypes[treeType][0])
        {
            int bx = x + (int)offset.x;
            int by = y + (int)offset.y;
            int bz = z + (int)offset.z;
            if (chunk.InBounds(bx, by, bz))
                chunk.SetBlock(bx, by, bz, BlockType.Wood);
        }

        foreach (var offset in structures.treeTypes[treeType][1])
        {
            int bx = x + (int)offset.x;
            int by = y + (int)offset.y;
            int bz = z + (int)offset.z;
            if (chunk.InBounds(bx, by, bz))
                chunk.SetBlock(bx, by, bz, BlockType.Leaves);
        }
    }
}
