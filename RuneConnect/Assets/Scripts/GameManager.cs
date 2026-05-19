using Unity.Cinemachine;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Player Settings")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private int playerMovementRange = 3;
    [SerializeField] private int playerMaxHealth = 100;

    [Header("Camera Settings (Cinemachine)")] 
    [SerializeField] private CinemachineCamera cmCamera;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        BuildLevel();
    }

    private void BuildLevel()
    {
        if (GridManager.Instance == null || TurnManager.Instance == null) return;

        Vector2Int spawnCoords = FindPlayerSpawnCoords();
        if (spawnCoords == new Vector2Int(-1, -1)) spawnCoords = Vector2Int.zero;

        SpawnPlayer(spawnCoords.x, spawnCoords.y);

        PositionCameraInGridCenter();

        TurnManager.Instance.StartTurnSystem();
    }

    private void SpawnPlayer(int x, int y)
    {
        GameObject pObj = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
        Player playerComponent = pObj.GetComponent<Player>();
        
        if (playerComponent != null)
        {
            playerComponent.InitEntity(x, y, playerMovementRange, playerMaxHealth);
            GridManager.Instance.SetCell(x, y, CellType.PLAYER);
        }
    }

    private void PositionCameraInGridCenter()
    {
        if (cmCamera == null)
        {
            Debug.LogWarning("GameManager: No se asignó el GameObject de la cámara Cinemachine en el Inspector.");
            return;
        }

        float width = GridManager.Instance.GetGridWidth();
        float height = GridManager.Instance.GetGridHeight();

        float centerX = (width - 1) / 2f;
        float centerY = (height - 1) / 2f;

        float cameraZ = cmCamera.transform.position.z;
        Vector3 centerPosition = new Vector3(centerX, centerY, cameraZ);

        cmCamera.transform.position = centerPosition;

        Debug.Log($"Cámara Cinemachine posicionada en el centro de la habitación: ({centerX}, {centerY})");
    }

    // MÉTODO MEDIADOR: Arbitra el movimiento de cualquier entidad
    public bool TryMoveEntity(Entity entity, int targetX, int targetY)
    {
        int gridWidth = GridManager.Instance.GetGridWidth();
        int gridHeight = GridManager.Instance.GetGridHeight();

        if (targetX < 0 || targetX >= gridWidth || targetY < 0 || targetY >= gridHeight)
        {
            return false; 
        }

        CellType targetCellType = GridManager.Instance.GetCell(targetX, targetY).GetType();
        
        if (targetCellType == CellType.OBSTACLE || targetCellType == CellType.HOLE || targetCellType == CellType.ENEMY)
        {
            return false; 
        }

        GridManager.Instance.SetCell(entity.x, entity.y, CellType.EMPTY);
        entity.MoveTo(targetX, targetY);
        
        if (entity.isPlayer)
            GridManager.Instance.SetCell(targetX, targetY, CellType.PLAYER);
        else{
            GridManager.Instance.SetCell(targetX, targetY, CellType.ENEMY);
        }
        return true;
    }

    private Vector2Int FindPlayerSpawnCoords()
    {
        int width = GridManager.Instance.GetGridWidth();
        int height = GridManager.Instance.GetGridHeight();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (GridManager.Instance.GetCell(x, y).GetType() == CellType.PLAYER)
                {
                    return new Vector2Int(x, y);
                }
            }
        }
        return new Vector2Int(-1, -1);
    }
}