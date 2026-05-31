using UnityEngine;
using CyberpunkAction.Effects;

namespace CyberpunkAction.Player
{
    public class Projectile : MonoBehaviour
    {
        [Header("设置")]
        public float lifetime = 3f;
        public GameObject hitEffectPrefab;

        private Vector2 direction;
        private float speed;
        private int damage;
        private bool isPlayerProjectile;
        private bool hasHit = false;

        public void Initialize(Vector2 direction, float speed, int damage, bool isPlayerProjectile)
        {
            this.direction = direction.normalized;
            this.speed = speed;
            this.damage = damage;
            this.isPlayerProjectile = isPlayerProjectile;
            
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            if (hasHit) return;
            transform.Translate(direction * speed * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasHit) return;

            if (isPlayerProjectile)
            {
                if (other.CompareTag("Enemy"))
                {
                    Enemy.EnemyBase enemy = other.GetComponent<Enemy.EnemyBase>();
                    if (enemy != null)
                    {
                        enemy.TakeDamage(damage);
                        CreateHitEffect();
                        hasHit = true;
                        Destroy(gameObject);
                    }
                }
                else if (other.CompareTag("Ground") || other.CompareTag("Obstacle"))
                {
                    CreateHitEffect();
                    hasHit = true;
                    Destroy(gameObject);
                }
            }
            else
            {
                if (other.CompareTag("Player"))
                {
                    PlayerStats player = other.GetComponent<PlayerStats>();
                    if (player != null)
                    {
                        player.TakeDamage(damage);
                        CreateHitEffect();
                        hasHit = true;
                        Destroy(gameObject);
                    }
                }
                else if (other.CompareTag("Ground") || other.CompareTag("Obstacle"))
                {
                    CreateHitEffect();
                    hasHit = true;
                    Destroy(gameObject);
                }
            }
        }

        private void CreateHitEffect()
        {
            if (EffectManager.Instance != null)
            {
                EffectManager.Instance.PlayRangedHitEffect(transform.position);
            }
            else if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            }

            if (HitStopEffect.Instance != null)
            {
                HitStopEffect.Instance.TriggerHitStop(0.02f);
            }
        }
    }
}
