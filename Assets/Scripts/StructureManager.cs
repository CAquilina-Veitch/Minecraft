using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StructureManager : MonoBehaviour
{
    //public string[] treeTypes = { "Tree1", "Tree2"};
    public Vector3Int[] smallTreeStem;
    public Vector3Int[] smallTreeLeaves;

    public Vector3Int[][] smallTree = new Vector3Int[2][];

    public Vector3Int[] midTreeStem;
    public Vector3Int[] midTreeLeaves;
    public Vector3Int[][] midTree = new Vector3Int[2][];
    
    public Vector3Int[][] largeTree = new Vector3Int[2][];
    
    public Vector3Int[][][] treeTypes;

    public void loadTrees()
    {
        smallTreeStem = new Vector3Int[] { Vector3Int.zero, new Vector3Int(0, 1, 0), new Vector3Int(0, 2, 0), new Vector3Int(-1, 2, 1), new Vector3Int(0, 3, 0), new Vector3Int(1, 3, 1), new Vector3Int(0, 3, -1), new Vector3Int(-1, 4, 0) };
        smallTreeLeaves = new Vector3Int[] {
            new Vector3Int(0,2,1), new Vector3Int(0,2,-1), new Vector3Int(1,2,1), new Vector3Int(1,2,0), new Vector3Int(1,2,-1), new Vector3Int(-1,2,0), new Vector3Int(-1,2,-1), new Vector3Int(2,2,0), new Vector3Int(-2,2,0), new Vector3Int(0,2,2), new Vector3Int(0,2,-2),new Vector3Int(-1,2,2),new Vector3Int(-2,2,1),
            new Vector3Int(0,3,1), new Vector3Int(-1,3,0),new Vector3Int(-1,3,1), new Vector3Int(1,3,0), new Vector3Int(1,3,-1), new Vector3Int(-1,3,0), new Vector3Int(-1,3,-1), new Vector3Int(2,3,0), new Vector3Int(2,3,1), new Vector3Int(2,3,-1), new Vector3Int(-2,3,0), new Vector3Int(0,3,2), new Vector3Int(0,3,-2),new Vector3Int(1,3,-2),new Vector3Int(-1,3,-2),new Vector3Int(1,3,2),new Vector3Int(-1,3,2),new Vector3Int(-2,3,1),new Vector3Int(-2,3,-1),
            new Vector3Int(0,4,1), new Vector3Int(0,4,-1), new Vector3Int(1,4,1),new Vector3Int(0,4,0), new Vector3Int(1,4,0), new Vector3Int(1,4,-1), new Vector3Int(-1,4,1), new Vector3Int(-1,4,-1), new Vector3Int(2,4,0), new Vector3Int(-2,4,0), new Vector3Int(0,4,2), new Vector3Int(0,4,-2),
            new Vector3Int(0,5,1), new Vector3Int(0,5,-1),new Vector3Int(-1,5,0), new Vector3Int(1,5,0), new Vector3Int(0,5,-0)
            


        };

        smallTree = new Vector3Int[2][] { smallTreeStem, smallTreeLeaves };



        midTreeStem = new Vector3Int[] { new Vector3Int(0, 0, 0), new Vector3Int(0, 1, 0), new Vector3Int(0, 2, 0), new Vector3Int(0, 3, 0), new Vector3Int(0, 4, 0), new Vector3Int(0, 5, 0), new Vector3Int(1, 3, 0), new Vector3Int(1, 3, -1), new Vector3Int(-1, 4, -1), new Vector3Int(0, 4, 1), new Vector3Int(1, 4, 1), new Vector3Int(2, 4, 1), new Vector3Int(3, 4, 1), new Vector3Int(1, 4, 2), };
        midTreeLeaves = new Vector3Int[]
        {
            new Vector3Int(1,2,0),new Vector3Int(1,2,-1),
            new Vector3Int(1,3,-2),new Vector3Int(-1,3,-1),new Vector3Int(0,3,-1),new Vector3Int(2,3,-1),new Vector3Int(-1,3,0),new Vector3Int(2,3,0),new Vector3Int(0,3,1),new Vector3Int(1,3,1),new Vector3Int(2,3,1),new Vector3Int(3,3,1),new Vector3Int(1,3,2),new Vector3Int(2,3,2),
            new Vector3Int(-1,4,-2),new Vector3Int(0,4,-2),new Vector3Int(1,4,-2),new Vector3Int(-2,4,-1),new Vector3Int(0,4,-1),new Vector3Int(1,4,-1),new Vector3Int(2,4,-1),new Vector3Int(-2,4,0),new Vector3Int(-1,4,0),new Vector3Int(1,4,0),new Vector3Int(2,4,0),new Vector3Int(3,4,0),new Vector3Int(-2,4,1),new Vector3Int(-1,4,1),new Vector3Int(4,4,1),new Vector3Int(-1,4,2),new Vector3Int(0,4,2),new Vector3Int(2,4,2),new Vector3Int(3,4,2),new Vector3Int(0,4,3),new Vector3Int(1,4,3),new Vector3Int(2,4,3),
            new Vector3Int(-1,5,-1),new Vector3Int(0,5,-1),new Vector3Int(1,5,-1),new Vector3Int(-1,5,0),new Vector3Int(1,5,0),new Vector3Int(2,5,0),new Vector3Int(-1,5,1),new Vector3Int(0,5,1),new Vector3Int(1,5,1),new Vector3Int(2,5,1),new Vector3Int(3,5,1),new Vector3Int(0,5,2),new Vector3Int(1,5,2),
            new Vector3Int(0,6,0),new Vector3Int(1,6,1),new Vector3Int(2,6,1)
        };


        midTree = new Vector3Int[2][] { midTreeStem, midTreeLeaves };



        treeTypes = new Vector3Int[][][] { smallTree, midTree };

    }
    public void Start()
    {
        loadTrees();
    }
}
