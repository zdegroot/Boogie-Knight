using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private int currentHealth;
    private int maximumHealth;

    public EnemyDrop EnemyDrop;
    
    void Start()
    {
        maximumHealth = GameParameters.EnemyMaximumHealth;
        currentHealth = maximumHealth;
    }
    
    public void ChangeHealth(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maximumHealth)
            currentHealth = maximumHealth;

        if (currentHealth < 0)
            currentHealth = 0;

        if (currentHealth == 0)
        {
            EnemyDrop.SpawnTileOnEnemyDeath();
            Destroy(gameObject);
        }
    }
}
