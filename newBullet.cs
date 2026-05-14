using UnityEngine;

public class Bullet : MonoBehaviour
{
    public enum DamageMode { Symmetric, Asymmetric }
    public DamageMode damageMode = DamageMode.Symmetric;

    [Header("General Bullet Settings")]
    public float speed = 12f;
    public float lifetime = 5f;
    public string targetTag = "Player";  

    [Header("Symmetric Damage")]
    [Range(0f, 1f)]
    public float hitChance = 0.6f;
    public int minDamage = 5;
    public int maxDamage = 10;

    [Header("Asymmetric Damage")]
    [Range(0f, 1f)]
    public float playerHitChance = 0.8f;
    public int playerMinDamage = 3;
    public int playerMaxDamage = 6;

    [Range(0f, 1f)]
    public float enemyHitChance = 0.4f;
    public int enemyMinDamage = 6;
    public int enemyMaxDamage = 12;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(targetTag)) return;

        int damageToApply = CalculateDamage(other.tag);

        if (damageToApply > 0)
        {
            Debug.Log($"Bullet hit {other.name} for {damageToApply} damage!");

            if (other.CompareTag("Player"))
                other.GetComponent<PlayerHealth>()?.TakeDamage(damageToApply);

            if (other.CompareTag("Enemy"))
                other.GetComponent<EnemyHealth>()?.TakeDamage(damageToApply);
        }
        else
        {
            Debug.Log("Bullet MISSED due to probability.");
        }

        Destroy(gameObject);
    }

    private int CalculateDamage(string hitTag)
    {
        float roll = Random.value;

        if (damageMode == DamageMode.Symmetric)
        {
            
            if (roll <= hitChance)
                return Random.Range(minDamage, maxDamage + 1);
            else
                return 0;
        }
        else
        {
            
            if (hitTag == "Player")
            {
                if (roll <= enemyHitChance)
                    return Random.Range(enemyMinDamage, enemyMaxDamage + 1);
                else
                    return 0;
            }
            else if (hitTag == "Enemy")
            {
                if (roll <= playerHitChance)
                    return Random.Range(playerMinDamage, playerMaxDamage + 1);
                else
                    return 0;
            }
        }

        return 0;
    }
}
