using UnityEngine;

public class BlockInteraction : MonoBehaviour
{
    [SerializeField] float reachDistance = 5f;
    [SerializeField] Transform cameraTransform;
    [SerializeField] BlockType blockToPlace = BlockType.Dirt;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left click = mine
            TryMineBlock();

        if (Input.GetMouseButtonDown(1)) // Right click = place
            TryPlaceBlock();
    }

    void TryMineBlock()
    {
        if (!Physics.Raycast(cameraTransform.position, cameraTransform.forward, out var hit, reachDistance))
            return;

        var chunk = hit.collider.GetComponent<ChunkMesh>();
        if (chunk == null) return;

        Vector3Int blockPos = ChunkMesh.WorldToBlock(hit.point, hit.normal);

        int localX = blockPos.x - (int)chunk.transform.position.x;
        int localY = blockPos.y;
        int localZ = blockPos.z - (int)chunk.transform.position.z;

        chunk.SetBlock(localX, localY, localZ, BlockType.Air);
        chunk.BuildMesh();
    }

    void TryPlaceBlock()
    {
        if (!Physics.Raycast(cameraTransform.position, cameraTransform.forward, out var hit, reachDistance))
            return;

        var chunk = hit.collider.GetComponent<ChunkMesh>();
        if (chunk == null) return;

        Vector3Int placePos = ChunkMesh.GetPlacePosition(hit.point, hit.normal);

        int localX = placePos.x - (int)chunk.transform.position.x;
        int localY = placePos.y;
        int localZ = placePos.z - (int)chunk.transform.position.z;

        // Check bounds
        if (!chunk.InBounds(localX, localY, localZ))
            return;

        chunk.SetBlock(localX, localY, localZ, blockToPlace);
        chunk.BuildMesh();
    }
}
