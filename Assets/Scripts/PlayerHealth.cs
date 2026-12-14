using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private int currentHealth;
    private int maximumHealth;

    public UI UI;
    
    void Start()
    {
        maximumHealth = GameParameters.PlayerMaximumHealth;
        currentHealth = maximumHealth;
        UI.ShowHealth(currentHealth, maximumHealth);
    }

    public void ChangeHealth(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maximumHealth)
        {
            currentHealth = maximumHealth;
        }

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }
        
        UI.ShowHealth(currentHealth, maximumHealth);
    }
}
