using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BoardManager : MonoBehaviour
{
    public class CellData
    {
        public bool Passable;
        public CellObject ContainedObject;
    }

    public int Width = 8;
    public int Height = 8;
    public int BaseSize = 8;
    public int MaxSize = 16;
    public int LevelsPerGrowth = 1;

    public Tilemap GroundTilemap;
    public Tilemap WallTilemap;
    public Tile[] GroundTiles;
    public Tile[] WallTiles;

    public WallObject WallPrefab;
    public FoodObject FoodPrefab;
    public Enemy EnemyPrefab;
    public ExitObject ExitPrefab;
    public ItemObject[] ItemPrefabs;
    public PlayerController Player;

    // Cámara (Cinemachine)
    public CinemachineCamera VirtualCamera;
    public CinemachineConfiner2D Confiner;
    public PolygonCollider2D CameraBounds;
    public float MaxOrthoSize = 5f;

    // Valores del nivel 1; el resto se calculan a partir de ellos
    public int BaseWallCount = 6;
    public int BaseFoodCount = 4;
    public int BaseEnemyCount = 2;
    public int BaseEnemyHealth = 3;
    public int BaseEnemyDamage = 3;
    public int BaseItemCount = 1;

    private CellData[,] m_BoardData;
    private List<Vector2Int> m_EmptyCells;
    private Grid m_Grid;
    private int m_Level;

    void Awake()
    {
        m_Grid = GetComponent<Grid>();
    }

    public void NewLevel(int level)
    {
        Clean();
        m_Level = level;

        int size = Mathf.Min(BaseSize + (level - 1) / LevelsPerGrowth, MaxSize);
        Width = size;
        Height = size;

        GenerateBoard();
        AdjustCamera();
    }

    void AdjustCamera()
    {
        // Los límites de la cámara son el rectángulo del tablero
        CameraBounds.SetPath(0, new Vector2[]
        {
            new Vector2(0, 0),
            new Vector2(Width, 0),
            new Vector2(Width, Height),
            new Vector2(0, Height)
        });

        // Tableros pequeños se ven enteros; los grandes se recorren con zoom fijo
        LensSettings lens = VirtualCamera.Lens;
        lens.OrthographicSize = Mathf.Min(MaxOrthoSize, Mathf.Max(Width, Height) / 2f);
        VirtualCamera.Lens = lens;

        Confiner.InvalidateBoundingShapeCache();
    }

    void Clean()
    {
        if (m_BoardData == null) return;

        for (int y = 0; y < m_BoardData.GetLength(1); y++)
        {
            for (int x = 0; x < m_BoardData.GetLength(0); x++)
            {
                CellObject obj = m_BoardData[x, y].ContainedObject;
                if (obj != null) obj.Remove();
            }
        }
    }

    void GenerateBoard()
    {
        GroundTilemap.ClearAllTiles();
        WallTilemap.ClearAllTiles();
        m_BoardData = new CellData[Width, Height];
        m_EmptyCells = new List<Vector2Int>();

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                m_BoardData[x, y] = new CellData();

                bool isBorder = x == 0 || y == 0 || x == Width - 1 || y == Height - 1;
                if (isBorder)
                {
                    WallTilemap.SetTile(pos, WallTiles[Random.Range(0, WallTiles.Length)]);
                    m_BoardData[x, y].Passable = false;
                }
                else
                {
                    m_BoardData[x, y].Passable = true;
                    m_EmptyCells.Add(new Vector2Int(x, y));
                }

                GroundTilemap.SetTile(pos, GroundTiles[Random.Range(0, GroundTiles.Length)]);
            }
        }

        // Casillas de salida del jugador: sin objetos
        m_EmptyCells.Remove(new Vector2Int(1, 1));
        m_EmptyCells.Remove(new Vector2Int(2, 1));
        m_EmptyCells.Remove(new Vector2Int(1, 2));

        GenerateExit();
        GenerateWalls();
        GenerateFood();
        GenerateItems();
        GenerateEnemies();
    }

    void GenerateExit()
    {
        Vector2Int cell = new Vector2Int(Width - 2, Height - 2);
        m_EmptyCells.Remove(cell);

        ExitObject exit = Instantiate(ExitPrefab);
        exit.transform.position = CellToWorld(cell);
        exit.Init(cell);
        m_BoardData[cell.x, cell.y].ContainedObject = exit;
    }

    void GenerateWalls()
    {
        // Más obstáculos cada nivel
        int count = BaseWallCount + (m_Level - 1);

        for (int i = 0; i < count && m_EmptyCells.Count > 0; i++)
        {
            int index = Random.Range(0, m_EmptyCells.Count);
            Vector2Int cell = m_EmptyCells[index];
            m_EmptyCells.RemoveAt(index);

            WallObject wall = Instantiate(WallPrefab);
            wall.transform.position = CellToWorld(cell);
            wall.Init(cell);
            m_BoardData[cell.x, cell.y].ContainedObject = wall;
        }
    }

    void GenerateFood()
    {
        // Menos comida a medida que sube el nivel (mínimo 2)
        int count = Mathf.Max(2, BaseFoodCount - (m_Level - 1) / 3);

        for (int i = 0; i < count && m_EmptyCells.Count > 0; i++)
        {
            int index = Random.Range(0, m_EmptyCells.Count);
            Vector2Int cell = m_EmptyCells[index];
            m_EmptyCells.RemoveAt(index);

            FoodObject food = Instantiate(FoodPrefab);
            food.transform.position = CellToWorld(cell);
            food.Init(cell);
            m_BoardData[cell.x, cell.y].ContainedObject = food;
        }
    }

    void GenerateItems()
    {
        if (ItemPrefabs == null || ItemPrefabs.Length == 0) return;

        // Un ítem más cada 4 niveles
        int count = BaseItemCount + (m_Level - 1) / 4;

        for (int i = 0; i < count && m_EmptyCells.Count > 0; i++)
        {
            int index = Random.Range(0, m_EmptyCells.Count);
            Vector2Int cell = m_EmptyCells[index];
            m_EmptyCells.RemoveAt(index);

            ItemObject prefab = ItemPrefabs[Random.Range(0, ItemPrefabs.Length)];
            ItemObject item = Instantiate(prefab);
            item.transform.position = CellToWorld(cell);
            item.Init(cell);
            m_BoardData[cell.x, cell.y].ContainedObject = item;
        }
    }

    void GenerateEnemies()
    {
        // Un enemigo más cada 2 niveles, con más vida, daño, defensa y velocidad
        int count = BaseEnemyCount + (m_Level - 1) / 2;
        int health = BaseEnemyHealth + (m_Level - 1) / 3;
        int damage = BaseEnemyDamage + (m_Level - 1) / 4;
        int defense = (m_Level - 1) / 4;
        int speed = 1 + (m_Level - 1) / 6;

        for (int i = 0; i < count && m_EmptyCells.Count > 0; i++)
        {
            int index = Random.Range(0, m_EmptyCells.Count);
            Vector2Int cell = m_EmptyCells[index];
            m_EmptyCells.RemoveAt(index);

            Enemy enemy = Instantiate(EnemyPrefab);
            enemy.Board = this;
            enemy.Health = health;
            enemy.Damage = damage;
            enemy.Defense = defense;
            enemy.Speed = speed;
            enemy.transform.position = CellToWorld(cell);
            enemy.Init(cell);
            m_BoardData[cell.x, cell.y].ContainedObject = enemy;
        }
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        return m_Grid.GetCellCenterWorld(new Vector3Int(cell.x, cell.y, 0));
    }

    public CellData GetCellData(Vector2Int cell)
    {
        if (cell.x < 0 || cell.x >= Width || cell.y < 0 || cell.y >= Height)
            return null;
        return m_BoardData[cell.x, cell.y];
    }
}