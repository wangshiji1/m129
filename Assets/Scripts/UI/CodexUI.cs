using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using CyberpunkAction.Collectibles;
using CyberpunkAction.Systems;
using CyberpunkAction.Core;

namespace CyberpunkAction.UI
{
    public class CodexUI : MonoBehaviour
    {
        [Header("主面板")]
        public GameObject codexPanel;
        public Button closeButton;
        public Button enemyTab;
        public Button weaponTab;
        public Button bossTab;
        public Button secretTab;

        [Header("进度显示")]
        public Text completionRateText;
        public Image completionBar;

        [Header("分类内容")]
        public Transform enemyContent;
        public Transform weaponContent;
        public Transform bossContent;
        public Transform secretContent;

        [Header("物品模板")]
        public GameObject codexItemPrefab;

        [Header("详情面板")]
        public GameObject detailPanel;
        public Image detailIcon;
        public Text detailName;
        public Text detailDescription;
        public Text detailRarity;
        public Text detailLocation;
        public Text detailStats;
        public Button detailCloseButton;

        [Header("颜色配置")]
        public Color[] rarityColors;
        public string[] rarityNames;

        private CollectibleManager collectibleManager;
        private AchievementSystem achievementSystem;
        private CodexCategory currentCategory = CodexCategory.Enemy;

        private void Start()
        {
            collectibleManager = CollectibleManager.Instance;
            achievementSystem = AchievementSystem.Instance;

            closeButton.onClick.AddListener(CloseCodex);
            detailCloseButton.onClick.AddListener(CloseDetail);

            enemyTab.onClick.AddListener(() => SwitchCategory(CodexCategory.Enemy));
            weaponTab.onClick.AddListener(() => SwitchCategory(CodexCategory.Weapon));
            bossTab.onClick.AddListener(() => SwitchCategory(CodexCategory.Boss));
            secretTab.onClick.AddListener(() => SwitchCategory(CodexCategory.Secret));

            UpdateCompletionRate();
            PopulateAllCategories();
            SwitchCategory(CodexCategory.Enemy);

            if (codexPanel != null)
            {
                codexPanel.SetActive(false);
            }
            if (detailPanel != null)
            {
                detailPanel.SetActive(false);
            }
        }

        private void OnEnable()
        {
            EventManager.Subscribe<CollectibleData>("OnCollectibleDiscovered", OnCollectibleDiscovered);
        }

        private void OnDisable()
        {
            EventManager.Unsubscribe<CollectibleData>("OnCollectibleDiscovered", OnCollectibleDiscovered);
        }

        private void OnCollectibleDiscovered(CollectibleData data)
        {
            UpdateCompletionRate();
            PopulateCategory(currentCategory);
        }

        public void OpenCodex()
        {
            if (codexPanel != null)
            {
                codexPanel.SetActive(true);
                UpdateCompletionRate();
                PopulateAllCategories();
            }
        }

        public void CloseCodex()
        {
            if (codexPanel != null)
            {
                codexPanel.SetActive(false);
            }
        }

        private void UpdateCompletionRate()
        {
            if (collectibleManager == null) return;

            float rate = collectibleManager.GetCompletionRate();
            if (completionRateText != null)
            {
                completionRateText.text = $"图鉴完成度: {Mathf.RoundToInt(rate * 100)}%";
            }
            if (completionBar != null)
            {
                completionBar.fillAmount = rate;
            }
        }

        private void SwitchCategory(CodexCategory category)
        {
            currentCategory = category;

            enemyContent?.gameObject.SetActive(category == CodexCategory.Enemy);
            weaponContent?.gameObject.SetActive(category == CodexCategory.Weapon);
            bossContent?.gameObject.SetActive(category == CodexCategory.Boss);
            secretContent?.gameObject.SetActive(category == CodexCategory.Secret);

            UpdateTabColors();
        }

        private void UpdateTabColors()
        {
            Color activeColor = new Color(1f, 0.8f, 0f);
            Color inactiveColor = new Color(0.5f, 0.5f, 0.5f);

            if (enemyTab != null)
            {
                enemyTab.image.color = currentCategory == CodexCategory.Enemy ? activeColor : inactiveColor;
            }
            if (weaponTab != null)
            {
                weaponTab.image.color = currentCategory == CodexCategory.Weapon ? activeColor : inactiveColor;
            }
            if (bossTab != null)
            {
                bossTab.image.color = currentCategory == CodexCategory.Boss ? activeColor : inactiveColor;
            }
            if (secretTab != null)
            {
                secretTab.image.color = currentCategory == CodexCategory.Secret ? activeColor : inactiveColor;
            }
        }

        private void PopulateAllCategories()
        {
            PopulateCategory(CodexCategory.Enemy);
            PopulateCategory(CodexCategory.Weapon);
            PopulateCategory(CodexCategory.Boss);
            PopulateCategory(CodexCategory.Secret);
        }

        private void PopulateCategory(CodexCategory category)
        {
            Transform content = GetContentTransform(category);
            if (content == null || codexItemPrefab == null || collectibleManager == null) return;

            foreach (Transform child in content)
            {
                Destroy(child.gameObject);
            }

            List<CollectibleData> collectibles = collectibleManager.GetCollectiblesByCategory(category);
            foreach (var collectible in collectibles)
            {
                GameObject itemObj = Instantiate(codexItemPrefab, content);
                CodexItemUI itemUI = itemObj.GetComponent<CodexItemUI>();
                if (itemUI == null)
                {
                    itemUI = itemObj.AddComponent<CodexItemUI>();
                }

                bool isDiscovered = collectibleManager.IsDiscovered(collectible.id);
                itemUI.Initialize(collectible, isDiscovered, rarityColors, rarityNames, ShowDetail);
            }
        }

        private Transform GetContentTransform(CodexCategory category)
        {
            switch (category)
            {
                case CodexCategory.Enemy: return enemyContent;
                case CodexCategory.Weapon: return weaponContent;
                case CodexCategory.Boss: return bossContent;
                case CodexCategory.Secret: return secretContent;
                default: return null;
            }
        }

        public void ShowDetail(CollectibleData data)
        {
            if (detailPanel == null || collectibleManager == null) return;

            bool isDiscovered = collectibleManager.IsDiscovered(data.id);
            detailPanel.SetActive(true);

            if (detailIcon != null)
            {
                detailIcon.sprite = isDiscovered ? data.icon : null;
                detailIcon.color = isDiscovered ? Color.white : Color.black;
            }

            if (detailName != null)
            {
                detailName.text = isDiscovered ? data.name : "???";
            }

            if (detailDescription != null)
            {
                detailDescription.text = isDiscovered ? data.description : "尚未发现";
            }

            if (detailRarity != null)
            {
                detailRarity.text = isDiscovered ? $"稀有度: {rarityNames[Mathf.Clamp(data.rarity, 0, rarityNames.Length - 1)]}" : "???";
                detailRarity.color = isDiscovered ? rarityColors[Mathf.Clamp(data.rarity, 0, rarityColors.Length - 1)] : Color.gray;
            }

            if (detailLocation != null)
            {
                detailLocation.text = isDiscovered ? $"出现地点: {data.location}" : "???";
            }

            if (detailStats != null)
            {
                if (isDiscovered)
                {
                    string statsText = string.Empty;
                    if (!string.IsNullOrEmpty(data.stats))
                    {
                        statsText = data.stats;
                    }
                    else if (data.category == CodexCategory.Enemy)
                    {
                        statsText = $"生命值: {data.hp}\n攻击力: {data.damage}";
                    }
                    else if (data.category == CodexCategory.Weapon)
                    {
                        statsText = $"伤害: {data.damage}\n射速: {data.fireRate}";
                    }
                    detailStats.text = statsText;
                }
                else
                {
                    detailStats.text = "???";
                }
            }
        }

        public void CloseDetail()
        {
            if (detailPanel != null)
            {
                detailPanel.SetActive(false);
            }
        }
    }

    public class CodexItemUI : MonoBehaviour
    {
        public Image icon;
        public Text itemName;
        public Image rarityBorder;
        public Button itemButton;

        private CollectibleData data;
        private bool isDiscovered;
        private System.Action<CollectibleData> onSelect;

        public void Initialize(CollectibleData data, bool isDiscovered, Color[] rarityColors, string[] rarityNames, System.Action<CollectibleData> onSelect)
        {
            this.data = data;
            this.isDiscovered = isDiscovered;
            this.onSelect = onSelect;

            if (icon != null)
            {
                icon.sprite = isDiscovered ? data.icon : null;
                icon.color = isDiscovered ? Color.white : new Color(0.1f, 0.1f, 0.1f);
            }

            if (itemName != null)
            {
                itemName.text = isDiscovered ? data.name : "???";
                itemName.color = isDiscovered ? Color.white : Color.gray;
            }

            if (rarityBorder != null)
            {
                int rarityIndex = Mathf.Clamp(data.rarity, 0, rarityColors.Length - 1);
                rarityBorder.color = isDiscovered ? rarityColors[rarityIndex] : new Color(0.2f, 0.2f, 0.2f);
            }

            if (itemButton != null)
            {
                itemButton.onClick.RemoveAllListeners();
                itemButton.onClick.AddListener(() => onSelect?.Invoke(data));
            }

            if (!isDiscovered)
            {
                var lockIcon = transform.Find("LockIcon");
                if (lockIcon == null)
                {
                    GameObject lockObj = new GameObject("LockIcon");
                    lockObj.transform.SetParent(transform, false);
                    Text lockText = lockObj.AddComponent<Text>();
                    lockText.text = "🔒";
                    lockText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                    lockText.fontSize = 24;
                    lockText.alignment = TextAnchor.MiddleCenter;
                    lockText.color = Color.white;
                }
            }
            else
            {
                var lockIcon = transform.Find("LockIcon");
                if (lockIcon != null)
                {
                    Destroy(lockIcon.gameObject);
                }
            }
        }
    }
}
