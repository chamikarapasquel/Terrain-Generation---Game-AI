using UnityEngine;

public class TestCombat : MonoBehaviour
{
    public Combatant player;
    public Combatant enemy;

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (player != null && enemy != null)
            {
                Debug.Log("Player attacks!");
                player.TryAttack(enemy);
            }
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            if (enemy != null && player != null)
            {
                Debug.Log("Enemy attacks!");
                enemy.TryAttack(player);
            }
        }

        // Reset with R
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (player != null) player.currentHP = player.maxHP;
            if (enemy != null) enemy.currentHP = enemy.maxHP;
            Debug.Log("HP reset.");
        }
    }
}
