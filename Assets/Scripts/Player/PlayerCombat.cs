using UnityEngine;
using System.Collections;
using CyberpunkAction.Core;
using CyberpunkAction.Effects;
using CyberpunkAction.Systems;
using CyberpunkAction.Networking;

namespace CyberpunkAction.Player
{
    [RequireComponent(typeof(PlayerStats), typeof(PlayerController))]
    public class PlayerCombat : MonoBehaviour
    {
        [Header("近战攻击设置")]
        public Transform meleeAttackPoint;
        public float meleeAttackRange = 1.5f;
        public float meleeAttackDuration = 0.3f;
        public LayerMask enemyLayer;

        [Header("远程攻击设置")]
        public GameObject projectilePrefab;
        public Transform projectileSpawnPoint;
        public float projectileSpeed = 20f;

        [Header("奥义设置")]
        public float ultimateRadius = 5f;
        public float ultimateDuration = 2f;
        public GameObject ultimateEffectPrefab;

        [Header("特效")]
        public GameObject meleeHitEffect;
        public GameObject rangedHitEffect;

        private PlayerStats playerStats;
        private PlayerController playerController;
        private Animator animator;
        private SpriteRenderer spriteRenderer;

        private bool isAttacking = false;
        private bool isUltimateActive = false;

        private void Awake()
        {
            playerStats = GetComponent<PlayerStats>();
            playerController = GetComponent<PlayerController>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void UseMeleeAttack()
        {
            if (!playerStats.CanUseSkill(playerStats.meleeSkill)) return;
            if (isAttacking) return;
            if (isUltimateActive) return;

            playerStats.meleeSkill.currentCooldown = playerStats.meleeSkill.cooldown;
            playerStats.ConsumeEnergy(playerStats.meleeSkill.energyCost);
            EventManager.TriggerEvent(EventNames.SkillUsed, "melee");

            StartCoroutine(MeleeAttackCoroutine());
        }

        private IEnumerator MeleeAttackCoroutine()
        {
            isAttacking = true;
            
            if (animator != null)
            {
                animator.SetTrigger("MeleeAttack");
            }

            yield return new WaitForSeconds(meleeAttackDuration * 0.3f);

            PerformMeleeDamage();

            yield return new WaitForSeconds(meleeAttackDuration * 0.7f);

            isAttacking = false;
        }

        private void PerformMeleeDamage()
        {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
                meleeAttackPoint.position, 
                meleeAttackRange, 
                enemyLayer
            );

            int damage = playerStats.GetTotalAttack() + playerStats.meleeSkill.damage;

            foreach (Collider2D enemy in hitEnemies)
            {
                Enemy.EnemyBase enemyComponent = enemy.GetComponent<Enemy.EnemyBase>();
                if (enemyComponent != null)
                {
                    enemyComponent.TakeDamage(damage);
                    
                    if (EffectManager.Instance != null)
                    {
                        EffectManager.Instance.PlayMeleeHitEffect(enemy.transform.position);
                    }
                    else if (meleeHitEffect != null)
                    {
                        Instantiate(meleeHitEffect, enemy.transform.position, Quaternion.identity);
                    }

                    if (HitStopEffect.Instance != null)
                    {
                        HitStopEffect.Instance.TriggerHitStop(0.03f);
                    }
                }
            }

            if (NetworkManager.Instance != null && NetworkManager.Instance.currentState == NetworkState.InRoom)
            {
                NetworkManager.Instance.BroadcastMessage(
                    MessageType.SkillUsed,
                    JsonUtility.ToJson(new SkillSyncData
                    {
                        playerId = NetworkManager.Instance.localPlayerId,
                        skillType = "melee",
                        position = transform.position,
                        effectId = EffectManager.Instance != null ? EffectManager.Instance.currentEffectId : "default"
                    })
                );
            }
        }

        public void UseRangedAttack()
        {
            if (!playerStats.CanUseSkill(playerStats.rangedSkill)) return;
            if (isAttacking) return;
            if (isUltimateActive) return;

            playerStats.rangedSkill.currentCooldown = playerStats.rangedSkill.cooldown;
            playerStats.ConsumeEnergy(playerStats.rangedSkill.energyCost);
            EventManager.TriggerEvent(EventNames.SkillUsed, "ranged");

            StartCoroutine(RangedAttackCoroutine());
        }

        private IEnumerator RangedAttackCoroutine()
        {
            isAttacking = true;

            if (animator != null)
            {
                animator.SetTrigger("RangedAttack");
            }

            yield return new WaitForSeconds(0.2f);

            FireProjectile();

            yield return new WaitForSeconds(0.3f);

            isAttacking = false;
        }

        private void FireProjectile()
        {
            if (projectilePrefab == null || projectileSpawnPoint == null) return;

            GameObject projectile = Instantiate(
                projectilePrefab, 
                projectileSpawnPoint.position, 
                projectileSpawnPoint.rotation
            );

            Projectile projectileComponent = projectile.GetComponent<Projectile>();
            if (projectileComponent != null)
            {
                int damage = playerStats.GetTotalAttack() + playerStats.rangedSkill.damage;
                projectileComponent.Initialize(
                    playerController.IsFacingRight() ? Vector2.right : Vector2.left,
                    projectileSpeed,
                    damage,
                    true
                );

                if (EffectManager.Instance != null && EffectManager.Instance.GetCurrentEffect() != null)
                {
                    ParticleSystem[] particles = projectile.GetComponentsInChildren<ParticleSystem>();
                    foreach (var ps in particles)
                    {
                        var main = ps.main;
                        main.startColor = EffectManager.Instance.GetCurrentEffect().primaryColor;
                    }
                }
            }

            if (NetworkManager.Instance != null && NetworkManager.Instance.currentState == NetworkState.InRoom)
            {
                NetworkManager.Instance.BroadcastMessage(
                    MessageType.SkillUsed,
                    JsonUtility.ToJson(new SkillSyncData
                    {
                        playerId = NetworkManager.Instance.localPlayerId,
                        skillType = "ranged",
                        position = transform.position,
                        effectId = EffectManager.Instance != null ? EffectManager.Instance.currentEffectId : "default"
                    })
                );
            }
        }

        public void UseUltimate()
        {
            if (!playerStats.CanUseSkill(playerStats.ultimateSkill)) return;
            if (isUltimateActive) return;
            if (isAttacking) return;

            playerStats.ultimateSkill.currentCooldown = playerStats.ultimateSkill.cooldown;
            playerStats.ConsumeEnergy(playerStats.ultimateSkill.energyCost);
            EventManager.TriggerEvent(EventNames.SkillUsed, "ultimate");

            isUltimateActive = true;
            isAttacking = true;

            if (SlowMotionEffect.Instance != null)
            {
                SlowMotionEffect.Instance.TriggerSlowMotion(0.3f, 0.5f);
            }

            if (NetworkManager.Instance != null && NetworkManager.Instance.currentState == NetworkState.InRoom)
            {
                NetworkManager.Instance.BroadcastMessage(
                    MessageType.SkillUsed,
                    JsonUtility.ToJson(new SkillSyncData
                    {
                        playerId = NetworkManager.Instance.localPlayerId,
                        skillType = "ultimate",
                        position = transform.position,
                        effectId = EffectManager.Instance != null ? EffectManager.Instance.currentEffectId : "default"
                    })
                );
            }

            StartCoroutine(UltimateCoroutine());
        }

        private IEnumerator UltimateCoroutine()
        {
            if (ultimateEffectPrefab != null)
            {
                Instantiate(ultimateEffectPrefab, transform.position, Quaternion.identity, transform);
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.material.SetFloat("_Emission", 1f);
            }

            float timer = 0f;
            while (timer < ultimateDuration)
            {
                timer += Time.deltaTime;
                
                Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
                    transform.position, 
                    ultimateRadius, 
                    enemyLayer
                );

                int damagePerTick = Mathf.RoundToInt((playerStats.GetTotalAttack() + playerStats.ultimateSkill.damage) * Time.deltaTime);
                
                foreach (Collider2D enemy in hitEnemies)
                {
                    Enemy.EnemyBase enemyComponent = enemy.GetComponent<Enemy.EnemyBase>();
                    if (enemyComponent != null)
                    {
                        enemyComponent.TakeDamage(damagePerTick);
                    }
                }

                yield return null;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.material.SetFloat("_Emission", 0f);
            }

            isUltimateActive = false;
            isAttacking = false;
        }

        private void OnDrawGizmosSelected()
        {
            if (meleeAttackPoint != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(meleeAttackPoint.position, meleeAttackRange);
            }

            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, ultimateRadius);
        }
    }
}
