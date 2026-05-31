using System;
using System.Collections.Generic;

namespace CyberpunkAction.Networking
{
    [Serializable]
    public class NetworkMessage
    {
        public MessageType type;
        public string senderId;
        public long timestamp;
        public string payload;
    }

    public enum MessageType
    {
        PlayerJoin,
        PlayerLeave,
        PlayerState,
        PlayerInput,
        PlayerTransform,
        PlayerHealth,
        PlayerSkill,
        ChatMessage,
        LevelLoaded,
        LevelSync,
        EnemySpawn,
        EnemyState,
        ItemPickup,
        GameStart,
        GameEnd,
        TeamSync,
        PvPAttack,
        PvPDamage,
        MatchResult,
        AchievementSync,
        SkinSync,
        EffectSync
    }

    [Serializable]
    public class NetworkPlayer
    {
        public string playerId;
        public string playerName;
        public int teamId;
        public int characterId;
        public bool isReady;
        public bool isHost;
        public Vector3Data position;
        public QuaternionData rotation;
        public PlayerStateData state;
        public string skinId;
        public string weaponSkinId;
        public string effectId;
    }

    [Serializable]
    public struct Vector3Data
    {
        public float x, y, z;

        public Vector3Data(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static implicit operator UnityEngine.Vector3(Vector3Data data)
        {
            return new UnityEngine.Vector3(data.x, data.y, data.z);
        }

        public static implicit operator Vector3Data(UnityEngine.Vector3 vec)
        {
            return new Vector3Data(vec.x, vec.y, vec.z);
        }
    }

    [Serializable]
    public struct QuaternionData
    {
        public float x, y, z, w;

        public QuaternionData(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static implicit operator UnityEngine.Quaternion(QuaternionData data)
        {
            return new UnityEngine.Quaternion(data.x, data.y, data.z, data.w);
        }

        public static implicit operator QuaternionData(UnityEngine.Quaternion q)
        {
            return new QuaternionData(q.x, q.y, q.z, q.w);
        }
    }

    [Serializable]
    public class PlayerStateData
    {
        public int health;
        public int maxHealth;
        public int energy;
        public int maxEnergy;
        public bool isGrounded;
        public bool isDodging;
        public bool isAttacking;
        public bool isUltimateActive;
        public float horizontalInput;
        public float verticalVelocity;
        public int currentScore;
    }

    [Serializable]
    public class SkillSyncData
    {
        public string skillType;
        public Vector3Data position;
        public Vector3Data direction;
        public int damage;
        public string effectId;
    }

    [Serializable]
    public class RoomData
    {
        public string roomId;
        public string roomName;
        public string hostId;
        public int maxPlayers;
        public int currentPlayers;
        public GameMode gameMode;
        public int chapterId;
        public int levelId;
        public List<NetworkPlayer> players;
        public bool isPlaying;
        public bool hasPassword;
        public string password;
    }

    [Serializable]
    public class MatchResult
    {
        public string winnerId;
        public string winnerName;
        public int winnerScore;
        public int loserScore;
        public int kills;
        public int deaths;
        public float matchDuration;
        public List<PlayerMatchStats> playerStats;
    }

    [Serializable]
    public class PlayerMatchStats
    {
        public string playerId;
        public string playerName;
        public int kills;
        public int deaths;
        public int damageDealt;
        public int damageTaken;
        public int score;
    }

    public enum GameMode
    {
        SinglePlayer,
        CoopCampaign,
        PvPDeathmatch,
        PvPCapture,
        PvPArena
    }

    public enum NetworkState
    {
        Disconnected,
        Connecting,
        Connected,
        InLobby,
        InRoom,
        InGame,
        Error
    }
}
