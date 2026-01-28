using System.Collections;
using System.Linq;

using UnityEngine;

public class GhostController : MonoBehaviour
{
    public MazeSlider slider;

    public int width = 40;
    public int height = 25;
    public Cell[,] grid;

    public Vector3Int pos; // ghost logical position in grid coords

    // Debug visualization (optional)
    public bool debugShowCrumbs = true;

    // Tuning
    public float repathDelaySeconds = 0.05f;

    private void Start()
    {
        Debug.Log("GhostController.Start");
        // grid should be assigned/created by your generator before this in your real setup
        StartCoroutine(MainLoop());
    }

    private IEnumerator MainLoop()
    {
        while (true)
        {
            Vector3Int? next = GetNextCrumbNeighbor(pos);
            Debug.Log($"Next crumb: {next}");
            if (next == null)
            {
                ClearAllCrumbs();
                RunHeuristicAndPaintCrumbs(pos); // <-- your code
                continue;
            }

            ConsumeCrumb(next.Value);

            // Ask Unity to slide maze so that "next" ends up under the ghost
            slider.SetTargetCell(next.Value);

            // Wait until slide completes
            while (!slider.IsAtTarget())
            {
                yield return null;
            }

            // Update logical position
            pos = next.Value;
        }
    }

    private bool HasAdjacentCrumb(Vector3Int p)
    {
        foreach (Vector3Int n in Neighbors4(p))
        {
            if (InBounds(n) && grid[n.x, n.y].Kind == CellKind.Breadcrumb)
            {
                return true;
            }
        }

        return false;
    }

    private Vector3Int? GetNextCrumbNeighbor(Vector3Int p)
    {
        // Simple rule: pick any adjacent crumb (you can prefer lowest step index etc.)
        foreach (Vector3Int n in Neighbors4(p))
        {
            if (InBounds(n) && grid[n.x, n.y].Kind == CellKind.Breadcrumb)
            {
                return n;
            }
        }

        return null;
    }

    private void ConsumeCrumb(Vector3Int p)
    {
        Cell cell = grid[p.x, p.y];
        cell.Kind = CellKind.Floor;
        grid[p.x, p.y] = cell;
    }

    private void ClearAllCrumbs()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y].Kind == CellKind.Breadcrumb)
                {
                    Cell cell = grid[x, y];
                    cell.Kind = CellKind.Floor;
                    grid[x, y] = cell;
                }
            }
        }
    }

    private void RunHeuristicAndPaintCrumbs(Vector3Int from)
    {
        // pick random direction from Neighbors4
        Vector3Int next = Neighbors4(from).OrderBy(_ => Random.value).First();
        if (InBounds(next) && grid[next.x, next.y].Kind == CellKind.Floor)
        {
            grid[next.x, next.y].Kind = CellKind.Breadcrumb;
        }

        // Your heuristic:
        // - reads grid[x,y].Kind (wall/floor)
        // - writes grid[x,y].Crumb = CrumbKind.Crumb along the planned route
    }

    private static System.Collections.Generic.IEnumerable<Vector3Int> Neighbors4(Vector3Int p)
    {
        yield return new Vector3Int(p.x + 1, p.y, 0);
        yield return new Vector3Int(p.x - 1, p.y, 0);
        yield return new Vector3Int(p.x, p.y + 1, 0);
        yield return new Vector3Int(p.x, p.y - 1, 0);
    }

    private bool InBounds(Vector3Int p)
        => p is { x: >= 0, y: >= 0 } && p.x < width && p.y < height;
}
