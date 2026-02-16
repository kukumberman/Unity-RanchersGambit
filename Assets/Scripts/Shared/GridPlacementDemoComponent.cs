using UnityEngine;

public class GridPlacementDemoComponent : MonoBehaviour
{
    [SerializeField]
    private GridPlacement3D _gridPlacement = new();

    [Header("Debug")]
    [SerializeField]
    private Transform _point;

    [SerializeField]
    private bool _drawWorldToGrid;

    [SerializeField]
    private float _sphereRadius;

    private Grid3D _grid = new();

    private void OnDrawGizmos()
    {
        UpdateProps();

        var size = _gridPlacement.ChunkSize;

        var length = _gridPlacement.TotalCount();

        for (int i = 0; i < length; i++)
        {
            var gridPos = _grid.IndexToGrid(i);
            var worldPos = _gridPlacement.GetPosition(gridPos);
            var center = worldPos;
            Gizmos.DrawWireCube(center, size);
        }

        var bounds = _gridPlacement.GetBounds();

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(bounds.center, bounds.size + Vector3.one * 1e-1f);

        if (_point != null && _drawWorldToGrid)
        {
            var worldPos = _point.position;

            if (_gridPlacement.WorldToGrid(worldPos, out var gridPos))
            {
                var worldPosSnap = _gridPlacement.GetPosition(gridPos);
                var center = worldPosSnap;

                Gizmos.color = Color.green;
                Gizmos.DrawSphere(center, _sphereRadius);
            }

            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(worldPos, _sphereRadius);
        }
    }

    public void UpdateProps()
    {
        var origin = transform.position;
        _gridPlacement.Origin = origin;

        _grid.GridSize = _gridPlacement.GridSize;
    }

    public GridPlacementDemoComponent WithHorizontal(int x)
    {
        _gridPlacement.GridSize.x = x;

        return this;
    }
}
