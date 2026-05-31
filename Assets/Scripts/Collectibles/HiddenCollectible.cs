using UnityEngine;
using CyberpunkAction.Core;

namespace CyberpunkAction.Collectibles
{
    public class HiddenCollectible : MonoBehaviour
    {
        [Header("收集物设置")]
        public string collectibleId;
        public CollectibleType collectibleType;
        public bool isCollected = false;
        public bool isHidden = true;

        [Header("发现条件")]
        public float detectRange = 1f;
        public bool requireScan = false;

        [Header("奖励")]
        public int creditReward = 100;
        public GameObject collectEffect;
        public AudioClip collectSound;

        [Header("视觉")]
        public SpriteRenderer spriteRenderer;
        public ParticleSystem glowEffect;
        public GameObject hintPrompt;

        public enum CollectibleType
        {
            Secret,
            Weapon,
            EnemyLog,
            BossData,
            Lore
        }

        private void Start()
        {
            if (spriteRenderer != null && isHidden)
            {
                spriteRenderer.color = new Color(1f, 1f, 1f, 0f);
            }

            if (glowEffect != null)
            {
                glowEffect.Stop();
            }

            if (hintPrompt != null)
            {
                hintPrompt.SetActive(false);
            }
        }

        private void Update()
        {
            if (isCollected) return;

            CheckPlayerProximity();
        }

        private void CheckPlayerProximity()
        {
            Player.PlayerController player = FindObjectOfType<Player.PlayerController>();
            if (player == null) return;

            float distance = Vector2.Distance(transform.position, player.transform.position);

            if (distance <= detectRange)
            {
                if (isHidden)
                {
                    RevealCollectible();
                }

                if (hintPrompt != null)
                {
                    hintPrompt.SetActive(true);
                }

                if (Input.GetKeyDown(KeyCode.E))
                {
                    Collect();
                }
            }
            else
            {
                if (hintPrompt != null)
                {
                    hintPrompt.SetActive(false);
                }
            }
        }

        private void RevealCollectible()
        {
            isHidden = false;

            if (spriteRenderer != null)
            {
                StartCoroutine(FadeInSprite());
            }

            if (glowEffect != null)
            {
                glowEffect.Play();
            }

            AudioManager.Instance?.PlaySFX("secret_reveal");
        }

        private System.Collections.IEnumerator FadeInSprite()
        {
            float duration = 1f;
            float timer = 0f;
            Color startColor = spriteRenderer.color;
            Color endColor = new Color(1f, 1f, 1f, 1f);

            while (timer < duration)
            {
                timer += Time.deltaTime;
                spriteRenderer.color = Color.Lerp(startColor, endColor, timer / duration);
                yield return null;
            }
        }

        public void Collect()
        {
            if (isCollected) return;

            isCollected = true;

            switch (collectibleType)
            {
                case CollectibleType.Secret:
                    CollectibleManager.Instance?.NotifySecretDiscovered(collectibleId);
                    break;
                case CollectibleType.Weapon:
                    CollectibleManager.Instance?.NotifyWeaponDiscovered(collectibleId);
                    break;
                case CollectibleType.EnemyLog:
                    CollectibleManager.Instance?.NotifyEnemyDiscovered(collectibleId);
                    break;
                case CollectibleType.BossData:
                    CollectibleManager.Instance?.NotifyBossDiscovered(collectibleId);
                    break;
            }

            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats != null && creditReward > 0)
            {
                playerStats.AddCredits(creditReward);
            }

            if (collectEffect != null)
            {
                Instantiate(collectEffect, transform.position, Quaternion.identity);
            }

            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = false;
            }

            if (glowEffect != null)
            {
                glowEffect.Stop();
            }

            if (hintPrompt != null)
            {
                hintPrompt.SetActive(false);
            }

            EventManager.TriggerEvent(EventNames.ItemCollected, collectibleType.ToString());
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectRange);
        }
    }
}
