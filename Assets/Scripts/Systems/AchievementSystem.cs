using UnityEngine;
using System.Collections.Generic;
using CyberpunkAction.Core;
using CyberpunkAction.Level;

namespace CyberpunkAction.Systems
{
    public class AchievementSystem : MonoBehaviour
    {
        public static AchievementSystem Instance { get; private set; }

        [Header("成就数据")]
        public List<Achievement> achievements = new List<Achievement>();

        [Header("统计数据")]
        public int totalEnemiesKilled;
        public int totalChestsOpened;
        public int chaptersCompleted;
        public int bossesDefeated;
        public int perfectLevels;
        public int totalDeaths;
        public int totalSkillsUsed;
        public float totalPlayTime;
        public float levelStartTime;
        public int currentLevelDamageTaken;

        [Header("关卡成就追踪")]
        public Dictionary<string, LevelAchievementData> levelAchievements = new Dictionary<string, LevelAchievementData>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeAchievements();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            EventManager.Subscribe<Enemy.EnemyBase>(EventNames.EnemyDied, OnEnemyKilled);
            EventManager.Subscribe<string>(EventNames.ChestOpened, OnChestOpened);
            EventManager.Subscribe(EventNames.LevelCompleted, OnLevelCompleted);
            EventManager.Subscribe<int>(EventNames.PlayerDamaged, OnPlayerDamaged);
            EventManager.Subscribe(EventNames.PlayerDied, OnPlayerDied);
            EventManager.Subscribe<string>(EventNames.SkillUsed, OnSkillUsed);
            EventManager.Subscribe(EventNames.LevelStarted, OnLevelStarted);
        }

        private void InitializeAchievements()
        {
            achievements.Add(new Achievement
            {
                id = "first_kill",
                name = "初战告捷",
                description = "击杀第一个敌人",
                unlocked = false,
                reward = 100,
                category = AchievementCategory.Combat
            });

            achievements.Add(new Achievement
            {
                id = "killer_100",
                name = "百人斩",
                description = "累计击杀100个敌人",
                unlocked = false,
                reward = 500,
                category = AchievementCategory.Combat
            });

            achievements.Add(new Achievement
            {
                id = "killer_1000",
                name = "千人斩",
                description = "累计击杀1000个敌人",
                unlocked = false,
                reward = 2000,
                category = AchievementCategory.Combat
            });

            achievements.Add(new Achievement
            {
                id = "treasure_hunter",
                name = "寻宝猎人",
                description = "开启10个宝箱",
                unlocked = false,
                reward = 300,
                category = AchievementCategory.Exploration
            });

            achievements.Add(new Achievement
            {
                id = "treasure_master",
                name = "寻宝大师",
                description = "开启50个宝箱",
                unlocked = false,
                reward = 1000,
                category = AchievementCategory.Exploration
            });

            achievements.Add(new Achievement
            {
                id = "chapter_1_complete",
                name = "霓虹都市",
                description = "完成第一章：霓虹都市",
                unlocked = false,
                reward = 200,
                category = AchievementCategory.Level,
                chapter = 1
            });

            achievements.Add(new Achievement
            {
                id = "chapter_2_complete",
                name = "废弃工厂",
                description = "完成第二章：废弃工厂",
                unlocked = false,
                reward = 300,
                category = AchievementCategory.Level,
                chapter = 2
            });

            achievements.Add(new Achievement
            {
                id = "chapter_3_complete",
                name = "数据空间",
                description = "完成第三章：数据空间",
                unlocked = false,
                reward = 400,
                category = AchievementCategory.Level,
                chapter = 3
            });

            achievements.Add(new Achievement
            {
                id = "chapter_4_complete",
                name = "地下堡垒",
                description = "完成第四章：地下堡垒",
                unlocked = false,
                reward = 500,
                category = AchievementCategory.Level,
                chapter = 4
            });

            achievements.Add(new Achievement
            {
                id = "chapter_5_complete",
                name = "核心区域",
                description = "完成第五章：核心区域",
                unlocked = false,
                reward = 1000,
                category = AchievementCategory.Level,
                chapter = 5
            });

            achievements.Add(new Achievement
            {
                id = "boss_slayer",
                name = "BOSS杀手",
                description = "击败第一个BOSS",
                unlocked = false,
                reward = 1000,
                category = AchievementCategory.Boss
            });

            achievements.Add(new Achievement
            {
                id = "boss_master",
                name = "BOSS克星",
                description = "击败所有BOSS",
                unlocked = false,
                reward = 5000,
                category = AchievementCategory.Boss
            });

            achievements.Add(new Achievement
            {
                id = "ultimate_master",
                name = "奥义大师",
                description = "使用奥义技能50次",
                unlocked = false,
                reward = 800,
                category = AchievementCategory.Skill
            });

            achievements.Add(new Achievement
            {
                id = "skill_master",
                name = "技能大师",
                description = "使用所有类型技能各100次",
                unlocked = false,
                reward = 1500,
                category = AchievementCategory.Skill
            });

            achievements.Add(new Achievement
            {
                id = "level_1_perfect",
                name = "完美闪避",
                description = "无伤通关1-1",
                unlocked = false,
                reward = 500,
                category = AchievementCategory.Speedrun,
                chapter = 1,
                level = 1
            });

            achievements.Add(new Achievement
            {
                id = "speed_runner",
                name = "极速通关",
                description = "在60秒内通关任意关卡",
                unlocked = false,
                reward = 1000,
                category = AchievementCategory.Speedrun
            });

            achievements.Add(new Achievement
            {
                id = "no_death_run",
                name = "不死传说",
                description = "连续通关3个关卡不死亡",
                unlocked = false,
                reward = 2000,
                category = AchievementCategory.Speedrun
            });

            achievements.Add(new Achievement
            {
                id = "collector_all",
                name = "全收集",
                description = "收集所有隐藏图鉴",
                unlocked = false,
                reward = 3000,
                category = AchievementCategory.Exploration
            });

            achievements.Add(new Achievement
            {
                id = "coop_partner",
                name = "联机伙伴",
                description = "完成一次合作模式",
                unlocked = false,
                reward = 500,
                category = AchievementCategory.Multiplayer
            });

            achievements.Add(new Achievement
            {
                id = "pvp_victor",
                name = "PvP胜利者",
                description = "赢下一场PvP对战",
                unlocked = false,
                reward = 500,
                category = AchievementCategory.Multiplayer
            });
        }

        private void OnLevelStarted()
        {
            levelStartTime = Time.time;
            currentLevelDamageTaken = 0;

            if (LevelManager.Instance != null)
            {
                string key = $"{LevelManager.Instance.chapterNumber}_{LevelManager.Instance.levelNumber}";
                if (!levelAchievements.ContainsKey(key))
                {
                    levelAchievements[key] = new LevelAchievementData
                    {
                        chapter = LevelManager.Instance.chapterNumber,
                        level = LevelManager.Instance.levelNumber,
                        completed = false,
                        bestTime = float.MaxValue,
                        minDamageTaken = int.MaxValue,
                        enemiesKilled = 0,
                        chestsOpened = 0
                    };
                }
            }
        }

        private void OnEnemyKilled(Enemy.EnemyBase enemy)
        {
            totalEnemiesKilled++;
            
            CheckAchievement("first_kill", totalEnemiesKilled >= 1);
            CheckAchievement("killer_100", totalEnemiesKilled >= 100);
            CheckAchievement("killer_1000", totalEnemiesKilled >= 1000);

            if (LevelManager.Instance != null)
            {
                string key = $"{LevelManager.Instance.chapterNumber}_{LevelManager.Instance.levelNumber}";
                if (levelAchievements.TryGetValue(key, out LevelAchievementData data))
                {
                    data.enemiesKilled++;
                }
            }
        }

        private void OnChestOpened(string chestType)
        {
            totalChestsOpened++;
            CheckAchievement("treasure_hunter", totalChestsOpened >= 10);
            CheckAchievement("treasure_master", totalChestsOpened >= 50);

            if (LevelManager.Instance != null)
            {
                string key = $"{LevelManager.Instance.chapterNumber}_{LevelManager.Instance.levelNumber}";
                if (levelAchievements.TryGetValue(key, out LevelAchievementData data))
                {
                    data.chestsOpened++;
                }
            }
        }

        private void OnPlayerDamaged(int damage)
        {
            currentLevelDamageTaken += damage;
        }

        private void OnPlayerDied()
        {
            totalDeaths++;
            currentLevelDamageTaken = 9999;
        }

        private void OnSkillUsed(string skillType)
        {
            totalSkillsUsed++;

            if (skillType == "ultimate")
            {
                CheckAchievement("ultimate_master", CountSkillUsage("ultimate") >= 50);
            }

            int meleeCount = CountSkillUsage("melee");
            int rangedCount = CountSkillUsage("ranged");
            int dodgeCount = CountSkillUsage("dodge");
            int ultimateCount = CountSkillUsage("ultimate");
            
            if (meleeCount >= 100 && rangedCount >= 100 && dodgeCount >= 100 && ultimateCount >= 100)
            {
                CheckAchievement("skill_master", true);
            }
        }

        private int CountSkillUsage(string skillType)
        {
            if (PlayerPrefs.HasKey($"skill_usage_{skillType}"))
            {
                return PlayerPrefs.GetInt($"skill_usage_{skillType}") + 1;
            }
            return 0;
        }

        private void OnLevelCompleted()
        {
            if (LevelManager.Instance == null) return;

            float levelTime = Time.time - levelStartTime;
            string key = $"{LevelManager.Instance.chapterNumber}_{LevelManager.Instance.levelNumber}";
            
            if (levelAchievements.TryGetValue(key, out LevelAchievementData data))
            {
                data.completed = true;
                if (levelTime < data.bestTime) data.bestTime = levelTime;
                if (currentLevelDamageTaken < data.minDamageTaken) data.minDamageTaken = currentLevelDamageTaken;
            }

            if (LevelManager.Instance.isBossLevel)
            {
                bossesDefeated++;
                CheckAchievement("boss_slayer", bossesDefeated >= 1);
                CheckAchievement("boss_master", bossesDefeated >= 5);

                if (LevelManager.Instance.levelNumber == 3)
                {
                    chaptersCompleted++;
                    CheckAchievement($"chapter_{LevelManager.Instance.chapterNumber}_complete", true);
                }
            }

            if (currentLevelDamageTaken == 0 && LevelManager.Instance.chapterNumber == 1 && LevelManager.Instance.levelNumber == 1)
            {
                CheckAchievement("level_1_perfect", true);
            }

            if (levelTime <= 60f)
            {
                CheckAchievement("speed_runner", true);
            }

            if (LevelManager.Instance.isBossLevel)
            {
                if (NetworkManager.Instance != null && NetworkManager.Instance.currentGameMode == Networking.GameMode.CoopCampaign)
                {
                    CheckAchievement("coop_partner", true);
                }
            }

            if (totalDeaths == 0 && chaptersCompleted >= 3)
            {
                CheckAchievement("no_death_run", true);
            }
        }

        public void NotifyEnemyKilled(string enemyType)
        {
            CollectibleManager.Instance?.NotifyEnemyDiscovered(enemyType);
        }

        public void NotifyPvPWin()
        {
            CheckAchievement("pvp_victor", true);
        }

        public void NotifyAllCollectiblesFound()
        {
            CheckAchievement("collector_all", true);
        }

        private void CheckAchievement(string achievementId, bool condition)
        {
            Achievement achievement = achievements.Find(a => a.id == achievementId);
            
            if (achievement != null && !achievement.unlocked && condition)
            {
                UnlockAchievement(achievement);
            }
        }

        private void UnlockAchievement(Achievement achievement)
        {
            achievement.unlocked = true;

            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats != null)
            {
                playerStats.AddCredits(achievement.reward);
            }

            Debug.Log($"成就解锁: {achievement.name} - 奖励: ${achievement.reward}");
            
            AudioManager.Instance?.PlaySFX("achievement_unlock");
        }

        public List<Achievement> GetAchievementsByCategory(AchievementCategory category)
        {
            return achievements.FindAll(a => a.category == category);
        }

        public List<Achievement> GetAllAchievements()
        {
            return achievements;
        }

        public float GetAchievementProgress()
        {
            int unlocked = 0;
            foreach (var a in achievements)
            {
                if (a.unlocked) unlocked++;
            }
            return (float)unlocked / achievements.Count;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                EventManager.Unsubscribe<Enemy.EnemyBase>(EventNames.EnemyDied, OnEnemyKilled);
                EventManager.Unsubscribe<string>(EventNames.ChestOpened, OnChestOpened);
                EventManager.Unsubscribe(EventNames.LevelCompleted, OnLevelCompleted);
                EventManager.Unsubscribe<int>(EventNames.PlayerDamaged, OnPlayerDamaged);
                EventManager.Unsubscribe(EventNames.PlayerDied, OnPlayerDied);
                EventManager.Unsubscribe<string>(EventNames.SkillUsed, OnSkillUsed);
                EventManager.Unsubscribe(EventNames.LevelStarted, OnLevelStarted);
            }
        }
    }

    [System.Serializable]
    public class Achievement
    {
        public string id;
        public string name;
        public string description;
        public bool unlocked;
        public int reward;
        public AchievementCategory category;
        public int chapter;
        public int level;
        public Sprite icon;
    }

    [System.Serializable]
    public class LevelAchievementData
    {
        public int chapter;
        public int level;
        public bool completed;
        public float bestTime;
        public int minDamageTaken;
        public int enemiesKilled;
        public int chestsOpened;
    }

    public enum AchievementCategory
    {
        Combat,
        Exploration,
        Level,
        Boss,
        Skill,
        Speedrun,
        Multiplayer,
        Collection
    }
}
