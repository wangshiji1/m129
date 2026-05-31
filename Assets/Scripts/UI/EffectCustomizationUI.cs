using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using CyberpunkAction.Effects;
using CyberpunkAction.Systems;

namespace CyberpunkAction.UI
{
    public class EffectCustomizationUI : MonoBehaviour
    {
        [Header("主面板")]
        public GameObject effectPanel;
        public Button closeButton;
        public Button weaponSkinTab;
        public Button effectTab;
        public Button settingsTab;

        [Header("武器皮肤面板")]
        public GameObject weaponSkinPanel;
        public Transform meleeSkinContent;
        public Transform rangedSkinContent;
        public GameObject weaponSkinItemPrefab;

        [Header("特效面板")]
        public GameObject effectPanelObj;
        public Transform effectContent;
        public GameObject effectItemPrefab;

        [Header("设置面板")]
        public GameObject settingsPanel;
        public Slider intensitySlider;
        public Text intensityValue;
        public Toggle screenShakeToggle;
        public Toggle slowMotionToggle;
        public Slider slowMotionDurationSlider;
        public Text slowMotionDurationValue;
        public Button resetButton;

        [Header("预览")]
        public GameObject previewArea;
        public Text currentEffectName;
        public Text currentMeleeSkinName;
        public Text currentRangedSkinName;
        public Button previewMeleeButton;
        public Button previewRangedButton;
        public Button previewUltimateButton;

        [Header("颜色配置")]
        public Color[] rarityColors;
        public string[] rarityNames;

        private WeaponSkinSystem weaponSkinSystem;
        private EffectManager effectManager;
        private enum PanelType { WeaponSkin, Effect, Settings }
        private PanelType currentPanel = PanelType.WeaponSkin;

        private void Start()
        {
            weaponSkinSystem = WeaponSkinSystem.Instance;
            effectManager = EffectManager.Instance;

            closeButton.onClick.AddListener(ClosePanel);
            weaponSkinTab.onClick.AddListener(() => SwitchPanel(PanelType.WeaponSkin));
            effectTab.onClick.AddListener(() => SwitchPanel(PanelType.Effect));
            settingsTab.onClick.AddListener(() => SwitchPanel(PanelType.Settings));

            previewMeleeButton.onClick.AddListener(PreviewMeleeEffect);
            previewRangedButton.onClick.AddListener(PreviewRangedEffect);
            previewUltimateButton.onClick.AddListener(PreviewUltimateEffect);
            resetButton.onClick.AddListener(ResetSettings);

            intensitySlider.onValueChanged.AddListener(OnIntensityChanged);
            slowMotionDurationSlider.onValueChanged.AddListener(OnSlowMotionDurationChanged);
            screenShakeToggle.onValueChanged.AddListener(OnScreenShakeToggled);
            slowMotionToggle.onValueChanged.AddListener(OnSlowMotionToggled);

            InitializeSettingsUI();
            PopulateWeaponSkins();
            PopulateEffects();
            UpdateCurrentDisplay();
            SwitchPanel(PanelType.WeaponSkin);

            if (effectPanel != null)
            {
                effectPanel.SetActive(false);
            }
        }

        public void OpenPanel()
        {
            if (effectPanel != null)
            {
                effectPanel.SetActive(true);
                InitializeSettingsUI();
                PopulateWeaponSkins();
                PopulateEffects();
                UpdateCurrentDisplay();
            }
        }

        public void ClosePanel()
        {
            if (effectPanel != null)
            {
                effectPanel.SetActive(false);
            }
        }

        private void SwitchPanel(PanelType panel)
        {
            currentPanel = panel;

            weaponSkinPanel?.SetActive(panel == PanelType.WeaponSkin);
            effectPanelObj?.SetActive(panel == PanelType.Effect);
            settingsPanel?.SetActive(panel == PanelType.Settings);

            UpdateTabColors();
        }

        private void UpdateTabColors()
        {
            Color activeColor = new Color(1f, 0.8f, 0f);
            Color inactiveColor = new Color(0.5f, 0.5f);

            if (weaponSkinTab != null)
            {
                weaponSkinTab.image.color = currentPanel == PanelType.WeaponSkin ? activeColor : inactiveColor;
            }
            if (effectTab != null)
            {
                effectTab.image.color = currentPanel == PanelType.Effect ? activeColor : inactiveColor;
            }
            if (settingsTab != null)
            {
                settingsTab.image.color = currentPanel == PanelType.Settings ? activeColor : inactiveColor;
            }
        }

        private void InitializeSettingsUI()
        {
            if (effectManager == null) return;

            if (intensitySlider != null)
            {
                intensitySlider.value = effectManager.effectIntensity;
            }
            if (intensityValue != null)
            {
                intensityValue.text = $"{Mathf.RoundToInt(effectManager.effectIntensity * 100)}%";
            }
            if (screenShakeToggle != null)
            {
                screenShakeToggle.isOn = effectManager.screenShakeEnabled;
            }
            if (slowMotionToggle != null)
            {
                slowMotionToggle.isOn = effectManager.slowMotionEnabled;
            }
            if (slowMotionDurationSlider != null)
            {
                slowMotionDurationSlider.value = effectManager.slowMotionDuration;
            }
            if (slowMotionDurationValue != null)
            {
                slowMotionDurationValue.text = $"{effectManager.slowMotionDuration:F1}秒";
            }
        }

        private void OnIntensityChanged(float value)
        {
            if (effectManager != null)
            {
                effectManager.SetEffectIntensity(value);
            }
            if (intensityValue != null)
            {
                intensityValue.text = $"{Mathf.RoundToInt(value * 100)}%";
            }
        }

        private void OnScreenShakeToggled(bool value)
        {
            effectManager?.ToggleScreenShake(value);
        }

        private void OnSlowMotionToggled(bool value)
        {
            effectManager?.ToggleSlowMotion(value);
        }

        private void OnSlowMotionDurationChanged(float value)
        {
            if (effectManager != null)
            {
                effectManager.slowMotionDuration = value;
            }
            if (slowMotionDurationValue != null)
            {
                slowMotionDurationValue.text = $"{value:F1}秒";
            }
        }

        private void ResetSettings()
        {
            if (effectManager != null)
            {
                effectManager.SetEffectIntensity(1f);
                effectManager.ToggleScreenShake(true);
                effectManager.ToggleSlowMotion(true);
                effectManager.slowMotionDuration = 0.1f;
            }
            InitializeSettingsUI();
        }

        private void PopulateWeaponSkins()
        {
            if (weaponSkinSystem == null || weaponSkinItemPrefab == null) return;

            if (meleeSkinContent != null)
            {
                foreach (Transform child in meleeSkinContent)
                {
                    Destroy(child.gameObject);
                }

                foreach (var skin in weaponSkinSystem.meleeSkins)
                {
                    GameObject itemObj = Instantiate(weaponSkinItemPrefab, meleeSkinContent);
                    WeaponSkinItemUI itemUI = itemObj.GetComponent<WeaponSkinItemUI>();
                    if (itemUI == null) itemUI = itemObj.AddComponent<WeaponSkinItemUI>();

                    bool isUnlocked = weaponSkinSystem.IsSkinUnlocked(skin.id);
                    bool isEquipped = weaponSkinSystem.GetCurrentMeleeSkin()?.id == skin.id;
                    itemUI.Initialize(skin, isUnlocked, isEquipped, rarityColors, rarityNames, OnWeaponSkinClicked, true);
                }
            }

            if (rangedSkinContent != null)
            {
                foreach (Transform child in rangedSkinContent)
                {
                    Destroy(child.gameObject);
                }

                foreach (var skin in weaponSkinSystem.rangedSkins)
                {
                    GameObject itemObj = Instantiate(weaponSkinItemPrefab, rangedSkinContent);
                    WeaponSkinItemUI itemUI = itemObj.GetComponent<WeaponSkinItemUI>();
                    if (itemUI == null) itemUI = itemObj.AddComponent<WeaponSkinItemUI>();

                    bool isUnlocked = weaponSkinSystem.IsSkinUnlocked(skin.id);
                    bool isEquipped = weaponSkinSystem.GetCurrentRangedSkin()?.id == skin.id;
                    itemUI.Initialize(skin, isUnlocked, isEquipped, rarityColors, rarityNames, OnWeaponSkinClicked, false);
                }
            }
        }

        private void OnWeaponSkinClicked(WeaponSkin skin, bool isMelee)
        {
            if (weaponSkinSystem == null) return;

            if (weaponSkinSystem.IsSkinUnlocked(skin.id))
            {
                if (isMelee)
                {
                    weaponSkinSystem.EquipMeleeSkin(skin.id);
                }
                else
                {
                    weaponSkinSystem.EquipRangedSkin(skin.id);
                }
            }
            else
            {
                if (weaponSkinSystem.PurchaseSkin(skin.id))
                {
                    PopulateWeaponSkins();
                }
            }

            UpdateCurrentDisplay();
            PopulateWeaponSkins();
        }

        private void PopulateEffects()
        {
            if (effectManager == null || effectItemPrefab == null || effectContent == null) return;

            foreach (Transform child in effectContent)
            {
                Destroy(child.gameObject);
            }

            foreach (var effect in effectManager.effectPresets)
            {
                GameObject itemObj = Instantiate(effectItemPrefab, effectContent);
                EffectItemUI itemUI = itemObj.GetComponent<EffectItemUI>();
                if (itemUI == null) itemUI = itemObj.AddComponent<EffectItemUI>();

                bool isUnlocked = effectManager.IsEffectUnlocked(effect.id);
                bool isEquipped = effectManager.currentEffectId == effect.id;
                itemUI.Initialize(effect, isUnlocked, isEquipped, rarityColors, rarityNames, OnEffectClicked);
            }
        }

        private void OnEffectClicked(EffectPreset effect)
        {
            if (effectManager == null) return;

            if (effectManager.IsEffectUnlocked(effect.id))
            {
                effectManager.EquipEffect(effect.id);
            }
            else
            {
                if (effectManager.PurchaseEffect(effect.id))
                {
                    PopulateEffects();
                }
            }

            UpdateCurrentDisplay();
            PopulateEffects();
        }

        private void UpdateCurrentDisplay()
        {
            if (weaponSkinSystem != null)
            {
                if (currentMeleeSkinName != null)
                {
                    currentMeleeSkinName.text = $"近战: {weaponSkinSystem.GetCurrentMeleeSkin()?.name ?? "标准"}";
                }
                if (currentRangedSkinName != null)
                {
                    currentRangedSkinName.text = $"远程: {weaponSkinSystem.GetCurrentRangedSkin()?.name ?? "标准"}";
                }
            }

            if (effectManager != null && currentEffectName != null)
            {
                currentEffectName.text = $"特效: {effectManager.GetCurrentEffect()?.name ?? "标准"}";
            }
        }

        private void PreviewMeleeEffect()
        {
            effectManager?.PlayMeleeHitEffect(previewArea != null ? previewArea.transform.position : Vector3.zero);
        }

        private void PreviewRangedEffect()
        {
            effectManager?.PlayRangedHitEffect(previewArea != null ? previewArea.transform.position : Vector3.zero);
        }

        private void PreviewUltimateEffect()
        {
            effectManager?.TriggerSlowMotion();
        }
    }

    public class WeaponSkinItemUI : MonoBehaviour
    {
        public Image icon;
        public Text skinName;
        public Text priceText;
        public Image rarityBorder;
        public Image equippedCheck;
        public Image lockIcon;
        public Button itemButton;

        private WeaponSkin skin;
        private bool isMelee;
        private System.Action<WeaponSkin, bool> onClick;

        public void Initialize(WeaponSkin skin, bool isUnlocked, bool isEquipped, Color[] rarityColors, string[] rarityNames,
            System.Action<WeaponSkin, bool> onClick, bool isMelee)
        {
            this.skin = skin;
            this.isMelee = isMelee;
            this.onClick = onClick;

            if (icon != null)
            {
                icon.sprite = skin.previewSprite;
                icon.color = isUnlocked ? skin.colorTint : Color.gray;
            }

            if (skinName != null)
            {
                skinName.text = skin.name;
                skinName.color = isUnlocked ? Color.white : Color.gray;
            }

            if (priceText != null)
            {
                if (isUnlocked)
                {
                    priceText.text = isEquipped ? "已装备" : "点击装备";
                    priceText.color = isEquipped ? Color.green : new Color(0.8f, 0.8f, 0.8f);
                }
                else
                {
                    priceText.text = $"💰 {skin.price}";
                    priceText.color = new Color(1f, 0.8f, 0.2f);
                }
            }

            if (rarityBorder != null)
            {
                int rarityIndex = Mathf.Clamp(skin.rarity, 0, rarityColors.Length - 1);
                rarityBorder.color = isUnlocked ? rarityColors[rarityIndex] : new Color(0.3f, 0.3f, 0.3f);
            }

            if (equippedCheck != null)
            {
                equippedCheck.gameObject.SetActive(isEquipped);
            }

            if (lockIcon != null)
            {
                lockIcon.gameObject.SetActive(!isUnlocked);
            }

            if (itemButton != null)
            {
                itemButton.onClick.RemoveAllListeners();
                itemButton.onClick.AddListener(() => onClick?.Invoke(skin, isMelee));
            }
        }
    }

    public class EffectItemUI : MonoBehaviour
    {
        public Image icon;
        public Text effectName;
        public Text descriptionText;
        public Text priceText;
        public Image rarityBorder;
        public Image equippedCheck;
        public Image lockIcon;
        public Image rainbowIndicator;
        public Image electricIndicator;
        public Button itemButton;

        private EffectPreset effect;
        private System.Action<EffectPreset> onClick;

        public void Initialize(EffectPreset effect, bool isUnlocked, bool isEquipped, Color[] rarityColors, string[] rarityNames,
            System.Action<EffectPreset> onClick)
        {
            this.effect = effect;
            this.onClick = onClick;

            if (icon != null)
            {
                icon.sprite = effect.previewSprite;
                icon.color = isUnlocked ? effect.primaryColor : Color.gray;
            }

            if (effectName != null)
            {
                effectName.text = effect.name;
                effectName.color = isUnlocked ? Color.white : Color.gray;
            }

            if (descriptionText != null)
            {
                descriptionText.text = effect.description;
                descriptionText.color = isUnlocked ? new Color(0.8f, 0.8f, 0.8f) : Color.gray;
            }

            if (priceText != null)
            {
                if (isUnlocked)
                {
                    priceText.text = isEquipped ? "已装备" : "点击装备";
                    priceText.color = isEquipped ? Color.green : new Color(0.8f, 0.8f, 0.8f);
                }
                else
                {
                    priceText.text = $"💰 {effect.price}";
                    priceText.color = new Color(1f, 0.8f, 0.2f);
                }
            }

            if (rarityBorder != null)
            {
                int rarityIndex = Mathf.Clamp(effect.rarity, 0, rarityColors.Length - 1);
                rarityBorder.color = isUnlocked ? rarityColors[rarityIndex] : new Color(0.3f, 0.3f, 0.3f);
            }

            if (equippedCheck != null)
            {
                equippedCheck.gameObject.SetActive(isEquipped);
            }

            if (lockIcon != null)
            {
                lockIcon.gameObject.SetActive(!isUnlocked);
            }

            if (rainbowIndicator != null)
            {
                rainbowIndicator.gameObject.SetActive(effect.hasRainbow);
            }

            if (electricIndicator != null)
            {
                electricIndicator.gameObject.SetActive(effect.hasElectricArc);
            }

            if (itemButton != null)
            {
                itemButton.onClick.RemoveAllListeners();
                itemButton.onClick.AddListener(() => onClick?.Invoke(effect));
            }
        }
    }
}
