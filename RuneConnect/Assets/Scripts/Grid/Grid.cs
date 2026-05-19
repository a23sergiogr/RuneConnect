using System;
using System.Collections.Generic;

public enum CellType
{
    ENEMY, PLAYER, OBSTACLE, EMPTY, HOLE 
}

public class Cell
{
    private CellType type;

    public Cell(CellType type)
    {
        this.type = type;
    }

    public CellType GetType()
    {
        return type;
    }

    public void SetType(CellType type)
    {
        this.type = type;
    }

    public bool IsWalkable()
    {
        return type == CellType.EMPTY || type == CellType.PLAYER;
    }

    public bool IsDangerous()
    {
        return type == CellType.HOLE || type == CellType.ENEMY;
    }

    public bool IsObstacle()
    {
        return type == CellType.OBSTACLE;
    }

}

//////////////
//----A*----//
//////////////

public class Node : IComparable<Node>
{
    public int X { get; }
    public int Y { get; }
    public int G { get; set; } 
    public int H { get; } 
    public int F => G + H;
    public Node Parent { get; set; }

    public Node(int x, int y, int g, int h, Node parent)
    {
        X = x;
        Y = y;
        G = g;
        H = h;
        Parent = parent;
    }

    public int CompareTo(Node other)
    {
        return HashCode.Combine(G, H, F).CompareTo(HashCode.Combine(G, H, F));
    }
}

public class PriorityQueue<T> where T : IComparable<T>
{
    private List<T> data;

    public PriorityQueue()
    {
        data = new List<T>();
    }

    public void Enqueue(T item)
    {
        data.Add(item);
        data.Sort((a, b) => a.CompareTo(b)); 
    }

    public T Dequeue()
    {
        if (data.Count == 0)
            throw new InvalidOperationException("La cola está vacía.");

        T item = data[0];
        data.RemoveAt(0);
        return item;
    }

    public int Count => data.Count;

    public T Find(Predicate<T> match)
    {
        return data.Find(match);
    }

    public bool Update(T oldItem, T newItem)
    {
        int index = data.IndexOf(oldItem);
        if (index >= 0)
        {
            data[index] = newItem;
            data.Sort((a, b) => a.CompareTo(b)); 
            return true;
        }
        return false;
    }
}


////////////////
//----Grid----//
////////////////

public class Grid
{
    private Cell[,] cells;
    private int width;
    private int height;

    public int GetWidth() => width;
    public int GetHeight() => height;

    public Grid(int width, int height)
    {
        this.width = width;
        this.height = height;
        cells = new Cell[width, height];
        InitializeGrid();
    }

    private void InitializeGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                cells[x, y] = new Cell(CellType.EMPTY);
            }
        }
    }

    public Cell GetCell(int x, int y)
    {
        if (IsWithinBounds(x, y))
        {
            return cells[x, y];
        }
        throw new ArgumentOutOfRangeException("Coordenadas fuera del tablero.");
    }

    public void SetCell(int x, int y, CellType type)
    {
        if (IsWithinBounds(x, y))
        {
            cells[x, y].SetType(type);
        }
        else
        {
            throw new ArgumentOutOfRangeException("Coordenadas fuera del tablero.");
        }
    }

    public bool IsWithinBounds(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    // Comprueba si hay línea de visión directa entre dos puntos (usando algoritmo de Bresenham)
    public bool HasLineOfSight(int x1, int y1, int x2, int y2)
    {
        if (!IsWithinBounds(x1, y1) || !IsWithinBounds(x2, y2))
        {
            return false;
        }

        int dx = Math.Abs(x2 - x1);
        int dy = Math.Abs(y2 - y1);
        int sx = x1 < x2 ? 1 : -1;
        int sy = y1 < y2 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            if (cells[x1, y1].GetType() == CellType.OBSTACLE || cells[x1, y1].GetType() == CellType.HOLE)
            {
                return false;
            }

            if (x1 == x2 && y1 == y2)
            {
                break;
            }

            int e2 = 2 * err;
            if (e2 > -dy)
            {
                err -= dy;
                x1 += sx;
            }
            if (e2 < dx)
            {
                err += dx;
                y1 += sy;
            }
        }

        return true;
    }

    // Devuelve la distancia Manhattan entre dos puntos
    public int GetManhattanDistance(int x1, int y1, int x2, int y2)
    {
        return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
    }

    // Encuentra el Camina más rápido entre 2 puntos usando A*
    public List<(int x, int y)> FindPath(int startX, int startY, int endX, int endY)
    {
        if (!IsWithinBounds(startX, startY) || !IsWithinBounds(endX, endY))
            return null;

        var openSet = new PriorityQueue<Node>();
        var closedSet = new HashSet<(int x, int y)>();
        var path = new List<(int x, int y)>();

        Node startNode = new Node(startX, startY, 0, GetManhattanDistance(startX, startY, endX, endY), null);
        openSet.Enqueue(startNode);

        while (openSet.Count > 0)
        {
            Node current = openSet.Dequeue();

            if (current.X == endX && current.Y == endY)
            {
                while (current != null)
                {
                    path.Add((current.X, current.Y));
                    current = current.Parent;
                }
                path.Reverse();
                return path;
            }

            closedSet.Add((current.X, current.Y));

            foreach (var (dx, dy) in new[] { (0, 1), (1, 0), (0, -1), (-1, 0) })
            {
                int neighborX = current.X + dx;
                int neighborY = current.Y + dy;

                if (!IsWithinBounds(neighborX, neighborY) || closedSet.Contains((neighborX, neighborY)))
                    continue;

                if (!cells[neighborX, neighborY].IsWalkable())
                {
                    if (neighborX != endX || neighborY != endY)
                    {
                        continue;
                    }
                }

                int tentativeG = current.G + 1;

                Node existingNode = openSet.Find(n => n.X == neighborX && n.Y == neighborY);
                if (existingNode != null)
                {
                    if (tentativeG < existingNode.G)
                    {
                        existingNode.G = tentativeG;
                        existingNode.Parent = current;
                        openSet.Update(existingNode, existingNode);
                    }
                }
                else
                {
                    int h = GetManhattanDistance(neighborX, neighborY, endX, endY);
                    Node neighborNode = new Node(neighborX, neighborY, tentativeG, h, current);
                    openSet.Enqueue(neighborNode);
                }
            }
        }

        return null;
    }

    public int GetTrueDistance(int startX, int startY, int endX, int endY)
    {
        var path = FindPath(startX, startY, endX, endY);
        if (path == null)
        {
            return -1; 
        }
        return path.Count - 1; 
    }


    public List<(int x, int y)> GetReachableCells(int startX, int startY, int maxDistance)
    {
        var reachableCells = new List<(int x, int y)>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (x == startX && y == startY)
                    continue;

                int distance = GetTrueDistance(startX, startY, x, y);
                if (distance != -1 && distance <= maxDistance)
                {
                    reachableCells.Add((x, y));
                }
            }
        }

        return reachableCells;
    }
}