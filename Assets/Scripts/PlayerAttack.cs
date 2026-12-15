using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public Animator Animator;
    public Collider2D HitboxCollider;
    
    public void OnAttack(InputValue value)
    {
        if (IsAlreadyAttacking())
        {
            return;
        }
        
        Animator.SetBool("isAttacking", true);
        
    }

    public bool IsAlreadyAttacking()
    {
        return Animator.GetBool("isAttacking");
    }

    public void FinishAttacking()
    {
        Animator.SetBool("isAttacking", false);
    }
    
    public void OnHitboxCollidedWithEnemy(Collider2D enemyCollider)
    {
        DisableHitbox();
        EnemyHealth enemyHealth = enemyCollider.GetComponent<EnemyHealth>();
        enemyHealth.ChangeHealth(GameParameters.PlayerDamage);
    }
    
    public void EnableHitbox()
    {
        HitboxCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        HitboxCollider.enabled = false;
    }
}
