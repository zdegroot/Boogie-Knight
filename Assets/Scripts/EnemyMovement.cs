using System.Collections.Generic;
using System.Linq;
using Unity.U2D.Physics;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform DetectionPoint;
    public LayerMask PlayerLayerMask;
    public Animator Animator;
    public Rigidbody2D Rigidbody2D;

    private Transform playerTransform;
    private EnemyState currentState;
        
    public void Update()
    {
        CheckForPlayer();
        HandleCurrentState();
    }

    private void HandleCurrentState()
    {
        if (currentState == EnemyState.Chasing)
        {
            Chase();
        }
        else if (currentState == EnemyState.Attacking)
        {
            StopMoving();
        }
        else if (currentState == EnemyState.Idle)
        {
            StopMoving();
        }
    }

    private void StopMoving()
    {
        Rigidbody2D.linearVelocity = Vector2.zero;
    }

    private void Chase()
    {
        FacePlayer();
        MoveTowardPlayer(playerTransform);
    }

    private void MoveTowardPlayer(Transform target)
    {
        Vector2 direction = (target.position - transform.position).normalized;
        Rigidbody2D.linearVelocity = direction * GameParameters.EnemyMoveSpeed;
    }

    private void FacePlayer()
    {
        bool isPlayerToRight = playerTransform.position.x > transform.position.x;
        bool isFacingLeft = false;
        if (transform.localScale.x == -1)
            isFacingLeft = true;

        if (isPlayerToRight && isFacingLeft)
        {
            Flip();
        }
        else if (!isPlayerToRight && !isFacingLeft)
        {
            Flip();
        }
    }

    private void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void CheckForPlayer()
    {
        List<Collider2D> hits = Physics2D.OverlapCircleAll(DetectionPoint.position, GameParameters.EnemyDetectRange, PlayerLayerMask).ToList();

        if (hits.Count == 0)
        {
            ChangeState(EnemyState.Idle);
            return;
        }
        
        playerTransform = hits[0].transform;
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        bool isInAttackRange = false;
        
        if (distanceToPlayer <= GameParameters.EnemyAttackRange)
            isInAttackRange = true;
        
        
        if (isInAttackRange)
        {
            ChangeState(EnemyState.Attacking);
        }
        else if (!isInAttackRange)
        {
            ChangeState(EnemyState.Chasing);
        }
    }

    private void ChangeState(EnemyState state)
    {
        ExitCurrentAnimation();
        currentState = state;
        StartNewAnimation();
    }

    private void ExitCurrentAnimation()
    {
        SetAnimationForState(false);
    }

    private void StartNewAnimation()
    {
        SetAnimationForState(true);
    }

    private void SetAnimationForState(bool isOn)
    {
        if (currentState == EnemyState.Idle)
        {
            Animator.SetBool(GameParameters.EnemyAnimationIdleString, isOn);
        }
        else if (currentState == EnemyState.Chasing)
        {
            Animator.SetBool(GameParameters.EnemyAnimationChasingString, isOn);
        }
        else if (currentState == EnemyState.Attacking)
        {
            Animator.SetBool(GameParameters.EnemyAnimationAttackingString, isOn);
        }
    }
}
