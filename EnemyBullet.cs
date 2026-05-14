using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 10f;
    public float lifetime = 5f;

    [Header("Probability Damage Settings")]
    [Range(0f, 1f)]
    public float hitChance = 0.5f; // probability that bullet deals damage
    public int minDamage = 5;
    public int maxDamage = 10;

    private void Start()
    {
        // Destroy bullet after a fixed time so it does not stay in scene forever
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Move forward (local forward = blue axis)
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only damage player
        if (other.CompareTag("Player"))
        {
            float roll = Random.value; // random number 0 - 1

            if (roll <= hitChance)
            {
                int damage = Random.Range(minDamage, maxDamage + 1);
                Debug.Log($"Bullet HIT! Damage: {damage}");

                // If player has a health component
                PlayerHealth hp = other.GetComponent<PlayerHealth>();
                if (hp != null)
                {
                    hp.TakeDamage(damage);
                }
            }
            else
            {
                Debug.Log("Bullet MISSED due to probability check.");
            }

            Destroy(gameObject);
        }

        // Optional: destroy bullet when hitting walls
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
