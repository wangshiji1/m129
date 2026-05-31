using UnityEngine;
using System.Collections.Generic;

namespace CyberpunkAction.Systems
{
    public class WeaponSkinSystem : MonoBehaviour
    {
        public static WeaponSkinSystem Instance { get; private set; }

        [Header("武器皮肤数据")]
        public List<WeaponSkin> weaponSkins = new List<WeaponSkin>();
        public List<string> unlockedSkinIds = new List<string>();
        public string currentMeleeSkinId = "default";
        public string currentRangedSkinId = "default";

        [Header("武器渲染器引用")]
        public SpriteRenderer meleeWeaponRenderer;
        public SpriteRenderer rangedWeaponRenderer;
        public ParticleSystem meleeTrailEffect;
        public ParticleSystem rangedMuzzleEffect;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeWeaponSkins();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeWeaponSkins()
        {
            weaponSkins.Add(new WeaponSkin
            {
                id = "default",
                name = "标准配置",
                description = "标准装备，无特殊效果",
                weaponType = WeaponType.Melee,
                rarity = 0,
                unlocked = true,
                unlockCondition = "默认",
                price = 0
            });

            weaponSkins.Add(new WeaponSkin
            {
                id = "melee_ice",
                name = "冰霜之刃",
                description = "散发寒气的能量刃，攻击带有冰蓝色拖尾",
                weaponType = WeaponType.Melee,
                rarity = 2,
                unlocked = false,
                unlockCondition = "击败第2章BOSS 10次",
                price = 5000,
                colorTint = new Color(0.5f, 0.8f, 1f),
                trailColor = new Color(0.3f, 0.6f, 1f, 0.8f)
            });

            weaponSkins.Add(new WeaponSkin
            {
                id = "melee_fire",
                name = "烈焰之刃",
                description = "燃烧着火焰的能量刃，攻击带有橙红色拖尾",
                weaponType = WeaponType.Melee,
                rarity = 2,
                unlocked = false,
                unlockCondition = "累计击杀500个敌人",
                price = 5000,
                colorTint = new Color(1f, 0.5f, 0.3f),
                trailColor = new Color(1f, 0.4f, 0.2f, 0.8f)
            });

            weaponSkins.Add(new WeaponSkin
            {
                id = "melee_rainbow",
                name = "霓虹之刃",
                description = "闪烁着七彩光芒的传说武器",
                weaponType = WeaponType.Melee,
                rarity = 4,
                unlocked = false,
                unlockCondition = "收集所有图鉴",
                price = 20000,
                colorTint = new Color(1f, 1f, 1f),
                trailColor = new Color(1f, 1f, 1f, 0.9f),
                rainbowEffect = true
            });

            weaponSkins.Add(new WeaponSkin
            {
                id = "melee_shadow",
                name = "暗影之刃",
                description = "隐匿于黑暗的致命武器",
                weaponType = WeaponType.Melee,
                rarity = 3,
                unlocked = false,
                unlockCondition = "无伤通关第3章",
                price = 10000,
                colorTint = new Color(0.3f, 0.3f, 0.5f),
                trailColor = new Color(0.5f, 0.2f, 0.8f, 0.7f)
            });

            weaponSkins.Add(new WeaponSkin
            {
                id = "ranged_default",
                name = "标准枪口",
                description = "标准装备，无特殊效果",
                weaponType = WeaponType.Ranged,
                rarity = 0,
                unlocked = true,
                unlockCondition = "默认",
                price = 0
            });

            weaponSkins.Add(new WeaponSkin
            {
                id = "ranged_plasma",
                name = "等离子炮",
                description = "发射紫色等离子能量",
                weaponType = WeaponType.Ranged,
                rarity = 2,
                unlocked = false,
                unlockCondition = "通关第2章",
                price = 3000,
                colorTint = new Color(0.8f, 0.3f, 1f),
                projectileColor = new Color(0.9f, 0.4f, 1f)
            });

            weaponSkins.Add(new WeaponSkin
            {
                id = "ranged_electric",
                name = "电磁炮",
                description = "发射蓝色电弧",
                weaponType = WeaponType.Ranged,
                rarity = 3,
                unlocked = false,
                unlockCondition = "累计使用远程技能200次",
                price = 8000,
                colorTint = new Color(0.3f, 0.9f, 1f),
                projectileColor = new Color(0.4f, 0.8f, 1f),
                electricEffect = true
            });

            weaponSkins.Add(new WeaponSkin
            {
                id = "ranged_rainbow",
                name = "彩虹炮",
                description = "发射彩虹色能量弹",
                weaponType = WeaponType.Ranged,
                rarity = 4,
                unlocked = false,
                unlockCondition = "PvP累计50胜",
                price = 20000,
                colorTint = new Color(1f, 1f, 1f),
                projectileColor = new Color(1f, 1f, 1f),
                rainbowEffect = true
            });

            unlockedSkinIds.Add("default");
            unlockedSkinIds.Add("ranged_default");
        }

        public void UnlockSkin(string skinId)
        {
            if (!unlockedSkinIds.Contains(skinId))
            {
                unlockedSkinIds.Add(skinId);
                WeaponSkin skin = weaponSkins.Find(s => s.id == skinId);
                if (skin != null)
                {
                    skin.unlocked = true;
                }
            }
        }

        public bool PurchaseSkin(string skinId)
        {
            WeaponSkin skin = weaponSkins.Find(s => s.id == skinId);
            if (skin == null || skin.unlocked) return false;

            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats == null || playerStats.credits < skin.price) return false;

            playerStats.AddCredits(-skin.price);
            UnlockSkin(skinId);
            return true;
        }

        public void EquipMeleeSkin(string skinId)
        {
            if (unlockedSkinIds.Contains(skinId))
            {
                currentMeleeSkinId = skinId;
                ApplyMeleeSkin();
            }
        }

        public void EquipRangedSkin(string skinId)
        {
            if (unlockedSkinIds.Contains(skinId))
            {
                currentRangedSkinId = skinId;
                ApplyRangedSkin();
            }
        }

        public void ApplyMeleeSkin()
        {
            WeaponSkin skin = GetCurrentMeleeSkin();
            if (skin == null) return;

            if (meleeWeaponRenderer != null)
            {
                meleeWeaponRenderer.color = skin.colorTint;
            }

            if (meleeTrailEffect != null)
            {
                var main = meleeTrailEffect.main;
                main.startColor = skin.trailColor;
                
                if (skin.rainbowEffect)
                {
                    RainbowTrailEffect rainbow = meleeTrailEffect.GetComponent<RainbowTrailEffect>();
                    if (rainbow == null)
                    {
                        rainbow = meleeTrailEffect.gameObject.AddComponent<RainbowTrailEffect>();
                    }
                    rainbow.enabled = true;
                }
                else
                {
                    RainbowTrailEffect rainbow = meleeTrailEffect.GetComponent<RainbowTrailEffect>();
                    if (rainbow != null)
                    {
                        rainbow.enabled = false;
                    }
                }
            }

            if (Networking.NetworkManager.Instance != null)
            {
                Networking.NetworkManager.Instance.BroadcastMessage(
                    Networking.MessageType.SkinSync,
                    JsonUtility.ToJson(new SkinSyncData
                    {
                        playerId = Networking.NetworkManager.Instance.localPlayerId,
                        skinType = "melee",
                        skinId = currentMeleeSkinId
                    })
                );
            }
        }

        public void ApplyRangedSkin()
        {
            WeaponSkin skin = GetCurrentRangedSkin();
            if (skin == null) return;

            if (rangedWeaponRenderer != null)
            {
                rangedWeaponRenderer.color = skin.colorTint;
            }

            if (rangedMuzzleEffect != null)
            {
                var main = rangedMuzzleEffect.main;
                main.startColor = skin.projectileColor;

                ElectricEffect electric = rangedMuzzleEffect.GetComponent<ElectricEffect>();
                if (skin.electricEffect)
                {
                    if (electric == null)
                    {
                        electric = rangedMuzzleEffect.gameObject.AddComponent<ElectricEffect>();
                    }
                    electric.enabled = true;
                }
                else if (electric != null)
                {
                    electric.enabled = false;
                }
            }

            if (Networking.NetworkManager.Instance != null)
            {
                Networking.NetworkManager.Instance.BroadcastMessage(
                    Networking.MessageType.SkinSync,
                    JsonUtility.ToJson(new SkinSyncData
                    {
                        playerId = Networking.NetworkManager.Instance.localPlayerId,
                        skinType = "ranged",
                        skinId = currentRangedSkinId
                    })
                );
            }
        }

        public WeaponSkin GetCurrentMeleeSkin()
        {
            return weaponSkins.Find(s => s.id == currentMeleeSkinId);
        }

        public WeaponSkin GetCurrentRangedSkin()
        {
            return weaponSkins.Find(s => s.id == currentRangedSkinId);
        }

        public WeaponSkin GetSkin(string skinId)
        {
            return weaponSkins.Find(s => s.id == skinId);
        }

        public List<WeaponSkin> GetMeleeSkins()
        {
            return weaponSkins.FindAll(s => s.weaponType == WeaponType.Melee);
        }

        public List<WeaponSkin> GetRangedSkins()
        {
            return weaponSkins.FindAll(s => s.weaponType == WeaponType.Ranged);
        }

        public Color GetProjectileColor()
        {
            WeaponSkin skin = GetCurrentRangedSkin();
            return skin != null ? skin.projectileColor : Color.yellow;
        }

        public Color GetMeleeTrailColor()
        {
            WeaponSkin skin = GetCurrentMeleeSkin();
            return skin != null ? skin.trailColor : Color.cyan;
        }

        public bool IsSkinUnlocked(string skinId)
        {
            return unlockedSkinIds.Contains(skinId);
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
    public class WeaponSkin
    {
        public string id;
        public string name;
        public string description;
        public WeaponType weaponType;
        public int rarity;
        public bool unlocked;
        public string unlockCondition;
        public int price;
        public Color colorTint = Color.white;
        public Color trailColor = Color.cyan;
        public Color projectileColor = Color.yellow;
        public bool rainbowEffect = false;
        public bool electricEffect = false;
        public Sprite previewSprite;
    }

    public enum WeaponType
    {
        Melee,
        Ranged
    }

    [System.Serializable]
    public class SkinSyncData
    {
        public string playerId;
        public string skinType;
        public string skinId;
    }
}
