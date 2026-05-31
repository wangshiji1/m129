using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using CyberpunkAction.Core;
using CyberpunkAction.Systems;

namespace CyberpunkAction.UI
{
    public class EquipmentUI : MonoBehaviour
    {
        [Header("当前装备显示")]
        public Image weaponIcon;
        public Text weaponName;
        public Text weaponStats;
        public Image armorIcon;
        public Text armorName;
        public Text armorStats;
        public Image accessoryIcon;
        public Text accessoryName;
        public Text accessoryStats;

        [Header("装备列表")]
        public GameObject equipmentItemPrefab;
        public Transform equipmentListContainer;
        private List<GameObject> equipmentItems = new List<GameObject>();

        [Header("强化面板")]
        public GameObject upgradePanel;
        public Text upgradeItemName;
        public Text currentLevel;
        public Text nextLevelStats;
        public Text upgradeCost;
        public Button upgradeButton;
        public Slider upgradeProgress;

        [Header("属性总览")]
        public Text totalAttackText;
        public Text totalDefenseText;
        public Text totalHealthText;
        public Text totalEnergyText;
        public Text creditsText;

        private EquipmentData selectedEquipment;

        private void OnEnable()
        {
            RefreshUI();
        }

        public void RefreshUI()
        {
            UpdateCurrentEquipment();
            UpdateEquipmentList();
            UpdateTotalStats();
            UpdateCredits();
        }

        private void UpdateCurrentEquipment()
        {
            if (EquipmentSystem.Instance == null) return;

            EquipmentData weapon = EquipmentSystem.Instance.currentWeapon;
            if (weapon != null)
            {
                if (weaponName != null) weaponName.text = $"{weapon.name} Lv.{weapon.level}";
                if (weaponStats != null) weaponStats.text = $"攻击 +{weapon.attackBonus}";
            }

            EquipmentData armor = EquipmentSystem.Instance.currentArmor;
            if (armor != null)
            {
                if (armorName != null) armorName.text = $"{armor.name} Lv.{armor.level}";
                if (armorStats != null) armorStats.text = $"防御 +{armor.defenseBonus}";
            }

            EquipmentData accessory = EquipmentSystem.Instance.currentAccessory;
            if (accessory != null)
            {
                if (accessoryName != null) accessoryName.text = $"{accessory.name} Lv.{accessory.level}";
                if (accessoryStats != null) accessoryStats.text = $"生命 +{accessory.healthBonus} 能量 +{accessory.energyBonus}";
            }
        }

        private void UpdateEquipmentList()
        {
            foreach (var item in equipmentItems)
            {
                Destroy(item);
            }
            equipmentItems.Clear();

            if (EquipmentSystem.Instance == null || equipmentItemPrefab == null || equipmentListContainer == null) return;

            foreach (var equipment in EquipmentSystem.Instance.ownedEquipment)
            {
                GameObject item = Instantiate(equipmentItemPrefab, equipmentListContainer);
                equipmentItems.Add(item);

                EquipmentItemUI itemUI = item.GetComponent<EquipmentItemUI>();
                if (itemUI != null)
                {
                    itemUI.SetEquipment(equipment, this);
                }
            }
        }

        private void UpdateTotalStats()
        {
            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats == null) return;

            if (totalAttackText != null)
                totalAttackText.text = $"攻击: {playerStats.GetTotalAttack()}";
            if (totalDefenseText != null)
                totalDefenseText.text = $"防御: {playerStats.GetTotalDefense()}";
            if (totalHealthText != null)
                totalHealthText.text = $"生命: {playerStats.maxHealth}";
            if (totalEnergyText != null)
                totalEnergyText.text = $"能量: {playerStats.maxEnergy}";
        }

        private void UpdateCredits()
        {
            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats != null && creditsText != null)
            {
                creditsText.text = $"$ {playerStats.credits:N0}";
            }
        }

        public void SelectEquipment(EquipmentData equipment)
        {
            selectedEquipment = equipment;
            ShowUpgradePanel(equipment);
        }

        public void EquipSelected()
        {
            if (selectedEquipment != null && EquipmentSystem.Instance != null)
            {
                EquipmentSystem.Instance.EquipItem(selectedEquipment);
                RefreshUI();
            }
        }

        private void ShowUpgradePanel(EquipmentData equipment)
        {
            if (upgradePanel == null) return;

            upgradePanel.SetActive(true);

            if (upgradeItemName != null) upgradeItemName.text = equipment.name;
            if (currentLevel != null) currentLevel.text = $"当前等级: {equipment.level}";
            
            if (equipment.level >= 5)
            {
                if (nextLevelStats != null) nextLevelStats.text = "已达最高等级";
                if (upgradeCost != null) upgradeCost.text = "-";
                if (upgradeButton != null) upgradeButton.interactable = false;
            }
            else
            {
                int cost = EquipmentSystem.Instance.GetUpgradeCost(equipment.level);
                if (nextLevelStats != null)
                {
                    nextLevelStats.text = $"下一级:\n攻击 +{Mathf.RoundToInt(equipment.attackBonus * 1.2f) + 5}\n" +
                        $"防御 +{Mathf.RoundToInt(equipment.defenseBonus * 1.2f) + 3}";
                }
                if (upgradeCost != null) upgradeCost.text = $"$ {cost:N0}";
                
                Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
                if (upgradeButton != null)
                {
                    upgradeButton.interactable = playerStats != null && playerStats.credits >= cost;
                }
            }

            if (upgradeProgress != null)
            {
                upgradeProgress.value = equipment.level / 5f;
            }
        }

        public void OnUpgradeButton()
        {
            if (selectedEquipment == null || EquipmentSystem.Instance == null) return;

            bool success = EquipmentSystem.Instance.UpgradeEquipment(selectedEquipment);
            
            if (success)
            {
                ShowUpgradePanel(selectedEquipment);
                RefreshUI();
            }
            else
            {
                Debug.Log("强化失败!");
            }
        }

        public void OnCloseButton()
        {
            gameObject.SetActive(false);
            GameManager.Instance?.ResumeGame();
        }
    }

    public class EquipmentItemUI : MonoBehaviour
    {
        public Image icon;
        public Text itemName;
        public Text itemLevel;
        public Image rarityBackground;

        private EquipmentData equipment;
        private EquipmentUI parentUI;

        public void SetEquipment(EquipmentData data, EquipmentUI parent)
        {
            equipment = data;
            parentUI = parent;

            if (itemName != null) itemName.text = data.name;
            if (itemLevel != null) itemLevel.text = $"Lv.{data.level}";

            if (rarityBackground != null)
            {
                switch (data.rarity)
                {
                    case 0: rarityBackground.color = Color.gray; break;
                    case 1: rarityBackground.color = Color.green; break;
                    case 2: rarityBackground.color = Color.blue; break;
                    case 3: rarityBackground.color = new Color(0.5f, 0f, 0.5f); break;
                    case 4: rarityBackground.color = Color.yellow; break;
                }
            }

            Button button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(OnClick);
            }
        }

        private void OnClick()
        {
            parentUI.SelectEquipment(equipment);
        }
    }
}
