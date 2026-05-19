using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    // Posición lógica en la cuadrícula
    public int x { get; set; }
    public int y { get; set; }

    [Header("Entity Stats")]
    public int maxHealth;    
    public int currentHealth; 
    protected int movementRange;

    [HideInInspector] public bool isPlayer = false; 

    public virtual void InitEntity(int startX, int startY, int movementRange, int maxHealth)
    {
        this.x = startX;
        this.y = startY;
        this.movementRange = movementRange;
        this.maxHealth = maxHealth;
        this.currentHealth = maxHealth; 
        this.isPlayer = this is Player;

        UpdateVisualPosition();
    }

    public bool IsAlive => currentHealth > 0;

    public void MoveTo(int newX, int newY)
    {
        x = newX;
        y = newY;
        UpdateVisualPosition();
    }

    public virtual void TakeDamage(int damage)
    {
        if (!IsAlive) return;

        if (isPlayer)
            Debug.Log($"[ENTITY] El Jugador recibe {damage} de daño.");
        else
            Debug.Log($"[ENTITY] {gameObject.name} recibe {damage} de daño.");

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"[ENTITY] {GetType().Name} ha sido derrotado.");

        if (GridManager.Instance != null)
        {
            GridManager.Instance.SetCell(x, y, CellType.EMPTY);
        }

        TurnManager.Instance.UnregisterEnemy(this as Enemy); 

        Destroy(gameObject);
    }

    private void UpdateVisualPosition()
    {
        transform.position = new Vector3(x, y, 0);
    }

    public abstract void StartTurn();
    public abstract void EndTurn();
}