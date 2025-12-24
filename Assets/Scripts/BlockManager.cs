using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockManager : SingletonBehaviour<BlockManager>
{
    public ValuePairDictionary<BlockType, Material> blockDictionary = new();
    public Material GetMaterial(BlockType blockType)
    {
        blockDictionary.TryGetValue(blockType, out var material);
        return material;
    }
}

public enum BlockType
{
    Air = 0,
    Grass = 1,
    Dirt = 2,
    Stone = 3,
    Wood = 4,
    Leaves = 5,
    Water = 6,
    Sand = 7,
    Snow = 8,
}