using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockManager : MonoBehaviour
{
    public Dictionary<string, int> blockList;

    public Material[] blockMaterial;

    // Start is called before the first frame update
    void Start()
    {
        blockList = new Dictionary<string, int>();
        blockList.Add("grass", 0);
        blockList.Add("dirt", 1);
        blockList.Add("stone", 2);
        blockList.Add("wood", 3);
        blockList.Add("leaves", 4);
        blockList.Add("water", 5);
        blockList.Add("sand", 6);
        blockList.Add("snow", 7);



    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public Material BlockMaterial(string blockType)
    {
        blockList.TryGetValue(blockType, out var material);
        return blockMaterial[material];
    }
    
}
