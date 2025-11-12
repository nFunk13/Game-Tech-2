using UnityEngine;

public class HealthBar : MonoBehaviour
{
    private float health;
    private float maxHealth;
    public float width;
    public float height;

    [SerializeField] RectTransform healthBar;
    [SerializeField] PlayerMovement playerMovement;

    private void setMaxHealth()
    {
        // Sets the max health bar to the player's maximum health
        maxHealth = playerMovement.getMaxHealth();
    }

    private void setHealth()
    {
        // Sets the health bar to the player's health
        health = playerMovement.getHealth();

        // Sets the health bar to the ratio of health to maximum health
        float newWidth = (health / maxHealth) * width;
        healthBar.sizeDelta = new Vector2(newWidth, height);
    }

    private void Awake()
    {
        setMaxHealth();
        setHealth();
    }

    private void Update()
    {
        setHealth();
    }
}
