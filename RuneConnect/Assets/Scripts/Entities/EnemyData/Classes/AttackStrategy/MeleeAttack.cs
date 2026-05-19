using UnityEngine;

[System.Serializable]
public class MeleeAttack : IAttackStrategy
{
    [SerializeField] private int attackDamage = 15;

    public void ExecuteAttack(Enemy enemy)
    {
        if (Player.Instance == null) return;

        int distanceX = Mathf.Abs(Player.Instance.x - enemy.x);
        int distanceY = Mathf.Abs(Player.Instance.y - enemy.y);

        bool isAdjacent = (distanceX == 1 && distanceY == 0) || (distanceX == 0 && distanceY == 1);

        if (isAdjacent)
        {
            Debug.Log($"[IA] {enemy.name} asesta un golpe cuerpo a cuerpo al jugador. Daño: {attackDamage}");
            Player.Instance.TakeDamage(attackDamage);
        }
    }
}