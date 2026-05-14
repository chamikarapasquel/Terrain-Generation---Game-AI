using UnityEngine;

public class Combatant : MonoBehaviour
{
    [Header("Identity")]
    public string combatantName = "Combatant";

    [Header("Hit / Damage")]
    [Tooltip("0..1 (0%..100%)")]
    [Range(0f, 1f)]
    public float hitChance = 0.8f;            // probability to hit (e.g., 0.8 = 80%)
    public int minDamage = 10;
    public int maxDamage = 20;

    [Header("Critical")]
    [Range(0f, 1f)]
    public float critChance = 0.05f;          // 5% chance for critical
    [Tooltip("Damage multiplier for criticals (e.g., 1.5 = +50%)")]
    public float critMultiplier = 1.5f;

    [Header("Health")]
    public int maxHP = 100;
    [HideInInspector]
    public int currentHP;

    void Awake()
    {
        currentHP = maxHP;
    }

    // Try to attack a target Combatant. Returns true if hit was successful (even if zero damage after reductions).
    public bool TryAttack(Combatant target)
    {
        float roll = Random.value; // returns 0..1
        bool hit = roll <= hitChance;

        Debug.Log($"{combatantName} attacks {target.combatantName} (roll={roll:F2}, need<={hitChance:F2}) -> {(hit ? "HIT" : "MISS")}");

        if (!hit) return false;

        // calculate base damage
        int baseDmg = Random.Range(minDamage, maxDamage + 1); // inclusive max
        bool wasCrit = Random.value <= critChance;
        int finalDmg = wasCrit ? Mathf.RoundToInt(baseDmg * critMultiplier) : baseDmg;

        if (wasCrit) Debug.Log($"{combatantName} scored a CRITICAL! base {baseDmg} -> final {finalDmg}");

        target.TakeDamage(finalDmg);
        return true;
    }

    public void TakeDamage(int amount)
    {
        currentHP -= amount;
        currentHP = Mathf.Max(currentHP, 0);
        Debug.Log($"{combatantName} took {amount} damage. HP: {currentHP}/{maxHP}");
        if (currentHP == 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log($"{combatantName} died!");
        
    }
}
