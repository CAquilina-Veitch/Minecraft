using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockScript : MonoBehaviour
{
    public Vector3 Coordinates;
    public BlockManager blockManager;
    [SerializeField] private MeshRenderer meshRender;

    // Start is called before the first frame update
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void init(string Type)
    {
        meshRender.material = blockManager.BlockMaterial(Type);
        transform.name = $"{meshRender.material.name} Block at {Coordinates}";
        transform.name = transform.name.Replace("(Instance) ", "").Trim();

    }
}
