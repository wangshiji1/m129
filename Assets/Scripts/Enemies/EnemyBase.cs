using UnityEngine;
using CyberpunkAction.Core;

namespace CyberpunkAction.Enemy
{
    public class EnemyBase : MonoBehaviour
    {
        [Header("基础属性")]
        public string enemyName;
        public int maxHealth = 50;
        public int currentHealth;
        public int damage = 10;
        public float moveSpeed = 3f;
        public int creditReward = 50;

        [Header("检测设置")]
        public float detectionRange = 8f;
        public float attackRange = 2f;
        public float attackCooldown = 1.5f;
        public LayerMask playerLayer;

        [Header("组件引用")]
        public SpriteRenderer spriteRenderer;
        public Animator animator;
        public Transform attackPoint;

        protected Transform player;
        protected Rigidbody2D rb;
        protected float attackTimer;
        protected bool isDead = false;
        protected bool isAttacking = false;

        protected enum EnemyState
        {
            Idle,
            Patrol,
            Chase,
            Attack,
            Hurt,
            Dead
        }

        protected EnemyState currentState;

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            currentHealth = maxHealth;
        }

        protected virtual void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            currentState = EnemyState.Patrol;
        }

        protected virtual void Update()
        {
            if (isDead) return;
            if (player == null)
            {
                player = GameObject.FindGameObjectWithTag("Player")?.transform;
                return;
            }

            UpdateState();
            UpdateAttackTimer();
        }

        protected virtual void UpdateState()
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            switch (currentState)
            {
                case EnemyState.Idle:
                    HandleIdle();
                    break;
                case EnemyState.Patrol:
                    HandlePatrol();
                    break;
                case EnemyState.Chase:
                    HandleChase();
                    break;
                case EnemyState.Attack:
                    HandleAttack();
                    break;
            }

            if (distanceToPlayer <= attackRange && attackTimer <= 0)
            {
                currentState = EnemyState.Attack;
            }
            else if (distanceToPlayer <= detectionRange)
            {
                if (currentState != EnemyState.Attack || attackTimer > 0)
                {
                    currentState = EnemyState.Chase;
                }
            }
            else
            {
                currentState = EnemyState.Patrol;
            }
        }

        protected virtual void HandleIdle()
        {
        }

        protected virtual void HandlePatrol()
        {
        }

        protected virtual void HandleChase()
        {
            if (isAttacking) return;

            Vector2 direction = (player.position - transform.position).normalized;
            rb.velocity = new Vector2(direction.x * moveSpeed, rb.velocity.y);

            FlipTowardsPlayer();
        }

        protected virtual void HandleAttack()
        {
            if (attackTimer > 0)
            {
                currentState = EnemyState.Chase;
                return;
            }

            PerformAttack();
            attackTimer = attackCooldown;
        }

        protected virtual void PerformAttack()
        {
            isAttacking = true;
            rb.velocity = Vector2.zero;

            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            Invoke(nameof(DealDamage), 0.3f);
            Invoke(nameof(EndAttack), 0.6f);
        }

        protected virtual void DealDamage()
        {
            if (isDead) return;

            Collider2D hitPlayer = Physics2D.OverlapCircle(
                attackPoint != null ? attackPoint.position : transform.position,
                attackRange,
                playerLayer
            );

            if (hitPlayer != null)
            {
                Player.PlayerStats playerStats = hitPlayer.GetComponent<Player.PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.TakeDamage(damage);
                }
            }
        }

        protected virtual void EndAttack()
        {
            isAttacking = false;
        }

        protected virtual void UpdateAttackTimer()
        {
            if (attackTimer > 0)
            {
                attackTimer -= Time.deltaTime;
            }
        }

        protected virtual void FlipTowardsPlayer()
        {
            if (player.position.x > transform.position.x && spriteRenderer.flipX)
            {
                spriteRenderer.flipX = false;
            }
            else if (player.position.x < transform.position.x && !spriteRenderer.flipX)
            {
                spriteRenderer.flipX = true;
            }
        }

        public virtual void TakeDamage(int damage)
        {
            if (isDead) return;

            currentHealth -= damage;
            EventManager.TriggerEvent(EventNames.EnemyDamaged, this);

            if (animator != null)
            {
                animator.SetTrigger("Hurt");
            }

            StartCoroutine(FlashRed());

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private System.Collections.IEnumerator FlashRed()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.red;
                yield return new WaitForSeconds(0.1f);
                spriteRenderer.color = Color.white;
            }
        }

        protected virtual void Die()
        {
            isDead = true;
            currentState = EnemyState.Dead;

            if (animator != null)
            {
                animator.SetBool("IsDead", true);
            }

            Player.PlayerStats playerStats = player?.GetComponent<Player.PlayerStats>();
            if (playerStats != null)
            {
                playerStats.AddCredits(creditReward);
            }

            EventManager.TriggerEvent(EventNames.EnemyDied, this);

            Destroy(gameObject, 1f);
        }

        protected virtual void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint != null ? attackPoint.position : transform.position, attackRange);
        }
    }
}
