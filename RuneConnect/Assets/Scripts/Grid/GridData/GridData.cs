using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CustomEditor(typeof(GridData))]
public class GridDataEditor : Editor
{
    private GridData gridData;
    private Texture2D emptyTexture;
    private Texture2D obstacleTexture;
    private Texture2D holeTexture;
    private Texture2D enemyTexture;
    private Texture2D playerTexture;

    private void OnEnable()
    {
        gridData = (GridData)target;
        emptyTexture = CreateTexture(new Color(0.8f, 0.8f, 0.8f));
        obstacleTexture = CreateTexture(new Color(0.3f, 0.3f, 0.3f));
        holeTexture = CreateTexture(new Color(0.2f, 0.2f, 0.8f));
        enemyTexture = CreateTexture(new Color(0.8f, 0.2f, 0.2f));
        playerTexture = CreateTexture(new Color(0.2f, 0.8f, 0.2f));
    }

    private Texture2D CreateTexture(Color color)
    {
        Texture2D texture = new Texture2D(10, 10); 
        for (int y = 0; y < texture.height; y++)
        {
            for (int x = 0; x < texture.width; x++)
            {
                texture.SetPixel(x, y, color);
            }
        }
        texture.Apply();
        return texture;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (GUILayout.Button("Inicializar Grid"))
        {
            gridData.InitializeCells();
            EditorUtility.SetDirty(gridData);
        }

        if (gridData.cells != null && gridData.cells.Length > 0)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Vista previa del Grid:");

            for (int y = gridData.height - 1; y >= 0; y--)
            {
                EditorGUILayout.BeginHorizontal();
                for (int x = 0; x < gridData.width; x++)
                {
                    CellType type = gridData.GetCellType(x, y);
                    Texture2D texture = emptyTexture; 

                    // Asignar textura según el tipo de celda
                    switch (type)
                    {
                        case CellType.OBSTACLE:
                            texture = obstacleTexture;
                            break;
                        case CellType.HOLE:
                            texture = holeTexture;
                            break;
                        case CellType.ENEMY:
                            texture = enemyTexture;
                            break;
                        case CellType.PLAYER:
                            texture = playerTexture;
                            break;
                    }

                    if (GUILayout.Button(texture, GUILayout.Width(30), GUILayout.Height(30)))
                    {
                        // Ciclar entre los tipos de celda al hacer clic
                        type = (CellType)(((int)type + 1) % System.Enum.GetValues(typeof(CellType)).Length);
                        gridData.SetCellType(x, y, type);
                        EditorUtility.SetDirty(gridData);
                    }
                }
                EditorGUILayout.EndHorizontal();
            }
        }
        else
        {
            EditorGUILayout.HelpBox("El grid no está inicializado. Presiona 'Inicializar Grid'.", MessageType.Warning);
        }
    }
}
#endif



[CreateAssetMenu(fileName = "NewGridData", menuName = "Grid/GridData")]
public class GridData : ScriptableObject
{
    public int width;
    public int height;
    public CellType[] cells; 
    public void InitializeCells()
    {
        cells = new CellType[width * height];
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = CellType.EMPTY;
        }
    }

    public CellType GetCellType(int x, int y)
    {
        int index = y * width + x;
        return cells[index];
    }

    public void SetCellType(int x, int y, CellType type)
    {
        int index = y * width + x;
        cells[index] = type;
    }
}