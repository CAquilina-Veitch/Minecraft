using System.Collections.Generic;
using UnityEngine;

public class ChunkController : MonoBehaviour
{
    public Vector2 chunkCoordinate;
    public Dictionary<Vector3, BlockController> blockBase = new();

    public void Initialise(Vector2 coord)
    {
        chunkCoordinate = coord;
    }

    public ChunkData Unload()
    {
        var data = new ChunkData(chunkCoordinate, blockBase);
        Destroy(gameObject);
        return data;
    }
}

public class ChunkData
{
    public Vector2 Coordinate;
    public Dictionary<Vector3, BlockData> Blocks;

    public ChunkData(Vector2 coordinate, Dictionary<Vector3, BlockController> blockBase)
    {
        Coordinate = coordinate;
        Blocks = new Dictionary<Vector3, BlockData>();
        foreach (var kvp in blockBase)
            Blocks[kvp.Key] = kvp.Value.blockData;
    }
}
