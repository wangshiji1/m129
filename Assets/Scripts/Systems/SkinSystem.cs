using UnityEngine;
using System.Collections.Generic;
using CyberpunkAction.Core;

namespace CyberpunkAction.Systems
{
    public class SkinSystem : MonoBehaviour
    {
        public static SkinSystem Instance { get; private set; }

        [Header("皮肤数据")]
        public List<SkinData> allSkins = new List<SkinData>();
        public List<string> unlockedSkinIds = new List<string>();
        public string currentSkinId = "default";

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeSkins();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeSkins()
        {
            allSkins.Add(new SkinData
            {
                id = "default",
                name = "赛博战士",
                description = "标准配置的战斗服",
                rarity = 0,
                unlocked = true,
                unlockCondition = "默认"
            });

            allSkins.Add(new SkinData
            {
                id = "neon_blue",
                name = "霓虹蓝",
                description = "发出幽蓝光芒的强化装甲",
                rarity = 1,
                unlocked = false,
                unlockCondition = "完成第一章"
            });

            allSkins.Add(new SkinData
            {
                id = "phoenix_red",
                name = "凤凰红",
                description = "传说中的火焰配色",
                rarity = 2,
                unlocked = false,
                unlockCondition = "击败第2章BOSS"
            });

            allSkins.Add(new SkinData
            {
                id = "shadow_black",
                name = "暗影黑",
                description = "隐匿于黑暗中的刺客装束",
                rarity = 3,
                unlocked = false,
                unlockCondition = "收集10个隐藏宝箱"
            });

            allSkins.Add(new SkinData
            {
                id = "legendary_gold",
                name = "传奇金",
                description = "只有真正的强者才能驾驭",
                rarity = 4,
                unlocked = false,
                unlockCondition = "通关全部章节"
            });

            unlockedSkinIds.Add("default");
        }

        public void UnlockSkin(string skinId)
        {
            if (!unlockedSkinIds.Contains(skinId))
            {
                unlockedSkinIds.Add(skinId);
                
                SkinData skin = allSkins.Find(s => s.id == skinId);
                if (skin != null)
                {
                    skin.unlocked = true;
                }
            }
        }

        public void EquipSkin(string skinId)
        {
            if (unlockedSkinIds.Contains(skinId))
            {
                currentSkinId = skinId;
                ApplySkinToPlayer();
            }
        }

        private void ApplySkinToPlayer()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                SpriteRenderer spriteRenderer = player.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    SkinData currentSkin = allSkins.Find(s => s.id == currentSkinId);
                    if (currentSkin != null)
                    {
                        switch (currentSkinId)
                        {
                            case "neon_blue":
                                spriteRenderer.color = Color.cyan;
                                break;
                            case "phoenix_red":
                                spriteRenderer.color = new Color(1f, 0.3f, 0.3f);
                                break;
                            case "shadow_black":
                                spriteRenderer.color = new Color(0.2f, 0.2f, 0.3f);
                                break;
                            case "legendary_gold":
                                spriteRenderer.color = Color.yellow;
                                break;
                            default:
                                spriteRenderer.color = Color.white;
                                break;
                        }
                    }
                }
            }
        }

        public bool IsSkinUnlocked(string skinId)
        {
            return unlockedSkinIds.Contains(skinId);
        }

        public SkinData GetCurrentSkin()
        {
            return allSkins.Find(s => s.id == currentSkinId);
        }

        public List<SkinData> GetAllSkins()
        {
            return allSkins;
        }
    }

    [System.Serializable]
    public class SkinData
    {
        public string id;
        public string name;
        public string description;
        public int rarity;
        public bool unlocked;
        public string unlockCondition;
        public Sprite previewSprite;
    }
}
