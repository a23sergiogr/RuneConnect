using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefabs & Config")]
    [SerializeField] private GameObject enemyPrefab; 
    [SerializeField] private float spawnInterval = 6f; // Tiempo en segundos entre spawns
    [SerializeField] private int minDistanceToPlayer = 3; // Distancia mínima de seguridad en celdas

    private float timer;

    void Start()
    {
        timer = spawnInterval;
    }

    void Update()
    {
        if (Player.Instance == null || GridManager.Instance == null) return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            TrySpawnEnemy();
            timer = spawnInterval; 
        }
    }

    private void TrySpawnEnemy()
    {
        Vector2Int playerCoords = new Vector2Int(Player.Instance.x, Player.Instance.y);

        List<Vector2Int> safeCells = GridManager.Instance.GetValidSpawnPositions(playerCoords, minDistanceToPlayer);

        if (safeCells.Count == 0)
        {
            Debug.LogWarning("[SPAWNER] No hay casillas vacías seguras disponibles para spawnear.");
            return;
        }

        Vector2Int chosenCell = safeCells[Random.Range(0, safeCells.Count)];

        Vector3 spawnWorldPos = new Vector3(chosenCell.x, chosenCell.y, 0f);
        GameObject newEnemyObj = Instantiate(enemyPrefab, spawnWorldPos, Quaternion.identity);

        Enemy enemyComponent = newEnemyObj.GetComponent<Enemy>();
        if (enemyComponent != null)
        {
            enemyComponent.InitEntity(chosenCell.x, chosenCell.y, 2, 1);

            GridManager.Instance.SetCell(chosenCell.x, chosenCell.y, CellType.ENEMY);

            Debug.Log($"[SPAWNER] 👹 Enemigo spawneado con éxito en la celda ({chosenCell.x}, {chosenCell.y})");
        }
    }
}