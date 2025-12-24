using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockController : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRender;
    public BlockData blockData;

    public void Initialise(BlockData newData)
    {
        blockData = newData;
        meshRender.material = BlockManager.Instance.GetMaterial(blockData.BlockType);
        transform.name = $"{meshRender.material.name} Block at {blockData.Coordinates}".Replace("(Instance) ", "").Trim();
    }
}

public class BlockData
{
    public BlockType BlockType;
    public Vector3 Coordinates;

    public BlockData(Vector3 coordinates, BlockType type)
    {
        Coordinates = coordinates;
        BlockType = type;
    }
}
