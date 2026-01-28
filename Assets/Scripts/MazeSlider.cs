using UnityEngine;
using UnityEngine.Tilemaps;

public class MazeSlider : MonoBehaviour
{
    public Transform gridRoot; // drag the Grid object here
    public Tilemap tilemap;    // drag the Tilemap here
    public Transform ghost;    // drag the Ghost object here

    private Vector3Int _lastCell;
    public Vector3Int currentCell = new Vector3Int(1, 1, 0);

    [Header("Sliding")]
    public float unitsPerSecond = 6f;

    public bool snapToPixelGrid = false;

    private Vector3 _targetGridPos;

    private void Start()
    {
        _lastCell = currentCell;
        _targetGridPos = ComputeTargetGridPosition(currentCell);
        gridRoot.position = _targetGridPos;
    }

    private void Update()
    {
        if (currentCell != _lastCell)
        {
            _lastCell = currentCell;
            _targetGridPos = ComputeTargetGridPosition(currentCell);
        }

        gridRoot.position = Vector3.MoveTowards(gridRoot.position, _targetGridPos, unitsPerSecond * Time.deltaTime);

        if (snapToPixelGrid)
            gridRoot.position = SnapWorldToPixelGrid(gridRoot.position, pixelsPerUnit: 16);
    }

    public void SetTargetCell(Vector3Int cell)
    {
        currentCell = cell;
        _targetGridPos = ComputeTargetGridPosition(cell);
    }

    public bool IsAtTarget(float eps = 0.0001f)
        => (gridRoot.position - _targetGridPos).sqrMagnitude <= eps * eps;

    private Vector3 ComputeTargetGridPosition(Vector3Int cell)
    {
        // Where the cell center currently is (given the current gridRoot position)
        Vector3 cellWorld = tilemap.GetCellCenterWorld(cell);

        // Where we want that cell center to end up (ghost is stationary)
        Vector3 ghostWorld = ghost.position;

        // If we applied this delta instantly, we'd be aligned.
        Vector3 delta = ghostWorld - cellWorld;

        // But instead of adding delta each time, compute an absolute target:
        return gridRoot.position + delta;
    }

    private static Vector3 SnapWorldToPixelGrid(Vector3 pos, int pixelsPerUnit)
    {
        // Snap to 1/pixelsPerUnit increments in world space.
        float snap = 1f / pixelsPerUnit;
        pos.x = Mathf.Round(pos.x / snap) * snap;
        pos.y = Mathf.Round(pos.y / snap) * snap;
        return pos;
    }}