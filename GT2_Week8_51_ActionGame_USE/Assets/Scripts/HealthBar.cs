using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private float health;
    [SerializeField] private float maxHealth;
    public float width;
    public float height;

    [SerializeField] RectTransform healthBar;
    [SerializeField] PlayerMovement playerMovement;

    private void setMaxHealth()
    {
        maxHealth = playerMovement.getMaxHealth();
    }

    private void setHealth()
    {
        health = playerMovement.getHealth();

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
