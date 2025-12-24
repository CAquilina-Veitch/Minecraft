using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject BlockObject;

    //public Dictionary<Vector3, GameObject> blockBase;
    //public Dictionary<Vector2, Dictionary<Vector3, GameObject>> chunkBase;

    //chunkbase 2

    public Dictionary<Vector2, ChunkManager> chunkBase;

    [SerializeField] GameObject chunkManagerObject;

    [SerializeField]  float[] Seed;

    [SerializeField] float xzScalingMap1 = 0.05f;
    [SerializeField] float xzScalingMap2 = 0.05f;
    [SerializeField] float xzScalingMap3 = 0.01f;
    [SerializeField] int waterLevel = 20;
    [SerializeField] int treePopulation = 200;
    [SerializeField] int sandLevel = 23;
    [SerializeField] int snowLevel = 55;
    [SerializeField] int mountainYScaling = 200;

    [SerializeField] private StructureManager structures;

    [SerializeField] GameObject player;
    [SerializeField] Vector2 currentChunkCoord = Vector2.zero;
    Vector2 lastChunkCoord = Vector2.zero;
    [SerializeField] Vector3 currentInChunkCoord = Vector3.zero;
    [SerializeField] int renderDistance =  7;
    public List<Vector2> currentLoadedChunks;
    
    // Start is called before the first frame update
    void Start()
    {
        chunkBase = new Dictionary<Vector2, ChunkManager>();

        structures = GetComponent<StructureManager>();

        treePopulation = 200;
        waterLevel = 20;
        sandLevel = 23;
        snowLevel = 46;
        //xz scaling of map 1

        Seed[0]= xzScalingMap1;

        //translation of map 1
        Seed[1] = Random.Range(1, 1000);
        Seed[2] = Random.Range(1, 1000);

        //xz scaling of map 2
        Seed[3] = xzScalingMap2;
        
        //translation of map 2
        Seed[4] = Random.Range(1, 1000);
        Seed[5] = Random.Range(1, 1000);

        //y scaling of maps 1 and 2
        Seed[6] = 25;

        //xz scaling of map 3
        Seed[7] = xzScalingMap3;

        //translation of map 3
        Seed[8] = Random.Range(1, 1000);
        Seed[9] = Random.Range(1, 1000);
        //y scaling of map 3
        Seed[10] = mountainYScaling;


        //final seed
        Debug.LogError($"Seed:{Seed[0]},{Seed[1]},{Seed[2]},{Seed[3]},{Seed[4]},{Seed[5]},{Seed[6]},{Seed[7]},{Seed[8]},{Seed[9]},{Seed[10]}");

        init();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
        {
            init();
        }
        if (Input.GetKey(KeyCode.U))
        {
            GameObject[] blocks = GameObject.FindGameObjectsWithTag("Block");
            foreach(GameObject block in blocks)
            {
                Destroy(block);
            }
        }

        
    }
    private void FixedUpdate()
    {
        
        
        currentChunkCoord = new Vector2((int)(player.transform.position.x / 16),(int)(player.transform.position.z/16));
        currentInChunkCoord = new Vector2(player.transform.position.x % 16, player.transform.position.z%16);
        Debug.Log($"{currentChunkCoord} at {currentInChunkCoord}");

        if (lastChunkCoord != currentChunkCoord)
        {
            Debug.LogError(chunkBase[currentChunkCoord]);
            //chunkBase.TryGetValue(currentChunkCoord,out var);
            loadChunks();

            checkLoaded(lastChunkCoord);

            lastChunkCoord = currentChunkCoord;
        }

    }
    void checkLoaded(Vector2 was)
    {
        int rd = renderDistance;
        Vector2 ccc = currentChunkCoord;

        foreach(Vector2 chunk in currentLoadedChunks)
        {
            if(Mathf.Abs(chunk.x-ccc.x) <= rd&& Mathf.Abs(chunk.y - ccc.y) <= rd)
            {
                //chunk is still there :)
            }
            else
            {
                //unload the chunk @ 'chunk'
                chunkBase[chunk].unload();
                // remove 'chunk' from "current loaded chunks"
                currentLoadedChunks.Remove(chunk);
            }
        }


        //currentLoadedChunks
    }

    void loadChunks()
    {
        int width = renderDistance;
        for (int x = -width; x <= width; x++)
        {
            for (int z = -width; z <= width; z++)
            {
                if (chunkBase.ContainsKey(new Vector2(x, z) + currentChunkCoord))
                {
                    loadChunk(chunkBase[new Vector2(x, z) + currentChunkCoord], new Vector2(x, z) + currentChunkCoord);
                }
                else
                {
                    generateChunk(new Vector2(x, z) + currentChunkCoord);
                }

                //Debug.LogError(chunkBase[new Vector2(x, z) + currentChunkCoord]);
                
            }
        }

    }
    void loadChunk(ChunkManager chunkBlockBase,Vector2 chunkCoord)
    {
        GameObject chunkManager = Instantiate(chunkManagerObject, chunkCoord*16, Quaternion.identity/*, transform*/);
        chunkManager.name = $"chunkManager at {chunkCoord}";

        Dictionary<Vector3, GameObject>.KeyCollection keys = chunkBlockBase.blockBase.Keys;
        foreach(Vector3 i in keys)
        {
            spawnBlock(chunkBlockBase.blockBase[i], i, chunkCoord);
        }



        /*int zsize = 16, xsize = 16;

        for (int z = 0; z < zsize; z++)
        {
            for (int x = 0; x < xsize; x++)
            {
                for(int y = 64; y> 10; y--)
                {

                }

                //loadblock(currentChunkPos, new Vector3(x, 0, z));
            }
        }*/
    }

    void init()
    {
        structures.loadTrees();

        int width = renderDistance;

        for (int x = -width; x <= width; x++)
        {
            for (int y = -width; y <= width; y++)
            {
                generateChunk(new Vector2(x, y));
            }
        }
        player.GetComponent<PlayerScript>().spawnPlayer();

    }

    void generateChunk(Vector2 chunkCoord)
    {
        GameObject chunkManager = Instantiate(chunkManagerObject, chunkCoord * 16, Quaternion.identity);
        chunkManager.GetComponent<ChunkManager>().chunkCoordinate = chunkCoord;


        int zsize = 16, xsize = 16;
        Dictionary<Vector3, GameObject> blockbase = new Dictionary<Vector3, GameObject>();
        chunkManager.GetComponent<ChunkManager>().init();
        
        chunkBase[chunkCoord] = chunkManager.GetComponent<ChunkManager>();



        for (int z = 0; z < zsize; z++)
        {
            for(int x =0; x< xsize; x++)
            {
                
                generateGrass(chunkCoord, new Vector3(x, 0, z));
            }
        }

    }
    public void generateGrass(Vector2 chunkCoord,Vector3 inChunkCoord)
    {
        Vector3 coord = inChunkCoord+new Vector3(chunkCoord.x*16,0,chunkCoord.y*16);


        float y1 = Mathf.PerlinNoise((coord.x * Seed[0])+Seed[1], (coord.z * Seed[0])+Seed[2])*Seed[6];
        float y2 = Mathf.PerlinNoise((coord.x * Seed[3]) + Seed[4], (coord.z * Seed[3]) + Seed[5])*Seed[6];
        float y3 = Mathf.PerlinNoise((coord.x * Seed[7]) + Seed[8], (coord.z * Seed[7]) + Seed[9]) * Seed[10];
        float y = (y1 + y2 + y3)/3;
        coord.y = (int)y;



        if (coord.y <= sandLevel)
        {
            setBlock(chunkCoord, coord, "sand");
        }
        else if(coord.y >= snowLevel)
        {
            setBlock(chunkCoord, coord, "snow");
        }
        else
        {
            setBlock(chunkCoord, coord, "grass");
        }

        if (coord.y <= waterLevel)
        {
            generateWater(chunkCoord, coord);
        }else if(coord.y > sandLevel)
        {
            generateTrees(chunkCoord,coord);
        }
        


    }
    public void generateWater(Vector2 chunkCoord, Vector3 coord)
    {
        for(int y = (int)coord.y+1; y <= waterLevel; y++)
        {
            setBlock(chunkCoord, new Vector3(coord.x, y, coord.z), "water");
            Debug.LogWarning(y);
        }
    }
    public void generateTrees(Vector2 chunkCoord,Vector3 coord)
    {
        Vector3 treeBase = coord + Vector3.up;
        int x =Random.Range(0, treePopulation);
        if (x == 1)
        {
            generateTree(chunkCoord, treeBase, Random.Range(0,structures.treeTypes.Length));

        }
    }
    public void generateTree(Vector2 chunkCoord, Vector3 treeBase,int treeType)
    {
        //structures.loadtrees;
        Debug.Log($"Tree {treeType} of length ");
        for (int i = 0; i < structures.treeTypes[treeType][0].Length; i++)
        {
            setBlock(chunkCoord, treeBase + structures.treeTypes[treeType][0][i], "wood");
        }
        for (int i = 0; i < structures.treeTypes[treeType][1].Length; i++)
        {
            setBlock(chunkCoord, treeBase + structures.treeTypes[treeType][1][i], "leaves");
        }
        
    }

    public void setBlock(Vector2 chunkCoord,Vector3 coord, string blockType)
    {
        Dictionary<Vector3, GameObject> blockbase = chunkBase[chunkCoord].blockBase;

        GameObject chunkManager = chunkBase[chunkCoord].gameObject;

        GameObject spawnedBlock = Instantiate(BlockObject, coord, Quaternion.identity,chunkManager.transform);

        spawnedBlock.GetComponent<BlockScript>().blockManager = this.gameObject.GetComponent<BlockManager>();
        spawnedBlock.GetComponent<BlockScript>().Coordinates = coord;
        spawnedBlock.GetComponent<BlockScript>().init(blockType);
        
        chunkBase[chunkCoord].blockBase[coord] = spawnedBlock;

    }
    public void spawnBlock(GameObject block, Vector3 coord, Vector2 chunkCoord)
    {
        Dictionary<Vector3, GameObject> blockbase = chunkBase[chunkCoord].blockBase;

        GameObject chunkManager = chunkBase[chunkCoord].gameObject;

        GameObject spawnedBlock = Instantiate(block, coord, Quaternion.identity,chunkManager.transform);

        chunkBase[chunkCoord].blockBase[coord] = spawnedBlock;
    }
}
