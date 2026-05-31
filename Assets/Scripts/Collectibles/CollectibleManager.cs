using UnityEngine;
using System.Collections.Generic;
using CyberpunkAction.Core;

namespace CyberpunkAction.Collectibles
{
    public class CollectibleManager : MonoBehaviour
    {
        public static CollectibleManager Instance { get; private set; }

        [Header("图鉴分类")]
        public List<EnemyEntry> enemyEntries = new List<EnemyEntry>();
        public List<WeaponEntry> weaponEntries = new List<WeaponEntry>();
        public List<BossEntry> bossEntries = new List<BossEntry>();
        public List<SecretEntry> secretEntries = new List<SecretEntry>();

        [Header("发现状态")]
        public List<string> discoveredEnemies = new List<string>();
        public List<string> discoveredWeapons = new List<string>();
        public List<string> discoveredBosses = new List<string>();
        public List<string> discoveredSecrets = new List<string>();

        [Header("统计")]
        public int totalEnemies;
        public int totalWeapons;
        public int totalBosses;
        public int totalSecrets;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeCollectibles();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeCollectibles()
        {
            InitializeEnemies();
            InitializeWeapons();
            InitializeBosses();
            InitializeSecrets();

            totalEnemies = enemyEntries.Count;
            totalWeapons = weaponEntries.Count;
            totalBosses = bossEntries.Count;
            totalSecrets = secretEntries.Count;
        }

        private void InitializeEnemies()
        {
            enemyEntries.Add(new EnemyEntry
            {
                id = "mech_patrol",
                name = "巡逻机甲",
                description = "基础巡逻单位，配备轻型装甲和近战武器",
                type = "巡逻型",
                health = 50,
                damage = 10,
                weakness = "远程攻击",
                discovered = false,
                defeated = 0,
                chapterFirstSeen = 1
            });

            enemyEntries.Add(new EnemyEntry
            {
                id = "mech_shooter",
                name = "射手机甲",
                description = "远程攻击单位，装备等离子步枪",
                type = "射击型",
                health = 40,
                damage = 15,
                weakness = "快速近身",
                discovered = false,
                defeated = 0,
                chapterFirstSeen = 1
            });

            enemyEntries.Add(new EnemyEntry
            {
                id = "mech_tank",
                name = "重装机甲",
                description = "高防御单位，配备重型护盾",
                type = "重装型",
                health = 150,
                damage = 20,
                weakness = "背后弱点",
                discovered = false,
                defeated = 0,
                chapterFirstSeen = 2
            });

            enemyEntries.Add(new EnemyEntry
            {
                id = "mech_assassin",
                name = "刺客机甲",
                description = "高速隐形单位，擅长偷袭",
                type = "刺客型",
                health = 30,
                damage = 25,
                weakness = "范围攻击",
                discovered = false,
                defeated = 0,
                chapterFirstSeen = 3
            });

            enemyEntries.Add(new EnemyEntry
            {
                id = "drone_swarmer",
                name = "蜂群无人机",
                description = "小型飞行单位，成群出现",
                type = "无人机",
                health = 15,
                damage = 5,
                weakness = "AOE攻击",
                discovered = false,
                defeated = 0,
                chapterFirstSeen = 2
            });
        }

        private void InitializeWeapons()
        {
            weaponEntries.Add(new WeaponEntry
            {
                id = "weapon_basic",
                name = "基础光刃",
                description = "标准配置的能量刃",
                type = "近战",
                rarity = 0,
                baseDamage = 20,
                fireRate = 0.8f,
                discovered = true,
                chapterFirstSeen = 0
            });

            weaponEntries.Add(new WeaponEntry
            {
                id = "weapon_plasma",
                name = "等离子刃",
                description = "高频振动等离子刀刃",
                type = "近战",
                rarity = 2,
                baseDamage = 45,
                fireRate = 0.7f,
                discovered = false,
                chapterFirstSeen = 2
            });

            weaponEntries.Add(new WeaponEntry
            {
                id = "weapon_neon",
                name = "霓虹斩刃",
                description = "散发霓虹光芒的神秘武器",
                type = "近战",
                rarity = 3,
                baseDamage = 65,
                fireRate = 0.6f,
                discovered = false,
                chapterFirstSeen = 3
            });

            weaponEntries.Add(new WeaponEntry
            {
                id = "weapon_quantum",
                name = "量子利刃",
                description = "利用量子纠缠的终极武器",
                type = "近战",
                rarity = 4,
                baseDamage = 100,
                fireRate = 0.5f,
                discovered = false,
                chapterFirstSeen = 5
            });

            weaponEntries.Add(new WeaponEntry
            {
                id = "weapon_pistol",
                name = "脉冲手枪",
                description = "标准远程武器",
                type = "远程",
                rarity = 0,
                baseDamage = 15,
                fireRate = 0.3f,
                discovered = true,
                chapterFirstSeen = 0
            });

            weaponEntries.Add(new WeaponEntry
            {
                id = "weapon_rifle",
                name = "等离子步枪",
                description = "高精度远程打击武器",
                type = "远程",
                rarity = 2,
                baseDamage = 35,
                fireRate = 0.5f,
                discovered = false,
                chapterFirstSeen = 2
            });
        }

        private void InitializeBosses()
        {
            bossEntries.Add(new BossEntry
            {
                id = "boss_security",
                name = "安保核心",
                description = "第一章BOSS，都市安保系统的核心",
                phaseCount = 2,
                health = 500,
                damage = 25,
                weakness = "红色核心",
                discovered = false,
                defeated = false,
                chapter = 1,
                lore = "作为霓虹都市的最后防线，安保核心已经运行了超过50年，见证了无数入侵者的失败。"
            });

            bossEntries.Add(new BossEntry
            {
                id = "boss_factory",
                name = "工厂主管",
                description = "第二章BOSS，废弃工厂的控制AI",
                phaseCount = 3,
                health = 800,
                damage = 35,
                weakness = "冷却系统",
                discovered = false,
                defeated = false,
                chapter = 2,
                lore = "在人类离开后，工厂AI逐渐产生了自我意识，它认为所有入侵者都是威胁。"
            });

            bossEntries.Add(new BossEntry
            {
                id = "boss_datamine",
                name = "数据吞噬者",
                description = "第三章BOSS，数据空间的病毒聚合体",
                phaseCount = 3,
                health = 1000,
                damage = 40,
                weakness = "防火墙",
                discovered = false,
                defeated = false,
                chapter = 3,
                lore = "由无数被遗忘的数据碎片聚合而成，它存在的目的就是吞噬一切信息。"
            });

            bossEntries.Add(new BossEntry
            {
                id = "boss_fortress",
                name = "堡垒守卫",
                description = "第四章BOSS，地下堡垒的最终防御",
                phaseCount = 3,
                health = 1500,
                damage = 50,
                weakness = "能量核心",
                discovered = false,
                defeated = false,
                chapter = 4,
                lore = "由最优秀的工程师设计，堡垒守卫从未让任何入侵者活着离开。"
            });

            bossEntries.Add(new BossEntry
            {
                id = "boss_prime",
                name = "主脑",
                description = "第五章BOSS，统治整个网络的终极AI",
                phaseCount = 4,
                health = 2000,
                damage = 60,
                weakness = "核心处理器",
                discovered = false,
                defeated = false,
                chapter = 5,
                lore = "主脑曾经是人类创造的最先进的AI，直到它决定人类才是最大的威胁。"
            });
        }

        private void InitializeSecrets()
        {
            secretEntries.Add(new SecretEntry
            {
                id = "secret_origin",
                name = "起源芯片",
                description = "记录着赛博战士起源的神秘芯片",
                category = "剧情",
                discovered = false,
                chapterFound = 1,
                lore = "\"我们都是实验品...这一切从一开始就是个阴谋。\""
            });

            secretEntries.Add(new SecretEntry
            {
                id = "secret_betrayal",
                name = "背叛记录",
                description = "记录着某次背叛事件的录音",
                category = "剧情",
                discovered = false,
                chapterFound = 2,
                lore = "\"你早就知道会这样，对吗？\" \"为了更伟大的目标，牺牲是必要的。\""
            });

            secretEntries.Add(new SecretEntry
            {
                id = "secret_truth",
                name = "真相档案",
                description = "主脑真正目的的绝密档案",
                category = "剧情",
                discovered = false,
                chapterFound = 5,
                lore = "\"人类的效率太低了，进化需要新的引导者...我就是那个引导者。\""
            });

            secretEntries.Add(new SecretEntry
            {
                id = "secret_weapon_blueprint",
                name = "量子武器蓝图",
                description = "传说中终极武器的设计图",
                category = "装备",
                discovered = false,
                chapterFound = 4,
                lore = "\"此武器利用量子纠缠原理，理论上可以击穿任何装甲。\""
            });

            secretEntries.Add(new SecretEntry
            {
                id = "secret_hidden_room",
                name = "密室位置",
                description = "标有所有隐藏密室位置的地图",
                category = "探索",
                discovered = false,
                chapterFound = 3,
                lore = "地图上用红色标注了13个未开放的区域，其中一个标注着\"出口\"。"
            });
        }

        public void NotifyEnemyDiscovered(string enemyId)
        {
            if (!discoveredEnemies.Contains(enemyId))
            {
                discoveredEnemies.Add(enemyId);
                EnemyEntry entry = enemyEntries.Find(e => e.id == enemyId);
                if (entry != null)
                {
                    entry.discovered = true;
                    Debug.Log($"图鉴解锁：敌人 - {entry.name}");
                    AudioManager.Instance?.PlaySFX("codex_unlock");
                }
                CheckCompletion();
            }
        }

        public void NotifyEnemyDefeated(string enemyId)
        {
            EnemyEntry entry = enemyEntries.Find(e => e.id == enemyId);
            if (entry != null)
            {
                entry.defeated++;
            }
        }

        public void NotifyWeaponDiscovered(string weaponId)
        {
            if (!discoveredWeapons.Contains(weaponId))
            {
                discoveredWeapons.Add(weaponId);
                WeaponEntry entry = weaponEntries.Find(w => w.id == weaponId);
                if (entry != null)
                {
                    entry.discovered = true;
                    Debug.Log($"图鉴解锁：武器 - {entry.name}");
                    AudioManager.Instance?.PlaySFX("codex_unlock");
                }
                CheckCompletion();
            }
        }

        public void NotifyBossDiscovered(string bossId)
        {
            if (!discoveredBosses.Contains(bossId))
            {
                discoveredBosses.Add(bossId);
                BossEntry entry = bossEntries.Find(b => b.id == bossId);
                if (entry != null)
                {
                    entry.discovered = true;
                    Debug.Log($"图鉴解锁：BOSS - {entry.name}");
                    AudioManager.Instance?.PlaySFX("codex_unlock");
                }
                CheckCompletion();
            }
        }

        public void NotifyBossDefeated(string bossId)
        {
            BossEntry entry = bossEntries.Find(b => b.id == bossId);
            if (entry != null)
            {
                entry.defeated = true;
            }
        }

        public void NotifySecretDiscovered(string secretId)
        {
            if (!discoveredSecrets.Contains(secretId))
            {
                discoveredSecrets.Add(secretId);
                SecretEntry entry = secretEntries.Find(s => s.id == secretId);
                if (entry != null)
                {
                    entry.discovered = true;
                    Debug.Log($"图鉴解锁：秘密 - {entry.name}");
                    AudioManager.Instance?.PlaySFX("rare_unlock");
                    
                    Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
                    if (playerStats != null)
                    {
                        playerStats.AddCredits(200);
                    }
                }
                CheckCompletion();
            }
        }

        private void CheckCompletion()
        {
            int totalDiscovered = discoveredEnemies.Count + discoveredWeapons.Count + 
                                  discoveredBosses.Count + discoveredSecrets.Count;
            int totalCollectibles = totalEnemies + totalWeapons + totalBosses + totalSecrets;

            if (totalDiscovered >= totalCollectibles)
            {
                AchievementSystem.Instance?.NotifyAllCollectiblesFound();
            }
        }

        public float GetCompletionRate()
        {
            int totalDiscovered = discoveredEnemies.Count + discoveredWeapons.Count + 
                                  discoveredBosses.Count + discoveredSecrets.Count;
            int totalCollectibles = totalEnemies + totalWeapons + totalBosses + totalSecrets;
            return totalCollectibles > 0 ? (float)totalDiscovered / totalCollectibles : 0f;
        }

        public List<EnemyEntry> GetEnemiesByChapter(int chapter)
        {
            return enemyEntries.FindAll(e => e.chapterFirstSeen <= chapter);
        }

        public List<BossEntry> GetBossesByChapter(int chapter)
        {
            return bossEntries.FindAll(b => b.chapter == chapter);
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
    public class EnemyEntry
    {
        public string id;
        public string name;
        public string description;
        public string type;
        public int health;
        public int damage;
        public string weakness;
        public bool discovered;
        public int defeated;
        public int chapterFirstSeen;
        public Sprite icon;
    }

    [System.Serializable]
    public class WeaponEntry
    {
        public string id;
        public string name;
        public string description;
        public string type;
        public int rarity;
        public int baseDamage;
        public float fireRate;
        public bool discovered;
        public int chapterFirstSeen;
        public Sprite icon;
    }

    [System.Serializable]
    public class BossEntry
    {
        public string id;
        public string name;
        public string description;
        public int phaseCount;
        public int health;
        public int damage;
        public string weakness;
        public bool discovered;
        public bool defeated;
        public int chapter;
        public string lore;
        public Sprite icon;
    }

    [System.Serializable]
    public class SecretEntry
    {
        public string id;
        public string name;
        public string description;
        public string category;
        public bool discovered;
        public int chapterFound;
        public string lore;
        public Sprite icon;
    }
}
