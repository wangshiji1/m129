using UnityEngine;
using System.Collections.Generic;
using CyberpunkAction.Core;
using CyberpunkAction.Level;

namespace CyberpunkAction.Networking
{
    public class CoopCampaignManager : MonoBehaviour
    {
        public static CoopCampaignManager Instance { get; private set; }

        [Header("合作设置")]
        public bool isCoopActive = false;
        public int teamDamageReduction = 30;
        public float reviveRange = 5f;
        public float reviveTime = 3f;

        [Header("玩家状态")]
        private Dictionary<string, bool> downedPlayers = new Dictionary<string, bool>();
        private Dictionary<string, float> reviveTimers = new Dictionary<string, float>();

        [Header("关卡协同")]
        public bool sharedProgress = true;
        public int teamKills = 0;
        public int teamCredits = 0;

        [Header("玩家生成点")]
        public Transform[] spawnPoints;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnEnable()
        {
            EventManager.Subscribe<Enemy.EnemyBase>(EventNames.EnemyDied, OnEnemyKilled);
            EventManager.Subscribe(EventNames.PlayerDied, OnLocalPlayerDied);
            EventManager.Subscribe<string>(EventNames.ItemCollected, OnItemCollected);
        }

        private void OnDisable()
        {
            EventManager.Unsubscribe<Enemy.EnemyBase>(EventNames.EnemyDied, OnEnemyKilled);
            EventManager.Unsubscribe(EventNames.PlayerDied, OnLocalPlayerDied);
            EventManager.Unsubscribe<string>(EventNames.ItemCollected, OnItemCollected);
        }

        private void Update()
        {
            if (!isCoopActive || NetworkManager.Instance == null) return;

            UpdateReviveSystem();
            CheckTeamWinCondition();
        }

        public void InitializeCoop()
        {
            isCoopActive = true;
            downedPlayers.Clear();
            reviveTimers.Clear();
            teamKills = 0;
            teamCredits = 0;

            SpawnCoopPlayers();
        }

        private void SpawnCoopPlayers()
        {
            if (NetworkManager.Instance == null || spawnPoints == null) return;

            List<NetworkPlayer> players = new List<NetworkPlayer>(NetworkManager.Instance.networkPlayers.Values);
            
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerId == NetworkManager.Instance.localPlayerId)
                {
                    Player.PlayerController localPlayer = FindObjectOfType<Player.PlayerController>();
                    if (localPlayer != null && i < spawnPoints.Length)
                    {
                        localPlayer.transform.position = spawnPoints[i].position;
                    }
                }
            }

            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerId != NetworkManager.Instance.localPlayerId)
                {
                    SpawnRemotePlayer(players[i], i);
                }
            }
        }

        private void SpawnRemotePlayer(NetworkPlayer playerData, int spawnIndex)
        {
            GameObject remotePlayerPrefab = Resources.Load<GameObject>("Prefabs/NetworkPlayer");
            if (remotePlayerPrefab == null)
            {
                remotePlayerPrefab = new GameObject("RemotePlayer");
                remotePlayerPrefab.AddComponent<SpriteRenderer>();
                remotePlayerPrefab.AddComponent<Animator>();
                remotePlayerPrefab.AddComponent<Rigidbody2D>();
                remotePlayerPrefab.AddComponent<Player.PlayerStats>();
                remotePlayerPrefab.tag = "Player";
            }

            GameObject remotePlayer = Instantiate(remotePlayerPrefab);
            remotePlayer.name = $"Player_{playerData.playerName}";

            if (spawnIndex < spawnPoints.Length)
            {
                remotePlayer.transform.position = spawnPoints[spawnIndex].position;
            }

            NetworkPlayerSynchronizer synchronizer = remotePlayer.GetComponent<NetworkPlayerSynchronizer>();
            if (synchronizer == null)
            {
                synchronizer = remotePlayer.AddComponent<NetworkPlayerSynchronizer>();
            }

            synchronizer.Initialize(playerData, false);

            Player.PlayerStats stats = remotePlayer.GetComponent<Player.PlayerStats>();
            if (stats != null)
            {
                stats.maxHealth = playerData.state.maxHealth;
                stats.currentHealth = playerData.state.health;
                stats.maxEnergy = playerData.state.maxEnergy;
                stats.currentEnergy = playerData.state.energy;
            }
        }

        private void UpdateReviveSystem()
        {
            if (NetworkManager.Instance == null) return;

            Player.PlayerStats localStats = FindObjectOfType<Player.PlayerStats>();
            if (localStats != null && localStats.currentHealth <= 0 && !downedPlayers.ContainsKey(NetworkManager.Instance.localPlayerId))
            {
                downedPlayers[NetworkManager.Instance.localPlayerId] = true;
                reviveTimers[NetworkManager.Instance.localPlayerId] = reviveTime;
            }

            foreach (var player in NetworkManager.Instance.GetOtherPlayers())
            {
                if (player.state != null && player.state.health <= 0 && !downedPlayers.ContainsKey(player.playerId))
                {
                    downedPlayers[player.playerId] = true;
                    reviveTimers[player.playerId] = reviveTime;
                }
            }

            CheckReviveInteraction();
        }

        private void CheckReviveInteraction()
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Player.PlayerController localPlayer = FindObjectOfType<Player.PlayerController>();
                if (localPlayer == null) return;

                foreach (var kvp in downedPlayers)
                {
                    if (kvp.Key == NetworkManager.Instance.localPlayerId) continue;
                    if (!kvp.Value) continue;

                    NetworkPlayerSynchronizer sync = FindSynchronizerById(kvp.Key);
                    if (sync == null) continue;

                    float distance = Vector2.Distance(localPlayer.transform.position, sync.transform.position);
                    if (distance <= reviveRange)
                    {
                        RevivePlayer(kvp.Key);
                        break;
                    }
                }
            }
        }

        private void RevivePlayer(string playerId)
        {
            if (downedPlayers.TryGetValue(playerId, out bool isDown) && isDown)
            {
                downedPlayers[playerId] = false;

                NetworkPlayerSynchronizer sync = FindSynchronizerById(playerId);
                if (sync != null && sync.playerStats != null)
                {
                    sync.playerStats.Heal(sync.playerStats.maxHealth / 2);
                    sync.playerStats.RestoreEnergy(sync.playerStats.maxEnergy / 2);
                }

                if (playerId == NetworkManager.Instance.localPlayerId)
                {
                    Player.PlayerStats stats = FindObjectOfType<Player.PlayerStats>();
                    if (stats != null)
                    {
                        stats.Heal(stats.maxHealth / 2);
                        stats.RestoreEnergy(stats.maxEnergy / 2);
                    }
                }
            }
        }

        private NetworkPlayerSynchronizer FindSynchronizerById(string playerId)
        {
            NetworkPlayerSynchronizer[] syncs = FindObjectsOfType<NetworkPlayerSynchronizer>();
            foreach (var sync in syncs)
            {
                if (sync.PlayerId == playerId)
                {
                    return sync;
                }
            }
            return null;
        }

        private void OnEnemyKilled(Enemy.EnemyBase enemy)
        {
            if (!isCoopActive) return;
            teamKills++;

            if (sharedProgress)
            {
                Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
                if (playerStats != null)
                {
                    teamCredits += enemy.creditReward;
                }
            }
        }

        private void OnLocalPlayerDied()
        {
            if (!isCoopActive) return;
            if (NetworkManager.Instance == null) return;

            bool allDowned = true;
            foreach (var kvp in downedPlayers)
            {
                if (!kvp.Value)
                {
                    allDowned = false;
                    break;
                }
            }

            if (allDowned)
            {
                GameManager.Instance.GameOver();
            }
        }

        private void OnItemCollected(string itemType)
        {
            if (!isCoopActive || !sharedProgress) return;

            if (itemType == "Health" || itemType == "Energy")
            {
                Player.PlayerStats localStats = FindObjectOfType<Player.PlayerStats>();
                if (localStats != null)
                {
                    foreach (var sync in FindObjectsOfType<NetworkPlayerSynchronizer>())
                    {
                        if (sync.playerStats != null)
                        {
                            if (itemType == "Health")
                            {
                                sync.playerStats.Heal(20);
                            }
                            else
                            {
                                sync.playerStats.RestoreEnergy(20);
                            }
                        }
                    }
                }
            }
        }

        private void CheckTeamWinCondition()
        {
            if (LevelManager.Instance == null) return;
            if (LevelManager.Instance.enemiesKilled >= LevelManager.Instance.totalEnemies)
            {
                if (!LevelManager.Instance.isBossLevel)
                {
                    EventManager.TriggerEvent(EventNames.LevelCompleted);
                }
            }
        }

        public bool IsPlayerDowned(string playerId)
        {
            return downedPlayers.TryGetValue(playerId, out bool isDown) && isDown;
        }

        public void DeactivateCoop()
        {
            isCoopActive = false;
            downedPlayers.Clear();
            reviveTimers.Clear();

            foreach (var sync in FindObjectsOfType<NetworkPlayerSynchronizer>())
            {
                if (!sync.isLocalPlayer)
                {
                    Destroy(sync.gameObject);
                }
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
