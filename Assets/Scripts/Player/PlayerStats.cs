using UnityEngine;
using CyberpunkAction.Core;

namespace CyberpunkAction.Player
{
    public class PlayerStats : MonoBehaviour
    {
        [Header("基础属性")]
        public int maxHealth = 100;
        public int currentHealth;
        public int maxEnergy = 100;
        public int currentEnergy;
        public int attackPower = 20;
        public int defense = 10;
        public float moveSpeed = 8f;
        public int credits = 0;

        [Header("技能数据")]
        public SkillData meleeSkill;
        public SkillData rangedSkill;
        public SkillData dodgeSkill;
        public SkillData ultimateSkill;

        [Header("装备")]
        public EquipmentData currentWeapon;
        public EquipmentData currentArmor;
        public EquipmentData currentAccessory;

        private bool isDead = false;

        private void Start()
        {
            InitializeStats();
        }

        private void InitializeStats()
        {
            currentHealth = maxHealth;
            currentEnergy = maxEnergy;
            InitializeSkills();
        }

        private void InitializeSkills()
        {
            meleeSkill = new SkillData
            {
                skillName = "霓虹斩",
                level = 1,
                maxLevel = 5,
                cooldown = 0.8f,
                currentCooldown = 0f,
                energyCost = 5,
                damage = 30
            };

            rangedSkill = new SkillData
            {
                skillName = "等离子弹",
                level = 1,
                maxLevel = 5,
                cooldown = 1.5f,
                currentCooldown = 0f,
                energyCost = 10,
                damage = 25
            };

            dodgeSkill = new SkillData
            {
                skillName = "相位闪避",
                level = 1,
                maxLevel = 5,
                cooldown = 2f,
                currentCooldown = 0f,
                energyCost = 15,
                damage = 0
            };

            ultimateSkill = new SkillData
            {
                skillName = "过载觉醒",
                level = 1,
                maxLevel = 5,
                cooldown = 30f,
                currentCooldown = 0f,
                energyCost = 50,
                damage = 100
            };
        }

        private void Update()
        {
            UpdateSkillCooldowns();
            RegenerateEnergy();
        }

        private void UpdateSkillCooldowns()
        {
            if (meleeSkill.currentCooldown > 0)
                meleeSkill.currentCooldown -= Time.deltaTime;
            if (rangedSkill.currentCooldown > 0)
                rangedSkill.currentCooldown -= Time.deltaTime;
            if (dodgeSkill.currentCooldown > 0)
                dodgeSkill.currentCooldown -= Time.deltaTime;
            if (ultimateSkill.currentCooldown > 0)
                ultimateSkill.currentCooldown -= Time.deltaTime;
        }

        private void RegenerateEnergy()
        {
            if (currentEnergy < maxEnergy)
            {
                currentEnergy = Mathf.Min(currentEnergy + 2 * Time.deltaTime, maxEnergy);
                EventManager.TriggerEvent(EventNames.PlayerEnergyChanged, currentEnergy);
            }
        }

        public void TakeDamage(int damage)
        {
            if (isDead) return;

            int actualDamage = Mathf.Max(damage - defense, 1);
            currentHealth -= actualDamage;
            
            EventManager.TriggerEvent(EventNames.PlayerDamaged, actualDamage);

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public void Heal(int amount)
        {
            currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
            EventManager.TriggerEvent(EventNames.PlayerHealed, amount);
        }

        public void RestoreEnergy(int amount)
        {
            currentEnergy = Mathf.Min(currentEnergy + amount, maxEnergy);
            EventManager.TriggerEvent(EventNames.PlayerEnergyChanged, currentEnergy);
        }

        public void AddCredits(int amount)
        {
            credits += amount;
            EventManager.TriggerEvent(EventNames.CreditsChanged, credits);
        }

        private void Die()
        {
            isDead = true;
            currentHealth = 0;
            EventManager.TriggerEvent(EventNames.PlayerDied);
            GameManager.Instance.GameOver();
        }

        public bool CanUseSkill(SkillData skill)
        {
            return skill.currentCooldown <= 0 && currentEnergy >= skill.energyCost;
        }

        public void ConsumeEnergy(int amount)
        {
            currentEnergy -= amount;
            EventManager.TriggerEvent(EventNames.PlayerEnergyChanged, currentEnergy);
        }

        public int GetTotalAttack()
        {
            int total = attackPower;
            if (currentWeapon != null) total += currentWeapon.attackBonus;
            if (currentAccessory != null) total += currentAccessory.attackBonus;
            return total;
        }

        public int GetTotalDefense()
        {
            int total = defense;
            if (currentArmor != null) total += currentArmor.defenseBonus;
            if (currentAccessory != null) total += currentAccessory.defenseBonus;
            return total;
        }
    }
}
