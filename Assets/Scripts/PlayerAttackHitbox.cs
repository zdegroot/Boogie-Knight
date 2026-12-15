using UnityEngine;

public class PlayerAttackHitbox : MonoBehaviour
{
    public PlayerAttack PlayerAttack;
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            PlayerAttack.OnHitboxCollidedWithEnemy(other);
        }
    }
}
