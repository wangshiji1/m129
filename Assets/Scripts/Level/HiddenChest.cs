using UnityEngine;
using System.Collections.Generic;
using CyberpunkAction.Core;

namespace CyberpunkAction.Level
{
    public class HiddenChest : MonoBehaviour
    {
        [Header("宝箱设置")]
        public ChestType chestType;
        public bool isHidden = true;
        public bool isOpened = false;
        public int requiredEnemiesToUnlock = 0;

        [Header("奖励")]
        public int creditReward = 100;
        public EquipmentData equipmentReward;
        public string skinRewardId;

        [Header("组件")]
        public SpriteRenderer spriteRenderer;
        public Animator animator;
        public GameObject openEffect;
        public AudioClip openSound;

        private int enemiesKilled = 0;
        private List<Enemy.EnemyBase> linkedEnemies = new List<Enemy.EnemyBase>();

        public enum ChestType
        {
            Standard,
            Hidden,
            EnemyLocked,
            Secret
        }

        private void Start()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (isHidden && isHidden)
            {
                gameObject.SetActive(false);
            }

            if (chestType == ChestType.EnemyLocked)
            {
                EventManager.Subscribe<Enemy.EnemyBase>(EventNames.EnemyDied, OnEnemyDied);
            }
        }

        public void RegisterLinkedEnemy(Enemy.EnemyBase enemy)
        {
            if (!linkedEnemies.Contains(enemy))
            {
                linkedEnemies.Add(enemy);
            }
        }

        private void OnEnemyDied(Enemy.EnemyBase enemy)
        {
            if (linkedEnemies.Contains(enemy))
            {
                enemiesKilled++;
                if (enemiesKilled >= requiredEnemiesToUnlock)
                {
                    RevealChest();
                }
            }
        }

        public void RevealChest()
        {
            isHidden = false;
            gameObject.SetActive(true);

            if (animator != null)
            {
                animator.SetTrigger("Reveal");
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isOpened) return;
            if (isHidden) return;

            if (other.CompareTag("Player"))
            {
                OpenChest();
            }
        }

        private void OpenChest()
        {
            isOpened = true;

            if (animator != null)
            {
                animator.SetBool("IsOpened", true);
            }

            if (openEffect != null)
            {
                Instantiate(openEffect, transform.position, Quaternion.identity);
            }

            if (openSound != null)
            {
                AudioSource.PlayClipAtPoint(openSound, transform.position);
            }

            GiveRewards();

            EventManager.TriggerEvent(EventNames.ChestOpened, chestType.ToString());
        }

        private void GiveRewards()
        {
            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats == null) return;

            if (creditReward > 0)
            {
                playerStats.AddCredits(creditReward);
            }

            if (equipmentReward != null)
            {
                EquipmentSystem equipmentSystem = FindObjectOfType<EquipmentSystem>();
                if (equipmentSystem != null)
                {
                    equipmentSystem.AddEquipment(equipmentReward);
                }
            }

            if (!string.IsNullOrEmpty(skinRewardId))
            {
                SkinSystem skinSystem = FindObjectOfType<SkinSystem>();
                if (skinSystem != null)
                {
                    skinSystem.UnlockSkin(skinRewardId);
                }
            }
        }

        private void OnDestroy()
        {
            if (chestType == ChestType.EnemyLocked)
            {
                EventManager.Unsubscribe<Enemy.EnemyBase>(EventNames.EnemyDied, OnEnemyDied);
            }
        }
    }
}
