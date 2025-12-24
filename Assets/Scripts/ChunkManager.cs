using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkManager : MonoBehaviour
{
    public Vector2 chunkCoordinate;
    public Dictionary<Vector3, GameObject> blockBase;


    // Start is called before the first frame update

    public void init()
    {
        blockBase = new Dictionary<Vector3, GameObject>();
    }

    public void unload()
    {
        GameObject.Find("WorldManager").GetComponent<WorldManagerScript>().chunkBase[chunkCoordinate] = this.gameObject.GetComponent<ChunkManager>(); ;
    }
    public void load()
    {

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
