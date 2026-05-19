using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    [SerializeField] private GridData gridData;
    [SerializeField] private Tilemap tilemap; // Referencia al Tilemap
    [SerializeField] private TileBase emptyTile; // Tile para CellType.EMPTY
    [SerializeField] private TileBase obstacleTile; // Tile para CellType.OBSTACLE
    [SerializeField] private TileBase holeTile; // Tile para CellType.HOLE
    [SerializeField] private TileBase enemyTile; // Tile para CellType.ENEMY
    [SerializeField] private TileBase playerTile; // Tile para CellType.PLAYER

    private Grid currentGrid;

    public static GridManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            if (gridData != null)
                LoadGridFromData(gridData);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Carga el grid desde un GridData y pinta el Tilemap
    public void LoadGridFromData(GridData data)
    {
        currentGrid = new Grid(data.width, data.height);

        // Limpiar el Tilemap antes de pintar
        tilemap.ClearAllTiles();

        for (int x = 0; x < data.width; x++)
        {
            for (int y = 0; y < data.height; y++)
            {
                CellType type = data.GetCellType(x, y);
                currentGrid.SetCell(x, y, type);

                // Pintar el tile correspondiente en el Tilemap
                PaintTile(x, y, type);
            }
        }
        Debug.Log($"Grid cargado: {data.width}x{data.height}");
    }

    // Pinta un tile en el Tilemap según el CellType
    private void PaintTile(int x, int y, CellType type)
    {
        TileBase tile = GetTileForCellType(type);
        if (tile != null)
        {
            Vector3Int cellPosition = new Vector3Int(x, y, 0);
            tilemap.SetTile(cellPosition, tile);
        }
    }

    // Devuelve el tile correspondiente al CellType
    private TileBase GetTileForCellType(CellType type)
    {
        return type switch
        {
            CellType.EMPTY => emptyTile,
            CellType.OBSTACLE => obstacleTile,
            CellType.HOLE => holeTile,
            CellType.ENEMY => enemyTile,
            CellType.PLAYER => playerTile,
            _ => null
        };
    }

    // Métodos para interactuar con el grid
    public Cell GetCell(int x, int y) => currentGrid.GetCell(x, y);
    public void SetCell(int x, int y, CellType type)
    {
        currentGrid.SetCell(x, y, type);
        PaintTile(x, y, type); // Actualizar el Tilemap
    }
    public bool HasLineOfSight(int x1, int y1, int x2, int y2) => currentGrid.HasLineOfSight(x1, y1, x2, y2);
    public List<(int x, int y)> FindPath(int startX, int startY, int endX, int endY) => currentGrid.FindPath(startX, startY, endX, endY);
    public List<(int x, int y)> GetReachableCells(int startX, int startY, int maxDistance) => currentGrid.GetReachableCells(startX, startY, maxDistance);

    // Método para cambiar el grid al completar un nivel
    public void LoadNewLevel(GridData newGridData)
    {
        LoadGridFromData(newGridData);
        Debug.Log("Nuevo nivel cargado.");
    }

    // Método para obtener el ancho del grid
    public int GetGridWidth() => currentGrid.GetWidth();

    // Método para obtener el alto del grid
    public int GetGridHeight() => currentGrid.GetHeight();

    // Añadir al final de GridManager.cs


    public List<Vector2Int> GetValidSpawnPositions(Vector2Int playerCoords, int minDistanceToPlayer)
    {
        List<Vector2Int> validPositions = new List<Vector2Int>();
        int width = GetGridWidth();
        int height = GetGridHeight();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (GetCell(x, y).GetType() == CellType.EMPTY)
                {
                    int distance = Mathf.Abs(x - playerCoords.x) + Mathf.Abs(y - playerCoords.y);

                    if (distance >= minDistanceToPlayer)
                    {
                        validPositions.Add(new Vector2Int(x, y));
                    }
                }
            }
        }

        return validPositions;
    }
}