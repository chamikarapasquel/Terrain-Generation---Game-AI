using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public Image healthFill; 

    [SerializeField]
    int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
{
    currentHealth -= amount;
    Debug.Log("PLAYER HP = " + currentHealth);
    
    if (currentHealth <= 0)
    {
        currentHealth = 0;
        Die();
    }
}

    public int CurrentHealth => currentHealth;
    void UpdateUI()
    {
        healthFill.fillAmount = (float)currentHealth / maxHealth;
    }

    void Die()
{
    Destroy(gameObject, 0.2f);
}

}
