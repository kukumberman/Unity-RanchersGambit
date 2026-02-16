using System;
using UnityEngine;

[Serializable]
public sealed class GridPlacement3D
{
    public Vector3 Origin;
    public Vector3Int GridSize = Vector3Int.one;
    public Vector3 Pivot = new Vector3(0.5f, 0.5f, 0.5f);
    public Vector3 ChunkSize = Vector3.one * 3;
    public float Spacing = 0;

    public int TotalCount()
    {
        return GridSize.x * GridSize.y * GridSize.z;
    }

    public Vector3 GetPosition(Vector3Int grid)
    {
        return GetPosition(grid.x, grid.y, grid.z);
    }

    public Vector3 GetPosition(int x, int y, int z)
    {
        Vector3 grid = new Vector3(x, y, z);

        Vector3 step = ChunkSize + Vector3.one * Spacing;

        Vector3 pivotOffset = Vector3.Scale(GridSize, Pivot);

        Vector3 centered = grid - pivotOffset + Vector3.one * 0.5f;

        return Origin + Vector3.Scale(centered, step);
    }

    public Vector3 GetPositionWithoutPivot(int x, int y, int z)
    {
        Vector3 xyz = new Vector3(x, y, z);
        Vector3 centerOffset = Vector3.one * 0.5f;
        Vector3 gridOffset = new Vector3(
            -GridSize.x * 0.5f,
            -GridSize.y * 0.5f,
            -GridSize.z * 0.5f
        );
        Vector3 pos = gridOffset + xyz + centerOffset;
        Vector3 position = Vector3.Scale(pos, ChunkSize) + pos * Spacing;
        position += Origin;
        return position;
    }

    public Vector3 GetTotalSize()
    {
        Vector3 size = Vector3.zero;
        size.x = GridSize.x * ChunkSize.x + (GridSize.x - 1) * Spacing;
        size.y = GridSize.y * ChunkSize.y + (GridSize.y - 1) * Spacing;
        size.z = GridSize.z * ChunkSize.z + (GridSize.z - 1) * Spacing;
        return size;
    }

    public Vector3 GetCenter()
    {
        var size = GetTotalSize();

        var halfSize = size * 0.5f;

        var center = Vector3.zero;

        center.x = Mathf.Lerp(-halfSize.x, halfSize.x, 1f - Pivot.x);
        center.y = Mathf.Lerp(-halfSize.y, halfSize.y, 1f - Pivot.y);
        center.z = Mathf.Lerp(-halfSize.z, halfSize.z, 1f - Pivot.z);

        return center + Origin;
    }

    public Bounds GetBounds()
    {
        return new Bounds(GetCenter(), GetTotalSize());
    }

    public bool WorldToGrid(Vector3 worldPosition, out Vector3Int gridPosition)
    {
        gridPosition = Vector3Int.zero;

        Bounds bounds = GetBounds();

        // Outside total grid bounds
        if (!bounds.Contains(worldPosition))
            return false;

        Vector3 step = ChunkSize + Vector3.one * Spacing;
        Vector3 pivotOffset = Vector3.Scale(GridSize, Pivot);

        // Convert world → local grid space
        Vector3 local = worldPosition - Origin;

        Vector3 gridFloat = new Vector3(
            step.x != 0 ? local.x / step.x : 0f,
            step.y != 0 ? local.y / step.y : 0f,
            step.z != 0 ? local.z / step.z : 0f
        );

        // Undo centering
        gridFloat += pivotOffset;
        gridFloat -= Vector3.one * 0.5f;

        // IMPORTANT: Round to nearest cell (not Floor)
        int x = Mathf.RoundToInt(gridFloat.x);
        int y = Mathf.RoundToInt(gridFloat.y);
        int z = Mathf.RoundToInt(gridFloat.z);

        // Clamp to valid grid range
        x = Mathf.Clamp(x, 0, GridSize.x - 1);
        y = Mathf.Clamp(y, 0, GridSize.y - 1);
        z = Mathf.Clamp(z, 0, GridSize.z - 1);

        gridPosition = new Vector3Int(x, y, z);
        return true;
    }
}
