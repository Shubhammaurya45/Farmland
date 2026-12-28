using System;
using UnityEngine;

[Flags]
public enum NeighborFlags
{
    None = 0,
    Front = 1,
    Right = 2,
    Back = 4,
    Left = 8,
}

public enum ChunkShape
{
    None,
    TopRight,
    BottomRight,
    BottomLeft,
    TopLeft,
    Top,
    Right,
    Bottom,
    Left,
    Four,
}

public class WorldManager : MonoBehaviour
{
    [SerializeField]
    private Transform world;

    [Header("Grid Settings")]
    [SerializeField, Min(1)]
    private int gridSize = 1;

    [SerializeField, Min(1)]
    private int gridScale = 1;

    private Chunks[,] grid;

    private void OnEnable()
    {
        Chunks.onChunkUnlock += ChunkUnlockCallBack;
    }

    private void OnDisable()
    {
        Chunks.onChunkUnlock -= ChunkUnlockCallBack;
    }

    private void Start()
    {
        if (world == null || gridSize <= 0 || gridScale <= 0)
        {
            Debug.LogError("Assign World and set Grid Size / Grid Scale above zero.", this);
            enabled = false;
            return;
        }

        InitializeWorld();
    }

    private void ChunkUnlockCallBack()
    {
        InitializeChunkWall();
        UpdateGridRender();
    }

    private void InitializeWorld()
    {
        ChunkSaveManager chunkSaveManager = ChunkSaveManager.Instance != null
            ? ChunkSaveManager.Instance
            : FindFirstObjectByType<ChunkSaveManager>();

        for (int i = 0; i < world.childCount; i++)
        {
            Chunks chunk = world.GetChild(i).GetComponent<Chunks>();
            if (chunk == null)
                continue;

            if (chunkSaveManager != null)
                chunkSaveManager.RegisterChunk(chunk);
        }
        InitializeGrid();
        UpdateGridRender();
        InitializeChunkWall();
    }

    private void InitializeGrid()
    {
        grid = new Chunks[gridSize, gridSize];
        for (int i = 0; i < world.childCount; i++)
        {
            Chunks chunk = world.GetChild(i).GetComponent<Chunks>();

            if (chunk == null)
                continue;

            Vector3 pos = chunk.transform.position;

            Vector2Int chunkGridPosition = new Vector2Int(
                Mathf.FloorToInt(pos.x / gridScale),
                Mathf.FloorToInt(pos.z / gridScale)
            );

            chunkGridPosition += new Vector2Int(gridSize / 2, gridSize / 2);

            if (!IsGridPositionValid(chunkGridPosition.x, chunkGridPosition.y))
            {
                Debug.LogWarning(
                    $"Chunk '{chunk.name}' maps to {chunkGridPosition}, outside the {gridSize}x{gridSize} grid. Increase gridSize or check its position.",
                    chunk
                );
                continue;
            }

            grid[chunkGridPosition.x, chunkGridPosition.y] = chunk;
        }
    }

    private void UpdateGridRender()
    {
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                Chunks chunk = grid[i, j];

                if (chunk == null || chunk.IsChunkUnlocked())
                    continue;

                Chunks frontChunk = IsGridPositionValid(i, j + 1) ? grid[i, j + 1] : null;
                Chunks rightChunk = IsGridPositionValid(i + 1, j) ? grid[i + 1, j] : null;
                Chunks backChunk = IsGridPositionValid(i, j - 1) ? grid[i, j - 1] : null;
                Chunks leftChunk = IsGridPositionValid(i - 1, j) ? grid[i - 1, j] : null;

                if (frontChunk != null && frontChunk.IsChunkUnlocked())
                    chunk.DisplayLockedElement();
                else if (rightChunk != null && rightChunk.IsChunkUnlocked())
                    chunk.DisplayLockedElement();
                else if (backChunk != null && backChunk.IsChunkUnlocked())
                    chunk.DisplayLockedElement();
                else if (leftChunk != null && leftChunk.IsChunkUnlocked())
                    chunk.DisplayLockedElement();
            }
        }
    }

    private void InitializeChunkWall()
    {
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                Chunks chunk = grid[i, j];

                if (chunk == null)
                    continue;

                if (!chunk.IsChunkUnlocked())
                {
                    chunk.UpdateWalls((int)NeighborFlags.None);
                    continue;
                }

                int configuration = (int)GetWallConfiguration(i, j);
                chunk.UpdateWalls(configuration);
            }
        }
    }

    private NeighborFlags GetWallConfiguration(int i, int j)
    {
        NeighborFlags configuration = NeighborFlags.None;

        if (!IsNeighborUnlocked(i, j + 1))
            configuration |= NeighborFlags.Front;

        if (!IsNeighborUnlocked(i + 1, j))
            configuration |= NeighborFlags.Right;

        if (!IsNeighborUnlocked(i, j - 1))
            configuration |= NeighborFlags.Back;

        if (!IsNeighborUnlocked(i - 1, j))
            configuration |= NeighborFlags.Left;

        return configuration;
    }

    private bool IsNeighborUnlocked(int i, int j)
    {
        if (!IsGridPositionValid(i, j))
            return false;

        Chunks neighbor = grid[i, j];

        if (neighbor == null)
            return false;

        if (!neighbor.gameObject.activeInHierarchy)
            return false;

        return neighbor.IsChunkUnlocked();
    }

    private bool IsGridPositionValid(int x, int y) =>
        x >= 0 && x < gridSize && y >= 0 && y < gridSize;
}
