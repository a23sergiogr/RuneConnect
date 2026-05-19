using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ChasePlayerMovement : IMovementStrategy
{
    public void ExecuteMovement(Enemy enemy)
    {
        if (Player.Instance == null) return;

        int playerX = Player.Instance.x;
        int playerY = Player.Instance.y;

        List<(int x, int y)> path = GridManager.Instance.FindPath(enemy.x, enemy.y, playerX, playerY);

        if (path == null || path.Count <= 1)
        {
            Debug.Log($"[IA] {enemy.name}: No se encontró un camino válido hacia el jugador.");
            return;
        }

        if (path.Count == 2)
        {
            Debug.Log($"[IA] {enemy.name} ya se encuentra adyacente al jugador. Listo para atacar.");
            return;
        }

        var nextStep = path[1];

        bool moved = GameManager.Instance.TryMoveEntity(enemy, nextStep.x, nextStep.y);

        if (moved)
        {
            Debug.Log($"[IA] {enemy.name} avanzó usando Pathfinding hacia ({nextStep.x}, {nextStep.y}).");
        }
        else
        {
            Debug.Log($"[IA] {enemy.name} intentó avanzar a ({nextStep.x}, {nextStep.y}) pero el mediador denegó el movimiento.");
        }
    }
}