using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 30f;
    public int normalDamage = 10;

    [Header("Combatant Mode")]
    public bool useCombatantMode = false;

    [Range(0f,1f)] public float hitChance = 0.8f;
    public int minDamage = 15;
    public int maxDamage = 10;
    [Range(0f,1f)] public float critChance = 0.1f;
    public float critMultiplier = 1.5f;

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    int RollDamage()
    {
        // Miss
        if (Random.value > hitChance)
            return 0;

        int damage = Random.Range(minDamage, maxDamage + 1);

        // Critical hit
        if (Random.value <= critChance)
            damage = Mathf.RoundToInt(damage * critMultiplier);

        return damage;
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyHealth hp = other.GetComponent<EnemyHealth>();

        if (hp != null)
        {
            int dmg = useCombatantMode ? RollDamage() : normalDamage;
            hp.TakeDamage(dmg);
        }

        Destroy(gameObject);
    }
}
