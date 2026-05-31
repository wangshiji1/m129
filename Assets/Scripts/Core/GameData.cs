using System;
using System.Collections.Generic;
using UnityEngine;

namespace CyberpunkAction.Core
{
    [Serializable]
    public class GameSaveData
    {
        public int currentChapter;
        public int currentLevel;
        public PlayerData playerData;
        public List<string> unlockedSkins;
        public List<string> unlockedWeapons;
        public DateTime saveTime;
        public int playTimeSeconds;
    }

    [Serializable]
    public class PlayerData
    {
        public int maxHealth;
        public int currentHealth;
        public int maxEnergy;
        public int currentEnergy;
        public int attackPower;
        public int defense;
        public float moveSpeed;
        public int skillPoints;
        public int credits;
        
        public SkillData meleeSkill;
        public SkillData rangedSkill;
        public SkillData dodgeSkill;
        public SkillData ultimateSkill;
        
        public EquipmentData weapon;
        public EquipmentData armor;
        public EquipmentData accessory;
    }

    [Serializable]
    public class SkillData
    {
        public string skillName;
        public int level;
        public int maxLevel;
        public float cooldown;
        public float currentCooldown;
        public int energyCost;
        public int damage;
    }

    [Serializable]
    public class EquipmentData
    {
        public string id;
        public string name;
        public EquipmentType type;
        public int rarity;
        public int level;
        public int attackBonus;
        public int defenseBonus;
        public int healthBonus;
        public int energyBonus;
    }

    public enum EquipmentType
    {
        Weapon,
        Armor,
        Accessory
    }

    public enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }
}
