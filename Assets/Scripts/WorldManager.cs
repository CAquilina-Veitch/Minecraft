using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class WorldManager : SingletonBehaviour<WorldManager>
{
    [SerializeField] private StructureManager structures;
    [SerializeField] private BlockController blockPrefab;
    [SerializeField] ChunkController chunkControllerPrefab;

    public Dictionary<Vector2, ChunkController> loadedChunks = new();
    public Dictionary<Vector2, ChunkData> savedChunks = new();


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
    [SerializeField] Vector3 currentInChunkCoord = Vector3.zero;
    [SerializeField] int renderDistance = 7;
    
    // Start is called before the first frame update
    void Start()
    {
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

        if (lastChunkCoord != currentChunkCoord)
        {
            loadChunks();
            checkLoaded();
            lastChunkCoord = currentChunkCoord;
        }

    }
    void checkLoaded()
    {
        var toUnload = new List<Vector2>();

        foreach (var coord in loadedChunks.Keys)
        {
            if (Vector2.Distance(coord, currentChunkCoord) <= renderDistance)
                continue;
            toUnload.Add(coord);
        }

        foreach (var coord in toUnload)
        {
            savedChunks[coord] = loadedChunks[coord].Unload();
            loadedChunks.Remove(coord);
        }
    }

    void loadChunks()
    {
        for (int x = -renderDistance; x <= renderDistance; x++)
        {
            for (int z = -renderDistance; z <= renderDistance; z++)
            {
                var coord = new Vector2(x, z) + currentChunkCoord;

                if (loadedChunks.ContainsKey(coord))
                    continue;

                if (savedChunks.ContainsKey(coord))
                    loadChunk(savedChunks[coord]);
                else
                    generateChunk(coord);
            }
        }
    }
    void loadChunk(ChunkData data)
    {
        var chunk = Instantiate(chunkControllerPrefab, data.Coordinate * 16, Quaternion.identity);
        chunk.Initialise(data.Coordinate);
        loadedChunks[data.Coordinate] = chunk;

        foreach (var blockData in data.Blocks.Values)
            setBlock(data.Coordinate, blockData);
    }

    void init()
    {
        structures.LoadTrees();

        int width = renderDistance;

        for (int x = -width; x <= width; x++)
            for (int y = -width; y <= width; y++) 
                generateChunk(new Vector2(x, y));
        player.GetComponent<PlayerScript>().spawnPlayer();

    }

    void generateChunk(Vector2 chunkCoord)
    {
        var chunk = Instantiate(chunkControllerPrefab, chunkCoord * 16, Quaternion.identity);
        chunk.Initialise(chunkCoord);
        loadedChunks[chunkCoord] = chunk;

        for (int z = 0; z < 16; z++)
            for (int x = 0; x < 16; x++)
                generateGrass(chunkCoord, new Vector3(x, 0, z));
    }
    public void generateGrass(Vector2 chunkCoord, Vector3 inChunkCoord)
    {
        Vector3 coord = inChunkCoord+new Vector3(chunkCoord.x*16,0,chunkCoord.y*16);
        
        float y1 = Mathf.PerlinNoise((coord.x * Seed[0])+Seed[1], (coord.z * Seed[0])+Seed[2])*Seed[6];
        float y2 = Mathf.PerlinNoise((coord.x * Seed[3]) + Seed[4], (coord.z * Seed[3]) + Seed[5])*Seed[6];
        float y3 = Mathf.PerlinNoise((coord.x * Seed[7]) + Seed[8], (coord.z * Seed[7]) + Seed[9]) * Seed[10];
        float y = (y1 + y2 + y3)/3;
        coord.y = (int)y;

        var type = coord.y <= sandLevel ? BlockType.Sand
                 : coord.y >= snowLevel ? BlockType.Snow
                 : BlockType.Grass;

        setBlock(chunkCoord, new BlockData(coord, type));

        if (coord.y <= waterLevel)
            generateWater(chunkCoord, coord);
        
        if(coord.y > sandLevel) 
            generateTrees(chunkCoord,coord);
        
    }
    public void generateWater(Vector2 chunkCoord, Vector3 coord)
    {
        for (int y = (int)coord.y + 1; y <= waterLevel; y++)
            setBlock(chunkCoord, new BlockData(new Vector3(coord.x, y, coord.z), BlockType.Water));
    }
    public void generateTrees(Vector2 chunkCoord,Vector3 coord)
    {
        Vector3 treeBase = coord + Vector3.up;
        int randomIsTree = Random.Range(0, treePopulation);
        if (randomIsTree == 1) 
            generateTree(chunkCoord, treeBase, Random.Range(0,structures.treeTypes.Length));
    }
    public void generateTree(Vector2 chunkCoord, Vector3 treeBase, int treeType)
    {
        for (int i = 0; i < structures.treeTypes[treeType][0].Length; i++)
            setBlock(chunkCoord, new BlockData(treeBase + structures.treeTypes[treeType][0][i], BlockType.Wood));
        for (int i = 0; i < structures.treeTypes[treeType][1].Length; i++)
            setBlock(chunkCoord, new BlockData(treeBase + structures.treeTypes[treeType][1][i], BlockType.Leaves));
    }

    public void setBlock(Vector2 chunkCoord, BlockData blockData)
    {
        var chunk = loadedChunks[chunkCoord];
        var block = Instantiate(blockPrefab, blockData.Coordinates, Quaternion.identity, chunk.transform);
        block.Initialise(blockData);
        chunk.blockBase[blockData.Coordinates] = block;
    }
}
