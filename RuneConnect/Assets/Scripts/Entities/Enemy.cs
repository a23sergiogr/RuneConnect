using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] private EnemyData data;

    void Start()
    {
        InitEntity(x, y, data.movementRange, data.maxHealth);
        
        TurnManager.Instance.RegisterEnemy(this);
    }

    public override void StartTurn()
    {
        Debug.Log($"Inicia el turno de {data.enemyName}");

        data.movementStrategy?.ExecuteMovement(this);
        data.attackStrategy?.ExecuteAttack(this);

        EndTurn();
    }

    public override void EndTurn()
    {
        // Lógica de finalización
    }
}