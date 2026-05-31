using UnityEngine;
using System.Collections.Generic;
using CyberpunkAction.Core;

namespace CyberpunkAction.Networking
{
    public class PvPArenaManager : MonoBehaviour
    {
        public static PvPArenaManager Instance { get; private set; }

        [Header("竞技场设置")]
        public bool isArenaActive = false;
        public GameMode gameMode;
        public int targetKills = 10;
        public float matchTimeLimit = 300f;
        public float respawnDelay = 3f;
        public float matchStartTime;
        public float matchTimeRemaining;

        [Header("玩家状态")]
        private Dictionary<string, PvPPlayerStats> playerStats = new Dictionary<string, PvPPlayerStats>();
        private Dictionary<string, float> respawnTimers = new Dictionary<string, float>();
        private Dictionary<string, Transform> spawnPoints = new Dictionary<string, Transform>();

        [Header("分数板")]
        public Text scoreDisplay;
        public Text timerDisplay;
        public GameObject matchResultPanel;
        public Text matchResultText;

        [Header("竞技场边界")]
        public Transform arenaMin;
        public Transform arenaMax;

        [Header("竞技场生成点")]
        public Transform[] team1SpawnPoints;
        public Transform[] team2SpawnPoints;

        private bool matchEnded = false;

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

        private void Update()
        {
            if (!isArenaActive || matchEnded || NetworkManager.Instance == null) return;

            UpdateMatchTimer();
            UpdateRespawnTimers();
            CheckWinCondition();
            UpdateScoreDisplay();
            CheckArenaBoundary();
        }

        public void InitializeArena(RoomData room)
        {
            if (room == null) return;

            isArenaActive = true;
            gameMode = room.gameMode;
            matchEnded = false;
            matchStartTime = Time.time;
            matchTimeRemaining = matchTimeLimit;
            playerStats.Clear();
            respawnTimers.Clear();

            int team1Count = 0;
            int team2Count = 0;

            foreach (var player in room.players)
            {
                playerStats[player.playerId] = new PvPPlayerStats
                {
                    playerId = player.playerId,
                    playerName = player.playerName,
                    teamId = player.teamId,
                    kills = 0,
                    deaths = 0,
                    damageDealt = 0,
                    damageTaken = 0,
                    score = 0,
                    isAlive = true
                };

                if (player.teamId == 1) team1Count++;
                else team2Count++;
            }

            SpawnAllPlayers();

            if (NetworkManager.Instance.isHost)
            {
                EventManager.Subscribe<string>(EventNames.PlayerDamaged, OnPlayerDamaged);
                EventManager.Subscribe(EventNames.PlayerDied, OnLocalPlayerDied);
            }
        }

        private void SpawnAllPlayers()
        {
            if (NetworkManager.Instance == null) return;

            foreach (var player in NetworkManager.Instance.networkPlayers.Values)
            {
                SpawnPlayer(player);
            }
        }

        private void SpawnPlayer(NetworkPlayer player)
        {
            Transform[] spawnPointsArray = player.teamId == 1 ? team1SpawnPoints : team2SpawnPoints;
            if (spawnPointsArray == null || spawnPointsArray.Length == 0) return;

            int spawnIndex = player.teamId == 1 
                ? Random.Range(0, team1SpawnPoints.Length) 
                : Random.Range(0, team2SpawnPoints.Length);

            Transform spawnPoint = spawnPointsArray[spawnIndex];
            spawnPoints[player.playerId] = spawnPoint;

            if (player.playerId == NetworkManager.Instance.localPlayerId)
            {
                Player.PlayerController localPlayer = FindObjectOfType<Player.PlayerController>();
                if (localPlayer != null)
                {
                    localPlayer.transform.position = spawnPoint.position;
                    
                    Player.PlayerStats stats = localPlayer.GetComponent<Player.PlayerStats>();
                    if (stats != null)
                    {
                        stats.Heal(stats.maxHealth);
                        stats.RestoreEnergy(stats.maxEnergy);
                    }
                }
            }
            else
            {
                NetworkPlayerSynchronizer sync = FindSynchronizerById(player.playerId);
                if (sync == null)
                {
                    GameObject remotePlayer = new GameObject($"RemotePlayer_{player.playerName}");
                    remotePlayer.AddComponent<SpriteRenderer>();
                    remotePlayer.AddComponent<Animator>();
                    remotePlayer.AddComponent<Rigidbody2D>();
                    remotePlayer.AddComponent<Player.PlayerStats>();
                    remotePlayer.tag = "Player";

                    sync = remotePlayer.AddComponent<NetworkPlayerSynchronizer>();
                    sync.Initialize(player, false);
                }

                sync.transform.position = spawnPoint.position;
                sync.teamId = player.teamId;

                if (sync.playerStats != null)
                {
                    sync.playerStats.Heal(sync.playerStats.maxHealth);
                    sync.playerStats.RestoreEnergy(sync.playerStats.maxEnergy);
                }
            }

            if (playerStats.TryGetValue(player.playerId, out PvPPlayerStats stats))
            {
                stats.isAlive = true;
            }
        }

        private void UpdateMatchTimer()
        {
            matchTimeRemaining = matchTimeLimit - (Time.time - matchStartTime);
            
            if (matchTimeRemaining <= 0)
            {
                EndMatch(GetWinnerByScore());
            }

            if (timerDisplay != null)
            {
                int minutes = Mathf.FloorToInt(matchTimeRemaining / 60f);
                int seconds = Mathf.FloorToInt(matchTimeRemaining % 60f);
                timerDisplay.text = $"{minutes:00}:{seconds:00}";
            }
        }

        private void UpdateRespawnTimers()
        {
            List<string> toRemove = new List<string>();
            foreach (var kvp in respawnTimers)
            {
                respawnTimers[kvp.Key] -= Time.deltaTime;
                if (respawnTimers[kvp.Key] <= 0)
                {
                    toRemove.Add(kvp.Key);
                    
                    if (NetworkManager.Instance.networkPlayers.TryGetValue(kvp.Key, out NetworkPlayer player))
                    {
                        SpawnPlayer(player);
                    }
                }
            }

            foreach (var key in toRemove)
            {
                respawnTimers.Remove(key);
            }
        }

        private void CheckWinCondition()
        {
            if (gameMode == GameMode.PvPDeathmatch)
            {
                foreach (var kvp in playerStats)
                {
                    if (kvp.Value.kills >= targetKills)
                    {
                        EndMatch(kvp.Key);
                        return;
                    }
                }
            }
        }

        private string GetWinnerByScore()
        {
            int maxScore = -1;
            string winnerId = "";

            foreach (var kvp in playerStats)
            {
                if (kvp.Value.score > maxScore)
                {
                    maxScore = kvp.Value.score;
                    winnerId = kvp.Key;
                }
            }

            return winnerId;
        }

        private void EndMatch(string winnerId)
        {
            if (matchEnded || NetworkManager.Instance == null) return;
            matchEnded = true;

            MatchResult result = new MatchResult
            {
                winnerId = winnerId,
                winnerName = playerStats.TryGetValue(winnerId, out PvPPlayerStats winner) ? winner.playerName : "Unknown",
                winnerScore = winner != null ? winner.score : 0,
                loserScore = 0,
                kills = winner != null ? winner.kills : 0,
                deaths = winner != null ? winner.deaths : 0,
                matchDuration = matchTimeLimit - matchTimeRemaining,
                playerStats = new List<PlayerMatchStats>()
            };

            foreach (var kvp in playerStats)
            {
                result.playerStats.Add(new PlayerMatchStats
                {
                    playerId = kvp.Key,
                    playerName = kvp.Value.playerName,
                    kills = kvp.Value.kills,
                    deaths = kvp.Value.deaths,
                    damageDealt = kvp.Value.damageDealt,
                    damageTaken = kvp.Value.damageTaken,
                    score = kvp.Value.score
                });

                if (kvp.Key != winnerId)
                {
                    result.loserScore = kvp.Value.score;
                }
            }

            if (matchResultPanel != null)
            {
                matchResultPanel.SetActive(true);
                if (matchResultText != null)
                {
                    if (winnerId == NetworkManager.Instance.localPlayerId)
                    {
                        matchResultText.text = "胜利!";
                        matchResultText.color = Color.green;
                    }
                    else
                    {
                        matchResultText.text = "失败";
                        matchResultText.color = Color.red;
                    }
                }
            }

            if (NetworkManager.Instance.isHost)
            {
                NetworkManager.Instance.EndGame(result);
            }
        }

        private void UpdateScoreDisplay()
        {
            if (scoreDisplay == null) return;

            string text = "";
            foreach (var kvp in playerStats)
            {
                string teamColor = kvp.Value.teamId == 1 ? "<color=blue>" : "<color=red>";
                text += $"{teamColor}{kvp.Value.playerName}</color>: {kvp.Value.kills} K / {kvp.Value.deaths} D / {kvp.Value.score} P\n";
            }
            scoreDisplay.text = text;
        }

        private void CheckArenaBoundary()
        {
            if (arenaMin == null || arenaMax == null) return;

            Player.PlayerController localPlayer = FindObjectOfType<Player.PlayerController>();
            if (localPlayer != null)
            {
                Vector3 pos = localPlayer.transform.position;
                pos.x = Mathf.Clamp(pos.x, arenaMin.position.x, arenaMax.position.x);
                pos.y = Mathf.Clamp(pos.y, arenaMin.position.y, arenaMax.position.y);
                
                if (localPlayer.transform.position != pos)
                {
                    localPlayer.transform.position = pos;
                    Player.PlayerStats stats = localPlayer.GetComponent<Player.PlayerStats>();
                    if (stats != null)
                    {
                        stats.TakeDamage(5);
                    }
                }
            }
        }

        public void HandleDamageEvent(string payload)
        {
        }

        private void OnPlayerDamaged(string playerId)
        {
        }

        private void OnLocalPlayerDied()
        {
            if (!isArenaActive || matchEnded) return;
            if (NetworkManager.Instance == null) return;

            string localId = NetworkManager.Instance.localPlayerId;
            
            if (playerStats.TryGetValue(localId, out PvPPlayerStats stats))
            {
                stats.deaths++;
                stats.isAlive = false;
                respawnTimers[localId] = respawnDelay;
            }

            NetworkPlayerSynchronizer[] syncs = FindObjectsOfType<NetworkPlayerSynchronizer>();
            foreach (var sync in syncs)
            {
                if (sync.PlayerId != localId && sync.playerStats != null && sync.playerStats.currentHealth > 0)
                {
                    if (playerStats.TryGetValue(sync.PlayerId, out PvPPlayerStats killerStats))
                    {
                        killerStats.kills++;
                        killerStats.score += 100;
                    }
                    break;
                }
            }
        }

        public void RegisterPlayerDamage(string attackerId, string victimId, int damage)
        {
            if (playerStats.TryGetValue(attackerId, out PvPPlayerStats attackerStats))
            {
                attackerStats.damageDealt += damage;
            }

            if (playerStats.TryGetValue(victimId, out PvPPlayerStats victimStats))
            {
                victimStats.damageTaken += damage;
            }

            if (NetworkManager.Instance != null && NetworkManager.Instance.isHost)
            {
                PvPDamageEvent damageEvent = new PvPDamageEvent
                {
                    attackerId = attackerId,
                    victimId = victimId,
                    damage = damage
                };
                
                NetworkManager.Instance.BroadcastMessage(
                    MessageType.PvPDamage, 
                    JsonUtility.ToJson(damageEvent)
                );
            }
        }

        public void RegisterPlayerKill(string killerId, string victimId)
        {
            if (playerStats.TryGetValue(killerId, out PvPPlayerStats killerStats))
            {
                killerStats.kills++;
                killerStats.score += 100;
            }

            if (playerStats.TryGetValue(victimId, out PvPPlayerStats victimStats))
            {
                victimStats.deaths++;
                victimStats.isAlive = false;
                respawnTimers[victimId] = respawnDelay;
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

        public void LeaveArena()
        {
            isArenaActive = false;
            matchEnded = true;
            playerStats.Clear();
            respawnTimers.Clear();

            EventManager.Unsubscribe<string>(EventNames.PlayerDamaged, OnPlayerDamaged);
            EventManager.Unsubscribe(EventNames.PlayerDied, OnLocalPlayerDied);

            foreach (var sync in FindObjectsOfType<NetworkPlayerSynchronizer>())
            {
                if (!sync.isLocalPlayer)
                {
                    Destroy(sync.gameObject);
                }
            }

            if (matchResultPanel != null)
            {
                matchResultPanel.SetActive(false);
            }
        }

        public PvPPlayerStats GetPlayerStats(string playerId)
        {
            return playerStats.TryGetValue(playerId, out PvPPlayerStats stats) ? stats : null;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }

    [System.Serializable]
    public class PvPPlayerStats
    {
        public string playerId;
        public string playerName;
        public int teamId;
        public int kills;
        public int deaths;
        public int damageDealt;
        public int damageTaken;
        public int score;
        public bool isAlive;
    }

    [System.Serializable]
    public class PvPDamageEvent
    {
        public string attackerId;
        public string victimId;
        public int damage;
        public long timestamp;
    }
}
