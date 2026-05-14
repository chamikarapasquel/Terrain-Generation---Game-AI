using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    public PlayerHealth player;
    public Image fill;

    void Update()
    {
        float t = (float)player.CurrentHealth / player.maxHealth;
        fill.fillAmount = t;
    }
}
