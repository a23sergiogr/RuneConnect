using UnityEngine;

public class Heal : ISpellCommand
{
    private int healAmount;

    public Heal(int healAmount)
    {
        this.healAmount = healAmount;
    }

    public void Execute()
    {
        if (Player.Instance == null)
        {
            Debug.LogWarning("[HECHIZO CURACIÓN] No se pudo ejecutar porque Player.Instance es null.");
            return;
        }

        Player player = Player.Instance;

        if (player.currentHealth >= player.maxHealth)
        {
            Debug.Log("[HECHIZO CURACIÓN] La salud del jugador ya está al máximo. ¡Hechizo desperdiciado!");
            return;
        }

        int previousHealth = player.currentHealth;
        player.currentHealth = Mathf.Min(player.currentHealth + healAmount, player.maxHealth);
        
        int actualHealed = player.currentHealth - previousHealth;

        Debug.Log($"[HECHIZO CURACIÓN] ¡Sanando al jugador! Salud anterior: {previousHealth}/{player.maxHealth} -> Nueva salud: {player.currentHealth}/{player.maxHealth} (Curado: +{actualHealed} HP).");

    }
}