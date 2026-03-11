using UnityEngine;

public class BlockSpawnerSimple : MonoBehaviour 
{
    [Header("Prefab")]
    public GameObject blockPrefab;

    [Header("Spawn Area (world units)")]
    public float leftX = -9f;
    public float rightX = 9f;
    public float topY = 6f;

    [Header("Grid")]
    public int rows = 3;
    public int cols = 12;
    public float spacingX = 1.4f;
    public float spacingY = 0.8f;

    [Header("Random")]
    [Range(0f, 1f)]
    public float spawnChance = 0.8f; // 0.8 = 80% of spots spawn blocks

    void Start()
    {
        SpawnBlocks();
    }

    void SpawnBlocks()
    {
        if (blockPrefab == null)
        {
            Debug.LogError("Assign blockPrefab in Inspector.");
            return;
        }

        float width = rightX - leftX;

        // Center the grid between leftX and rightX
        float gridWidth = (cols) * spacingX;
        float startX = leftX + (width - gridWidth) / 2f;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // Randomly skip some blocks to form patterns
                if (Random.value > spawnChance)
                    continue;

                float x = startX + c * spacingX;
                float y = topY - r * spacingY;
                //Quaternion.Euler(0, 0, 45f) to spawn blocks rotated 45degrees
                Instantiate(blockPrefab, new Vector3(x, y, 0f), Quaternion.identity);
            }
        }
    }
}