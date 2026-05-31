using UnityEngine;
using System.Collections.Generic;
using CyberpunkAction.Core;

namespace CyberpunkAction.Level
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("关卡设置")]
        public int chapterNumber = 1;
        public int levelNumber = 1;
        public string levelName;

        [Header("关卡目标")]
        public int totalEnemies;
        public int enemiesKilled;
        public bool isBossLevel = false;
        public BossEnemy bossEnemy;

        [Header("检查点")]
        public List<Transform> checkpoints;
        public Transform currentCheckpoint;

        [Header("关卡元素")]
        public List<LaserTrap> laserTraps;
        public List<EnergyPickup> pickups;
        public List<HiddenChest> chests;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            InitializeLevel();
            EventManager.TriggerEvent(EventNames.LevelStarted);
        }

        private void InitializeLevel()
        {
            enemiesKilled = 0;
            totalEnemies = FindObjectsOfType<Enemy.EnemyBase>().Length;

            EventManager.Subscribe<Enemy.EnemyBase>(EventNames.EnemyDied, OnEnemyDied);
            EventManager.Subscribe(EventNames.LevelCompleted, OnLevelCompleted);

            if (checkpoints.Count > 0)
            {
                currentCheckpoint = checkpoints[0];
            }
        }

        private void OnEnemyDied(Enemy.EnemyBase enemy)
        {
            enemiesKilled++;

            if (!isBossLevel && enemiesKilled >= totalEnemies)
            {
                EventManager.TriggerEvent(EventNames.LevelCompleted);
            }
        }

        private void OnLevelCompleted()
        {
            GameManager.Instance.ChangeState(GameState.LevelComplete);
        }

        public void ActivateCheckpoint(int checkpointIndex)
        {
            if (checkpointIndex >= 0 && checkpointIndex < checkpoints.Count)
            {
                currentCheckpoint = checkpoints[checkpointIndex];
            }
        }

        public void RespawnPlayer()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null && currentCheckpoint != null)
            {
                player.transform.position = currentCheckpoint.position;
                
                Player.PlayerStats playerStats = player.GetComponent<Player.PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.Heal(playerStats.maxHealth / 2);
                    playerStats.RestoreEnergy(playerStats.maxEnergy / 2);
                }
            }
        }

        public void ToggleAllLasers(bool active)
        {
            foreach (LaserTrap trap in laserTraps)
            {
                trap.SetLaserActive(active);
            }
        }

        private void OnDestroy()
        {
            EventManager.Unsubscribe<Enemy.EnemyBase>(EventNames.EnemyDied, OnEnemyDied);
            EventManager.Unsubscribe(EventNames.LevelCompleted, OnLevelCompleted);

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
