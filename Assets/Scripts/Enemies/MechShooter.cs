using UnityEngine;

namespace CyberpunkAction.Enemy
{
    public class MechShooter : EnemyBase
    {
        [Header("远程攻击设置")]
        public GameObject projectilePrefab;
        public Transform projectileSpawnPoint;
        public float projectileSpeed = 12f;
        public float preferredDistance = 5f;

        protected override void HandleChase()
        {
            if (isAttacking) return;

            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            if (distanceToPlayer < preferredDistance - 1f)
            {
                Vector2 directionAway = (transform.position - player.position).normalized;
                rb.velocity = new Vector2(directionAway.x * moveSpeed, rb.velocity.y);
            }
            else if (distanceToPlayer > preferredDistance + 1f)
            {
                Vector2 direction = (player.position - transform.position).normalized;
                rb.velocity = new Vector2(direction.x * moveSpeed, rb.velocity.y);
            }
            else
            {
                rb.velocity = new Vector2(0, rb.velocity.y);
            }

            FlipTowardsPlayer();
        }

        protected override void PerformAttack()
        {
            isAttacking = true;
            rb.velocity = Vector2.zero;

            if (animator != null)
            {
                animator.SetTrigger("Shoot");
            }

            Invoke(nameof(FireProjectile), 0.2f);
            Invoke(nameof(EndAttack), 0.5f);
        }

        private void FireProjectile()
        {
            if (isDead || player == null) return;
            if (projectilePrefab == null || projectileSpawnPoint == null) return;

            GameObject projectile = Instantiate(
                projectilePrefab,
                projectileSpawnPoint.position,
                projectileSpawnPoint.rotation
            );

            Vector2 direction = (player.position - projectileSpawnPoint.position).normalized;
            
            Player.Projectile projectileComponent = projectile.GetComponent<Player.Projectile>();
            if (projectileComponent != null)
            {
                projectileComponent.Initialize(direction, projectileSpeed, damage, false);
            }
        }

        protected override void Die()
        {
            base.Die();
            GameManager.Instance?.GetComponent<Systems.AchievementSystem>()?.NotifyEnemyKilled("MechShooter");
        }
    }
}
