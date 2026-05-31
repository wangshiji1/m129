using UnityEngine;
using System.Collections.Generic;
using CyberpunkAction.Core;

namespace CyberpunkAction.Systems
{
    public class EquipmentSystem : MonoBehaviour
    {
        public static EquipmentSystem Instance { get; private set; }

        [Header("装备列表")]
        public List<EquipmentData> ownedEquipment = new List<EquipmentData>();
        public EquipmentData currentWeapon;
        public EquipmentData currentArmor;
        public EquipmentData currentAccessory;

        [Header("强化设置")]
        public int[] upgradeCosts = { 100, 250, 500, 1000, 2000 };
        public float upgradeSuccessRate = 0.8f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeDefaultEquipment();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeDefaultEquipment()
        {
            currentWeapon = new EquipmentData
            {
                id = "weapon_basic",
                name = "基础光刃",
                type = EquipmentType.Weapon,
                rarity = 0,
                level = 1,
                attackBonus = 0,
                defenseBonus = 0,
                healthBonus = 0,
                energyBonus = 0
            };
            ownedEquipment.Add(currentWeapon);

            currentArmor = new EquipmentData
            {
                id = "armor_basic",
                name = "基础装甲",
                type = EquipmentType.Armor,
                rarity = 0,
                level = 1,
                attackBonus = 0,
                defenseBonus = 0,
                healthBonus = 0,
                energyBonus = 0
            };
            ownedEquipment.Add(currentArmor);
        }

        public void AddEquipment(EquipmentData equipment)
        {
            if (!ownedEquipment.Exists(e => e.id == equipment.id))
            {
                ownedEquipment.Add(equipment);
                EventManager.TriggerEvent(EventNames.EquipmentChanged, equipment);
            }
        }

        public void EquipItem(EquipmentData equipment)
        {
            if (!ownedEquipment.Contains(equipment)) return;

            switch (equipment.type)
            {
                case EquipmentType.Weapon:
                    currentWeapon = equipment;
                    break;
                case EquipmentType.Armor:
                    currentArmor = equipment;
                    break;
                case EquipmentType.Accessory:
                    currentAccessory = equipment;
                    break;
            }

            UpdatePlayerStats();
            EventManager.TriggerEvent(EventNames.EquipmentChanged, equipment);
        }

        public bool UpgradeEquipment(EquipmentData equipment)
        {
            if (equipment.level >= 5) return false;

            int cost = upgradeCosts[equipment.level - 1];
            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();

            if (playerStats == null || playerStats.credits < cost)
            {
                return false;
            }

            playerStats.AddCredits(-cost);

            bool success = Random.value < upgradeSuccessRate;

            if (success)
            {
                equipment.level++;
                equipment.attackBonus = Mathf.RoundToInt(equipment.attackBonus * 1.2f) + 5;
                equipment.defenseBonus = Mathf.RoundToInt(equipment.defenseBonus * 1.2f) + 3;
                equipment.healthBonus = Mathf.RoundToInt(equipment.healthBonus * 1.1f) + 10;
                equipment.energyBonus = Mathf.RoundToInt(equipment.energyBonus * 1.1f) + 5;

                UpdatePlayerStats();
                EventManager.TriggerEvent(EventNames.EquipmentChanged, equipment);
            }

            return success;
        }

        private void UpdatePlayerStats()
        {
            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats != null)
            {
                playerStats.currentWeapon = currentWeapon;
                playerStats.currentArmor = currentArmor;
                playerStats.currentAccessory = currentAccessory;
            }
        }

        public int GetUpgradeCost(int level)
        {
            if (level >= 1 && level <= 5)
            {
                return upgradeCosts[level - 1];
            }
            return 0;
        }
    }
}
