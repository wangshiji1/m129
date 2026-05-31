using UnityEngine;
using System;
using System.Collections.Generic;
using CyberpunkAction.Core;

namespace CyberpunkAction.Networking
{
    public class NetworkManager : MonoBehaviour
    {
        public static NetworkManager Instance { get; private set; }

        [Header("网络设置")]
        public string serverAddress = "127.0.0.1";
        public int serverPort = 7777;
        public float sendRate = 30f;
        public float interpolationDelay = 0.1f;

        [Header("当前状态")]
        public NetworkState currentState;
        public GameMode currentGameMode;
        public bool isHost;
        public bool isClient;
        public string localPlayerId;
        public string localPlayerName = "玩家";

        [Header("房间信息")]
        public RoomData currentRoom;
        public List<RoomData> availableRooms = new List<RoomData>();
        public Dictionary<string, NetworkPlayer> networkPlayers = new Dictionary<string, NetworkPlayer>();

        [Header("事件")]
        public Action<NetworkState> OnNetworkStateChanged;
        public Action<NetworkPlayer> OnPlayerJoined;
        public Action<NetworkPlayer> OnPlayerLeft;
        public Action<RoomData> OnRoomJoined;
        public Action<MatchResult> OnMatchEnded;

        private float sendTimer;
        private readonly Queue<NetworkMessage> messageQueue = new Queue<NetworkMessage>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeNetwork();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeNetwork()
        {
            currentState = NetworkState.Disconnected;
            localPlayerId = Guid.NewGuid().ToString("N");
            currentGameMode = GameMode.SinglePlayer;
        }

        private void Update()
        {
            if (currentState == NetworkState.InGame)
            {
                sendTimer += Time.deltaTime;
                if (sendTimer >= 1f / sendRate)
                {
                    sendTimer = 0f;
                    SendPlayerState();
                    ProcessOutgoingMessages();
                }

                ProcessIncomingMessages();
            }
        }

        public void ConnectToServer()
        {
            ChangeState(NetworkState.Connecting);
            SimulateConnection();
        }

        public void Disconnect()
        {
            networkPlayers.Clear();
            currentRoom = null;
            isHost = false;
            isClient = false;
            ChangeState(NetworkState.Disconnected);
            currentGameMode = GameMode.SinglePlayer;
        }

        private void SimulateConnection()
        {
            Invoke(nameof(OnConnected), 0.5f);
        }

        private void OnConnected()
        {
            ChangeState(NetworkState.Connected);
            ChangeState(NetworkState.InLobby);
            RefreshRoomList();
        }

        public void CreateRoom(string roomName, GameMode mode, int maxPlayers = 4, string password = "")
        {
            RoomData newRoom = new RoomData
            {
                roomId = Guid.NewGuid().ToString("N"),
                roomName = roomName,
                hostId = localPlayerId,
                maxPlayers = maxPlayers,
                currentPlayers = 1,
                gameMode = mode,
                chapterId = GameManager.Instance.currentChapter,
                levelId = GameManager.Instance.currentLevel,
                players = new List<NetworkPlayer>(),
                isPlaying = false,
                hasPassword = !string.IsNullOrEmpty(password),
                password = password
            };

            currentRoom = newRoom;
            isHost = true;
            isClient = true;

            NetworkPlayer localPlayer = CreateLocalPlayer();
            localPlayer.isHost = true;
            newRoom.players.Add(localPlayer);
            networkPlayers[localPlayerId] = localPlayer;

            availableRooms.Add(newRoom);
            ChangeState(NetworkState.InRoom);
            OnRoomJoined?.Invoke(newRoom);
        }

        public void JoinRoom(string roomId, string password = "")
        {
            RoomData room = availableRooms.Find(r => r.roomId == roomId);
            if (room == null) return;

            if (room.hasPassword && room.password != password)
            {
                Debug.LogError("密码错误");
                return;
            }

            if (room.currentPlayers >= room.maxPlayers)
            {
                Debug.LogError("房间已满");
                return;
            }

            currentRoom = room;
            isHost = false;
            isClient = true;
            currentGameMode = room.gameMode;

            NetworkPlayer localPlayer = CreateLocalPlayer();
            room.players.Add(localPlayer);
            room.currentPlayers++;
            networkPlayers[localPlayerId] = localPlayer;

            ChangeState(NetworkState.InRoom);
            OnRoomJoined?.Invoke(room);

            BroadcastMessage(MessageType.PlayerJoin, JsonUtility.ToJson(localPlayer));
        }

        public void LeaveRoom()
        {
            if (currentRoom != null)
            {
                BroadcastMessage(MessageType.PlayerLeave, localPlayerId);
                currentRoom.players.RemoveAll(p => p.playerId == localPlayerId);
                currentRoom.currentPlayers--;

                if (isHost && currentRoom.players.Count > 0)
                {
                    currentRoom.hostId = currentRoom.players[0].playerId;
                    currentRoom.players[0].isHost = true;
                }
                else if (currentRoom.players.Count == 0)
                {
                    availableRooms.Remove(currentRoom);
                }
            }

            networkPlayers.Clear();
            currentRoom = null;
            isHost = false;
            ChangeState(NetworkState.InLobby);
        }

        public void SetPlayerReady(bool ready)
        {
            if (networkPlayers.TryGetValue(localPlayerId, out NetworkPlayer player))
            {
                player.isReady = ready;
                BroadcastMessage(MessageType.PlayerState, JsonUtility.ToJson(player));
            }

            if (isHost && CheckAllPlayersReady())
            {
                StartGame();
            }
        }

        private bool CheckAllPlayersReady()
        {
            if (currentRoom == null) return false;
            foreach (var player in currentRoom.players)
            {
                if (!player.isReady) return false;
            }
            return currentRoom.players.Count >= 2;
        }

        public void StartGame()
        {
            if (!isHost || currentRoom == null) return;

            currentRoom.isPlaying = true;
            currentGameMode = currentRoom.gameMode;
            ChangeState(NetworkState.InGame);

            BroadcastMessage(MessageType.GameStart, JsonUtility.ToJson(currentRoom));

            if (currentGameMode == GameMode.CoopCampaign)
            {
                GameManager.Instance.LoadLevel(currentRoom.chapterId, currentRoom.levelId);
            }
            else if (currentGameMode == GameMode.PvPArena || currentGameMode == GameMode.PvPDeathmatch)
            {
                PvPArenaManager.Instance?.InitializeArena(currentRoom);
            }
        }

        public void EndGame(MatchResult result)
        {
            BroadcastMessage(MessageType.GameEnd, JsonUtility.ToJson(result));
            OnMatchEnded?.Invoke(result);
            ChangeState(NetworkState.InRoom);

            if (currentRoom != null)
            {
                currentRoom.isPlaying = false;
                foreach (var player in currentRoom.players)
                {
                    player.isReady = false;
                }
            }
        }

        public void RefreshRoomList()
        {
        }

        private NetworkPlayer CreateLocalPlayer()
        {
            return new NetworkPlayer
            {
                playerId = localPlayerId,
                playerName = localPlayerName,
                teamId = 0,
                characterId = 0,
                isReady = false,
                isHost = isHost,
                position = transform.position,
                rotation = transform.rotation,
                state = new PlayerStateData(),
                skinId = Systems.SkinSystem.Instance?.currentSkinId ?? "default",
                weaponSkinId = "default",
                effectId = "default"
            };
        }

        private void SendPlayerState()
        {
            if (!networkPlayers.TryGetValue(localPlayerId, out NetworkPlayer player)) return;

            Player.PlayerController controller = FindObjectOfType<Player.PlayerController>();
            Player.PlayerStats stats = FindObjectOfType<Player.PlayerStats>();
            Player.PlayerCombat combat = FindObjectOfType<Player.PlayerCombat>();

            if (controller != null && stats != null)
            {
                player.position = controller.transform.position;
                player.rotation = controller.transform.rotation;
                
                var field = typeof(Player.PlayerController).GetField("horizontalInput",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                float input = field != null ? (float)field.GetValue(controller) : 0f;

                var rbField = typeof(Player.PlayerController).GetField("rb",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                Rigidbody2D rb = rbField != null ? (Rigidbody2D)rbField.GetValue(controller) : null;

                player.state = new PlayerStateData
                {
                    health = stats.currentHealth,
                    maxHealth = stats.maxHealth,
                    energy = stats.currentEnergy,
                    maxEnergy = stats.maxEnergy,
                    isGrounded = IsGrounded(controller),
                    isDodging = (bool)typeof(Player.PlayerController).GetField("isDodging",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(controller),
                    isAttacking = (bool)typeof(Player.PlayerCombat).GetField("isAttacking",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(combat),
                    isUltimateActive = (bool)typeof(Player.PlayerCombat).GetField("isUltimateActive",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(combat),
                    horizontalInput = input,
                    verticalVelocity = rb != null ? rb.velocity.y : 0f,
                    currentScore = 0
                };

                BroadcastMessage(MessageType.PlayerTransform, JsonUtility.ToJson(player));
            }
        }

        private bool IsGrounded(Player.PlayerController controller)
        {
            var groundCheck = typeof(Player.PlayerController).GetField("groundCheck",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(controller) as Transform;
            var groundCheckDistance = (float)typeof(Player.PlayerController).GetField("groundCheckDistance",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(controller);
            var groundLayer = (LayerMask)typeof(Player.PlayerController).GetField("groundLayer",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(controller);

            if (groundCheck != null)
            {
                return Physics2D.OverlapCircle(groundCheck.position, groundCheckDistance, groundLayer);
            }
            return false;
        }

        public void BroadcastMessage(MessageType type, string payload)
        {
            NetworkMessage message = new NetworkMessage
            {
                type = type,
                senderId = localPlayerId,
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                payload = payload
            };

            messageQueue.Enqueue(message);
            HandleMessage(message);
        }

        private void ProcessOutgoingMessages()
        {
        }

        private void ProcessIncomingMessages()
        {
        }

        private void HandleMessage(NetworkMessage message)
        {
            switch (message.type)
            {
                case MessageType.PlayerJoin:
                    HandlePlayerJoin(message.payload);
                    break;
                case MessageType.PlayerLeave:
                    HandlePlayerLeave(message.payload);
                    break;
                case MessageType.PlayerTransform:
                    HandlePlayerTransform(message.payload);
                    break;
                case MessageType.PlayerState:
                    HandlePlayerState(message.payload);
                    break;
                case MessageType.PlayerSkill:
                    HandlePlayerSkill(message.payload);
                    break;
                case MessageType.PvPDamage:
                    HandlePvPDamage(message.payload);
                    break;
                case MessageType.GameStart:
                    HandleGameStart(message.payload);
                    break;
                case MessageType.GameEnd:
                    HandleGameEnd(message.payload);
                    break;
            }
        }

        private void HandlePlayerJoin(string payload)
        {
            NetworkPlayer player = JsonUtility.FromJson<NetworkPlayer>(payload);
            if (player != null && !networkPlayers.ContainsKey(player.playerId))
            {
                networkPlayers[player.playerId] = player;
                OnPlayerJoined?.Invoke(player);

                if (currentRoom != null && !currentRoom.players.Exists(p => p.playerId == player.playerId))
                {
                    currentRoom.players.Add(player);
                    currentRoom.currentPlayers++;
                }
            }
        }

        private void HandlePlayerLeave(string playerId)
        {
            if (networkPlayers.TryGetValue(playerId, out NetworkPlayer player))
            {
                networkPlayers.Remove(playerId);
                OnPlayerLeft?.Invoke(player);

                if (currentRoom != null)
                {
                    currentRoom.players.RemoveAll(p => p.playerId == playerId);
                    currentRoom.currentPlayers--;
                }
            }
        }

        private void HandlePlayerTransform(string payload)
        {
            NetworkPlayer player = JsonUtility.FromJson<NetworkPlayer>(payload);
            if (player != null && player.playerId != localPlayerId)
            {
                if (networkPlayers.TryGetValue(player.playerId, out NetworkPlayer existingPlayer))
                {
                    existingPlayer.position = player.position;
                    existingPlayer.rotation = player.rotation;
                    existingPlayer.state = player.state;

                    NetworkPlayerSynchronizer sync = FindNetworkPlayerSync(player.playerId);
                    if (sync != null)
                    {
                        sync.UpdateState(player);
                    }
                }
            }
        }

        private void HandlePlayerState(string payload)
        {
            NetworkPlayer player = JsonUtility.FromJson<NetworkPlayer>(payload);
            if (player != null && networkPlayers.TryGetValue(player.playerId, out NetworkPlayer existing))
            {
                existing.isReady = player.isReady;
            }
        }

        private void HandlePlayerSkill(string payload)
        {
            SkillSyncData skillData = JsonUtility.FromJson<SkillSyncData>(payload);
            if (skillData != null)
            {
                Effects.EffectManager.Instance?.PlayNetworkEffect(skillData);
            }
        }

        private void HandlePvPDamage(string payload)
        {
            PvPArenaManager.Instance?.HandleDamageEvent(payload);
        }

        private void HandleGameStart(string payload)
        {
            RoomData room = JsonUtility.FromJson<RoomData>(payload);
            if (room != null)
            {
                currentRoom = room;
                currentRoom.isPlaying = true;
                ChangeState(NetworkState.InGame);
            }
        }

        private void HandleGameEnd(string payload)
        {
            MatchResult result = JsonUtility.FromJson<MatchResult>(payload);
            if (result != null)
            {
                OnMatchEnded?.Invoke(result);
            }
        }

        private NetworkPlayerSynchronizer FindNetworkPlayerSync(string playerId)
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

        private void ChangeState(NetworkState newState)
        {
            currentState = newState;
            OnNetworkStateChanged?.Invoke(newState);
        }

        public void SendSkillUsed(string skillType, Vector3 position, Vector3 direction, int damage)
        {
            SkillSyncData data = new SkillSyncData
            {
                skillType = skillType,
                position = position,
                direction = direction,
                damage = damage,
                effectId = Effects.EffectManager.Instance?.currentEffectId ?? "default"
            };

            BroadcastMessage(MessageType.PlayerSkill, JsonUtility.ToJson(data));
        }

        public List<NetworkPlayer> GetOtherPlayers()
        {
            List<NetworkPlayer> others = new List<NetworkPlayer>();
            foreach (var kvp in networkPlayers)
            {
                if (kvp.Key != localPlayerId)
                {
                    others.Add(kvp.Value);
                }
            }
            return others;
        }
    }
}
