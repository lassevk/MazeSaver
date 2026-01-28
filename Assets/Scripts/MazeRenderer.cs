using UnityEngine;
using UnityEngine.Tilemaps;

public class MazeRenderer : MonoBehaviour
{
    [Header("Tilemap + Tiles")]
    public Tilemap tilemap;
    public TileBase wallTile;
    public TileBase floorTile;

    [Header("Maze size")]
    public int width = 40;
    public int height = 25;

    // Example maze data: true = wall, false = floor
    private bool[,] maze;

    void Start()
    {
        GenerateDummyMaze();
        DrawMaze();
    }

    void GenerateDummyMaze()
    {
        maze = new bool[width, height];

        // Simple example: border walls + random internal walls
        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            bool border = (x == 0 || y == 0 || x == width - 1 || y == height - 1);
            bool randomWall = Random.value < 0.25f;
            maze[x, y] = border || randomWall;
        }

        // Ensure a couple of floors exist
        maze[1, 1] = false;
        maze[width - 2, height - 2] = false;
    }

    void DrawMaze()
    {
        tilemap.ClearAllTiles();

        // Put (0,0) at bottom-left; Tilemap uses cell coords.
        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            var cell = new Vector3Int(x, y, 0);
            tilemap.SetTile(cell, maze[x, y] ? wallTile : floorTile);
        }
    }
}
