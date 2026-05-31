using UnityEngine;
using System.Collections;

namespace CyberpunkAction.Enemy
{
    public class BossEnemy : EnemyBase
    {
        [Header("BOSS设置")]
        public string bossName;
        public int phaseCount = 3;
        public int currentPhase = 1;
        public float enrageMultiplier = 1.5f;
        public bool isEnraged = false;

        [Header("阶段技能")]
        public float[] phaseHealthThresholds;
        public GameObject[] phaseEffects;

        [Header("特殊攻击")]
        public float specialAttackCooldown = 10f;
        private float specialAttackTimer;
        public GameObject laserBeamPrefab;
        public GameObject missilePrefab;

        [Header("BGM")]
        public AudioClip bossTheme;

        private bool phaseTransitioning = false;

        protected override void Start()
        {
            base.Start();
            maxHealth = Mathf.RoundToInt(maxHealth * (1 + GameManager.Instance.currentChapter * 0.5f));
            currentHealth = maxHealth;
            damage = Mathf.RoundToInt(damage * (1 + GameManager.Instance.currentChapter * 0.3f));
            specialAttackTimer = specialAttackCooldown;
        }

        protected override void Update()
        {
            base.Update();
            
            if (!isDead)
            {
                UpdateSpecialAttackTimer();
                CheckPhaseTransition();
            }
        }

        private void UpdateSpecialAttackTimer()
        {
            if (specialAttackTimer > 0)
            {
                specialAttackTimer -= Time.deltaTime;
            }
            else if (currentState == EnemyState.Chase || currentState == EnemyState.Attack)
            {
                PerformSpecialAttack();
                specialAttackTimer = specialAttackCooldown / currentPhase;
            }
        }

        private void CheckPhaseTransition()
        {
            if (phaseTransitioning || isDead) return;

            float healthPercent = (float)currentHealth / maxHealth;

            for (int i = phaseCount - 1; i >= 0; i--)
            {
                if (healthPercent <= phaseHealthThresholds[i] && currentPhase <= i + 1)
                {
                    StartCoroutine(PhaseTransition(i + 1));
                    break;
                }
            }
        }

        private IEnumerator PhaseTransition(int newPhase)
        {
            phaseTransitioning = true;
            currentPhase = newPhase;

            if (phaseEffects != null && phaseEffects[newPhase - 1] != null)
            {
                Instantiate(phaseEffects[newPhase - 1], transform.position, Quaternion.identity, transform);
            }

            if (animator != null)
            {
                animator.SetTrigger("PhaseTransition");
            }

            if (newPhase == phaseCount)
            {
                isEnraged = true;
                moveSpeed *= enrageMultiplier;
                damage = Mathf.RoundToInt(damage * enrageMultiplier);
                attackCooldown *= 0.7f;
            }

            rb.velocity = Vector2.zero;
            yield return new WaitForSeconds(1.5f);

            phaseTransitioning = false;
        }

        protected override void HandleChase()
        {
            if (isAttacking || phaseTransitioning) return;
            base.HandleChase();
        }

        private void PerformSpecialAttack()
        {
            if (phaseTransitioning || isDead) return;

            switch (currentPhase)
            {
                case 1:
                    StartCoroutine(ShootMissiles(3));
                    break;
                case 2:
                    StartCoroutine(FireLaserBeam());
                    break;
                case 3:
                    StartCoroutine(EnrageAttack());
                    break;
            }
        }

        private IEnumerator ShootMissiles(int count)
        {
            isAttacking = true;
            
            for (int i = 0; i < count; i++)
            {
                if (missilePrefab != null && projectileSpawnPoint != null)
                {
                    Vector2 direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
                    direction += new Vector2(Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f));
                    direction.Normalize();

                    GameObject missile = Instantiate(
                        missilePrefab,
                        projectileSpawnPoint.position,
                        Quaternion.identity
                    );

                    Player.Projectile missileComponent = missile.GetComponent<Player.Projectile>();
                    if (missileComponent != null)
                    {
                        missileComponent.Initialize(direction, 8f, damage * 2, false);
                    }
                }
                yield return new WaitForSeconds(0.3f);
            }

            isAttacking = false;
        }

        private IEnumerator FireLaserBeam()
        {
            isAttacking = true;

            if (animator != null)
            {
                animator.SetTrigger("ChargeLaser");
            }

            yield return new WaitForSeconds(1f);

            if (laserBeamPrefab != null)
            {
                Vector2 direction = player.position.x > transform.position.x ? Vector2.right : Vector2.left;
                GameObject laser = Instantiate(
                    laserBeamPrefab,
                    transform.position + new Vector3(direction.x * 2f, 0, 0),
                    Quaternion.identity
                );

                LaserBeam laserComponent = laser.GetComponent<LaserBeam>();
                if (laserComponent != null)
                {
                    laserComponent.Initialize(direction, damage * 3, 2f);
                }
            }

            yield return new WaitForSeconds(2f);
            isAttacking = false;
        }

        private IEnumerator EnrageAttack()
        {
            isAttacking = true;

            if (animator != null)
            {
                animator.SetTrigger("EnrageAttack");
            }

            yield return new WaitForSeconds(0.5f);

            StartCoroutine(ShootMissiles(5));
            StartCoroutine(FireLaserBeam());

            yield return new WaitForSeconds(3f);
            isAttacking = false;
        }

        protected override void Die()
        {
            isDead = true;
            currentState = EnemyState.Dead;

            Player.PlayerStats playerStats = player?.GetComponent<Player.PlayerStats>();
            if (playerStats != null)
            {
                playerStats.AddCredits(creditReward * currentPhase);
            }

            EventManager.TriggerEvent(EventNames.LevelCompleted);

            if (animator != null)
            {
                animator.SetTrigger("BossDefeated");
            }

            Destroy(gameObject, 3f);
        }
    }
}
