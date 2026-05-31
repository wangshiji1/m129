using UnityEngine;

namespace CyberpunkAction.Enemy
{
    public class MechPatrol : EnemyBase
    {
        [Header("巡逻设置")]
        public Transform[] patrolPoints;
        public float patrolWaitTime = 2f;
        public int currentPatrolIndex = 0;
        public bool isWaiting = false;

        private float waitTimer;

        protected override void Start()
        {
            base.Start();
            currentState = EnemyState.Patrol;
        }

        protected override void HandlePatrol()
        {
            if (isAttacking) return;
            if (patrolPoints == null || patrolPoints.Length == 0)
            {
                currentState = EnemyState.Idle;
                return;
            }

            if (isWaiting)
            {
                waitTimer -= Time.deltaTime;
                if (waitTimer <= 0)
                {
                    isWaiting = false;
                    currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                }
                rb.velocity = new Vector2(0, rb.velocity.y);
                return;
            }

            Transform targetPoint = patrolPoints[currentPatrolIndex];
            Vector2 direction = (targetPoint.position - transform.position).normalized;
            rb.velocity = new Vector2(direction.x * moveSpeed * 0.6f, rb.velocity.y);

            if (direction.x > 0 && spriteRenderer.flipX)
            {
                spriteRenderer.flipX = false;
            }
            else if (direction.x < 0 && !spriteRenderer.flipX)
            {
                spriteRenderer.flipX = true;
            }

            if (Vector2.Distance(transform.position, targetPoint.position) < 0.5f)
            {
                isWaiting = true;
                waitTimer = patrolWaitTime;
            }
        }

        protected override void Die()
        {
            base.Die();
            GameManager.Instance?.GetComponent<Systems.AchievementSystem>()?.NotifyEnemyKilled("MechPatrol");
        }
    }
}
