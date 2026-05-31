using UnityEngine;
using System.Collections.Generic;
using CyberpunkAction.Core;
using CyberpunkAction.Networking;

namespace CyberpunkAction.Effects
{
    public class EffectManager : MonoBehaviour
    {
        public static EffectManager Instance { get; private set; }

        [Header("特效配置")]
        public List<EffectPreset> effectPresets = new List<EffectPreset>();
        public List<string> unlockedEffectIds = new List<string>();
        public string currentEffectId = "default";

        [Header("当前特效")]
        public GameObject meleeHitEffect;
        public GameObject rangedHitEffect;
        public GameObject ultimateEffect;
        public GameObject dodgeEffect;
        public GameObject healEffect;

        [Header("全局特效设置")]
        public float effectIntensity = 1f;
        public bool screenShakeEnabled = true;
        public bool slowMotionEnabled = true;
        public float slowMotionDuration = 0.1f;
        public float slowMotionTimeScale = 0.5f;

        public string currentEffectId1 = "default";

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeEffects();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeEffects()
        {
            effectPresets.Add(new EffectPreset
            {
                id = "default",
                name = "标准特效",
                description = "标准配置的能量特效",
                rarity = 0,
                unlocked = true,
                unlockCondition = "默认",
                price = 0,
                primaryColor = Color.cyan,
                secondaryColor = Color.yellow,
                particleCount = 50,
                effectSize = 1f
            });

            effectPresets.Add(new EffectPreset
            {
                id = "neon_pink",
                name = "霓虹粉",
                description = "少女心爆棚的粉色特效",
                rarity = 1,
                unlocked = false,
                unlockCondition = "累计获得10000金币",
                price = 3000,
                primaryColor = new Color(1f, 0.3f, 0.8f),
                secondaryColor = new Color(1f, 0.6f, 0.9f),
                particleCount = 60,
                effectSize = 1.1f
            });

            effectPresets.Add(new EffectPreset
            {
                id = "plasma_green",
                name = "等离子绿",
                description = "毒液化的绿色等离子",
                rarity = 2,
                unlocked = false,
                unlockCondition = "完成第2章",
                price = 5000,
                primaryColor = new Color(0.3f, 1f, 0.4f),
                secondaryColor = new Color(0.6f, 1f, 0.5f),
                particleCount = 70,
                effectSize = 1.2f
            });

            effectPresets.Add(new EffectPreset
            {
                id = "electric_blue",
                name = "雷电蓝",
                description = "爆裂的雷光电光",
                rarity = 3,
                unlocked = false,
                unlockCondition = "PvP 10连胜",
                price = 10000,
                primaryColor = new Color(0.3f, 0.6f, 1f),
                secondaryColor = new Color(0.7f, 0.9f, 1f),
                particleCount = 80,
                effectSize = 1.3f,
                hasElectricArc = true
            });

            effectPresets.Add(new EffectPreset
            {
                id = "rainbow_unicorn",
                name = "彩虹独角兽",
                description = "传说中的终极特效",
                rarity = 4,
                unlocked = false,
                unlockCondition = "完成全部成就",
                price = 30000,
                primaryColor = Color.white,
                secondaryColor = Color.white,
                particleCount = 100,
                effectSize = 1.5f,
                hasRainbow = true
            });

            unlockedEffectIds.Add("default");
        }

        public void UnlockEffect(string effectId)
        {
            if (!unlockedEffectIds.Contains(effectId))
            {
                unlockedEffectIds.Add(effectId);
                EffectPreset preset = effectPresets.Find(e => e.id == effectId);
                if (preset != null)
                {
                    preset.unlocked = true;
                }
            }
        }

        public bool PurchaseEffect(string effectId)
        {
            EffectPreset preset = effectPresets.Find(e => e.id == effectId);
            if (preset == null || preset.unlocked) return false;

            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats == null || playerStats.credits < preset.price) return false;

            playerStats.AddCredits(-preset.price);
            UnlockEffect(effectId);
            return true;
        }

        public void EquipEffect(string effectId)
        {
            if (unlockedEffectIds.Contains(effectId))
            {
                currentEffectId = effectId;
                currentEffectId1 = effectId;
                ApplyEffectSettings();
            }
        }

        private void ApplyEffectSettings()
        {
            EffectPreset preset = GetCurrentEffect();
            if (preset == null) return;

            if (meleeHitEffect != null)
            {
                ParticleSystem[] particles = meleeHitEffect.GetComponentsInChildren<ParticleSystem>();
                foreach (var ps in particles)
                {
                    var main = ps.main;
                    main.startColor = preset.primaryColor;
                    main.maxParticles = Mathf.RoundToInt(preset.particleCount * 0.5f);
                    main.startSizeMultiplier = preset.effectSize;
                }
            }

            if (rangedHitEffect != null)
            {
                ParticleSystem[] particles = rangedHitEffect.GetComponentsInChildren<ParticleSystem>();
                foreach (var ps in particles)
                {
                    var main = ps.main;
                    main.startColor = preset.secondaryColor;
                    main.maxParticles = Mathf.RoundToInt(preset.particleCount * 0.3f);
                    main.startSizeMultiplier = preset.effectSize * 0.8f;
                }
            }

            if (ultimateEffect != null)
            {
                ParticleSystem[] particles = ultimateEffect.GetComponentsInChildren<ParticleSystem>();
                foreach (var ps in particles)
                {
                    var main = ps.main;
                    var colorGradient = new Gradient();
                    colorGradient.SetKeys(
                        new GradientColorKey[] {
                            new GradientColorKey(preset.primaryColor, 0f),
                            new GradientColorKey(preset.secondaryColor, 0.5f),
                            new GradientColorKey(preset.primaryColor, 1f)
                        },
                        new GradientAlphaKey[] {
                            new GradientAlphaKey(1f, 0f),
                            new GradientAlphaKey(0.5f, 1f)
                        }
                    );
                    main.startColor = colorGradient;
                    main.maxParticles = preset.particleCount;
                    main.startSizeMultiplier = preset.effectSize * 1.5f;
                }
            }

            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.BroadcastMessage(
                    MessageType.EffectSync,
                    JsonUtility.ToJson(new EffectSyncData
                    {
                        playerId = NetworkManager.Instance.localPlayerId,
                        effectId = currentEffectId
                    })
                );
            }
        }

        public EffectPreset GetCurrentEffect()
        {
            return effectPresets.Find(e => e.id == currentEffectId);
        }

        public EffectPreset GetEffect(string effectId)
        {
            return effectPresets.Find(e => e.id == effectId);
        }

        public bool IsEffectUnlocked(string effectId)
        {
            return unlockedEffectIds.Contains(effectId);
        }

        public void PlayMeleeHitEffect(Vector3 position)
        {
            if (meleeHitEffect != null && effectIntensity > 0)
            {
                GameObject effect = Instantiate(meleeHitEffect, position, Quaternion.identity);
                effect.transform.localScale *= effectIntensity;
                Destroy(effect, 2f);
            }

            if (screenShakeEnabled)
            {
                Camera.main?.GetComponent<CameraShake>()?.Shake(0.1f, 0.1f * effectIntensity);
            }
        }

        public void PlayRangedHitEffect(Vector3 position)
        {
            if (rangedHitEffect != null && effectIntensity > 0)
            {
                GameObject effect = Instantiate(rangedHitEffect, position, Quaternion.identity);
                effect.transform.localScale *= effectIntensity;
                Destroy(effect, 1.5f);
            }

            if (screenShakeEnabled)
            {
                Camera.main?.GetComponent<CameraShake>()?.Shake(0.05f, 0.05f * effectIntensity);
            }
        }

        public void PlayNetworkEffect(SkillSyncData skillData)
        {
            if (skillData == null) return;

            EffectPreset preset = GetEffect(skillData.effectId);
            if (preset == null) preset = GetCurrentEffect();

            GameObject effectPrefab = null;
            switch (skillData.skillType)
            {
                case "melee":
                    effectPrefab = meleeHitEffect;
                    break;
                case "ranged":
                    effectPrefab = rangedHitEffect;
                    break;
                case "ultimate":
                    effectPrefab = ultimateEffect;
                    break;
            }

            if (effectPrefab != null)
            {
                GameObject effect = Instantiate(effectPrefab, skillData.position, Quaternion.identity);
                ParticleSystem[] particles = effect.GetComponentsInChildren<ParticleSystem>();
                foreach (var ps in particles)
                {
                    var main = ps.main;
                    main.startColor = preset.primaryColor;
                }
                Destroy(effect, 2f);
            }
        }

        public void TriggerSlowMotion()
        {
            if (slowMotionEnabled && effectIntensity > 0)
            {
                StartCoroutine(SlowMotionCoroutine());
            }
        }

        private System.Collections.IEnumerator SlowMotionCoroutine()
        {
            Time.timeScale = slowMotionTimeScale;
            yield return new WaitForSecondsRealtime(slowMotionDuration);
            Time.timeScale = 1f;
        }

        public void SetEffectIntensity(float intensity)
        {
            effectIntensity = Mathf.Clamp01(intensity);
        }

        public void ToggleScreenShake(bool enabled)
        {
            screenShakeEnabled = enabled;
        }

        public void ToggleSlowMotion(bool enabled)
        {
            slowMotionEnabled = enabled;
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
    public class EffectPreset
    {
        public string id;
        public string name;
        public string description;
        public int rarity;
        public bool unlocked;
        public string unlockCondition;
        public int price;
        public Color primaryColor;
        public Color secondaryColor;
        public int particleCount;
        public float effectSize;
        public bool hasRainbow = false;
        public bool hasElectricArc = false;
        public bool hasShockwave = false;
        public Sprite previewSprite;
    }

    [System.Serializable]
    public class EffectSyncData
    {
        public string playerId;
        public string effectId;
    }
}
