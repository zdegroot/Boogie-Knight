using UnityEngine;

public class EnemyAttackHitbox : MonoBehaviour
{
    public EnemyAttack EnemyAttack;
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            EnemyAttack.OnHitboxCollidedWithPlayer(other);
        }
    }
}
