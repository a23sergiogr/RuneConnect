using UnityEngine;
using System.Collections;

public class MagicArrow : ISpellCommand
{
    private const int Damage = 1;
    private const float Speed = 12f;

    public void Execute()
    {
        if (Player.Instance == null) return;

        GameObject[] enemyObjects = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemyObjects.Length == 0)
        {
            Debug.Log("[FLECHA MÁGICA] No hay enemigos en la habitación.");
            return;
        }

        GameObject closestEnemyObj = null;
        float closestDistance = Mathf.Infinity;
        Vector3 playerPosition = Player.Instance.transform.position;

        foreach (GameObject enemyObj in enemyObjects)
        {
            float distance = Vector3.Distance(playerPosition, enemyObj.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemyObj = enemyObj;
            }
        }

        if (closestEnemyObj != null)
        {
            Enemy enemyComponent = closestEnemyObj.GetComponent<Enemy>();
            if (enemyComponent != null)
            {
                // Cargar el sprite desde Assets/Resources/MagicArrowSprite
                Sprite arrowSprite = Resources.Load<Sprite>("MagicArrowSprite");

                if (arrowSprite == null)
                {
                    Debug.LogWarning("[FLECHA MÁGICA] No se encontró el sprite. Daño instantáneo.");
                    enemyComponent.TakeDamage(Damage);
                    return;
                }

                GameObject projectileGo = new GameObject("MagicArrow_VisualEffect");
                SpriteRenderer sr = projectileGo.AddComponent<SpriteRenderer>();
                sr.sprite = arrowSprite;
                sr.sortingLayerName = "UI World Space";

                Player.Instance.StartCoroutine(TravelSequence(projectileGo, playerPosition, enemyComponent));
            }
        }
    }

    // Toda la animación, rotación e impacto ocurren aquí de fondo
    private IEnumerator TravelSequence(GameObject projectile, Vector3 startPos, Enemy targetEnemy)
    {
        projectile.transform.position = startPos;

        // Bucle de movimiento mientras el enemigo exista y el proyectil no haya llegado
        while (targetEnemy != null && projectile != null)
        {
            Vector3 targetPos = targetEnemy.transform.position;

            Vector3 direction = (targetPos - projectile.transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            projectile.transform.rotation = Quaternion.Euler(0, 0, angle);

            projectile.transform.position = Vector3.MoveTowards(projectile.transform.position, targetPos, Speed * Time.deltaTime);

            if (Vector3.Distance(projectile.transform.position, targetPos) < 0.1f)
            {
                Debug.Log($"[FLECHA MÁGICA] ¡Impacto en {targetEnemy.gameObject.name}! Daño: {Damage}");
                targetEnemy.TakeDamage(Damage);
                break;
            }

            yield return null; 
        }

        if (projectile != null)
        {
            Object.Destroy(projectile);
        }
    }
}