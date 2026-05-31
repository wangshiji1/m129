using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Generic;
using CyberpunkAction.Core;

namespace CyberpunkAction.Systems
{
    public class SaveSystem : MonoBehaviour
    {
        public static SaveSystem Instance { get; private set; }

        [Header("存档设置")]
        public string saveFileName = "cyberpunk_save";
        public int autoSaveInterval = 300;
        public int maxManualSaves = 5;

        [Header("当前状态")]
        public List<SaveSlot> saveSlots = new List<SaveSlot>();
        private float autoSaveTimer;

        private string SaveDirectory
        {
            get { return Path.Combine(Application.persistentDataPath, "Saves"); }
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeSaveDirectory();
                LoadAllSaveSlots();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            autoSaveTimer = autoSaveInterval;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.currentState == GameState.Playing)
            {
                autoSaveTimer -= Time.deltaTime;
                if (autoSaveTimer <= 0)
                {
                    AutoSave();
                    autoSaveTimer = autoSaveInterval;
                }
            }
        }

        private void InitializeSaveDirectory()
        {
            if (!Directory.Exists(SaveDirectory))
            {
                Directory.CreateDirectory(SaveDirectory);
            }
        }

        public void AutoSave()
        {
            SaveGame(0, true);
            Debug.Log("自动存档完成");
        }

        public void SaveOnLevelComplete()
        {
            if (GameManager.Instance == null) return;

            GameSaveData saveData = new GameSaveData
            {
                currentChapter = GameManager.Instance.currentChapter,
                currentLevel = GameManager.Instance.currentLevel,
                playerData = GetPlayerSaveData(),
                unlockedSkins = SkinSystem.Instance?.unlockedSkinIds ?? new List<string>(),
                unlockedWeapons = GetUnlockedWeapons(),
                saveTime = System.DateTime.Now,
                playTimeSeconds = (int)Time.realtimeSinceStartup
            };

            string filePath = Path.Combine(SaveDirectory, "autosave.sav");
            SaveFile(saveData, filePath);

            SaveSlot slot = saveSlots.Find(s => s.slotIndex == 0 && s.isAutoSave);
            if (slot == null)
            {
                slot = new SaveSlot { slotIndex = 0, isAutoSave = true };
                saveSlots.Add(slot);
            }
            slot.saveData = saveData;
            slot.lastSaved = saveData.saveTime;

            autoSaveTimer = autoSaveInterval;

            Debug.Log($"关卡完成存档: 章节{saveData.currentChapter}-关卡{saveData.currentLevel}");
        }

        public void SaveGame(int slotIndex, bool isAutoSave = false)
        {
            GameSaveData saveData = new GameSaveData
            {
                currentChapter = GameManager.Instance.currentChapter,
                currentLevel = GameManager.Instance.currentLevel,
                playerData = GetPlayerSaveData(),
                unlockedSkins = SkinSystem.Instance?.unlockedSkinIds ?? new List<string>(),
                unlockedWeapons = GetUnlockedWeapons(),
                saveTime = System.DateTime.Now,
                playTimeSeconds = (int)Time.realtimeSinceStartup
            };

            string fileName = isAutoSave ? "autosave" : $"save_{slotIndex}";
            string filePath = Path.Combine(SaveDirectory, $"{fileName}.sav");

            SaveFile(saveData, filePath);

            SaveSlot slot = saveSlots.Find(s => s.slotIndex == slotIndex && s.isAutoSave == isAutoSave);
            if (slot == null)
            {
                slot = new SaveSlot { slotIndex = slotIndex, isAutoSave = isAutoSave };
                saveSlots.Add(slot);
            }
            slot.saveData = saveData;
            slot.lastSaved = saveData.saveTime;
        }

        public bool LoadGame(int slotIndex, bool isAutoSave = false)
        {
            string fileName = isAutoSave ? "autosave" : $"save_{slotIndex}";
            string filePath = Path.Combine(SaveDirectory, $"{fileName}.sav");

            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"存档文件不存在: {filePath}");
                return false;
            }

            GameSaveData saveData = LoadFile(filePath);
            if (saveData == null)
            {
                Debug.LogError("存档加载失败");
                return false;
            }

            ApplySaveData(saveData);
            return true;
        }

        public bool HasAutoSave()
        {
            string filePath = Path.Combine(SaveDirectory, "autosave.sav");
            return File.Exists(filePath);
        }

        public bool HasManualSave(int slotIndex)
        {
            string filePath = Path.Combine(SaveDirectory, $"save_{slotIndex}.sav");
            return File.Exists(filePath);
        }

        public void DeleteSave(int slotIndex, bool isAutoSave = false)
        {
            string fileName = isAutoSave ? "autosave" : $"save_{slotIndex}";
            string filePath = Path.Combine(SaveDirectory, $"{fileName}.sav");

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                saveSlots.RemoveAll(s => s.slotIndex == slotIndex && s.isAutoSave == isAutoSave);
            }
        }

        private void SaveFile(GameSaveData data, string filePath)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                formatter.Serialize(stream, data);
            }
        }

        private GameSaveData LoadFile(string filePath)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream stream = new FileStream(filePath, FileMode.Open))
            {
                return formatter.Deserialize(stream) as GameSaveData;
            }
        }

        private void LoadAllSaveSlots()
        {
            saveSlots.Clear();

            if (HasAutoSave())
            {
                string filePath = Path.Combine(SaveDirectory, "autosave.sav");
                GameSaveData data = LoadFile(filePath);
                if (data != null)
                {
                    saveSlots.Add(new SaveSlot
                    {
                        slotIndex = 0,
                        isAutoSave = true,
                        saveData = data,
                        lastSaved = data.saveTime
                    });
                }
            }

            for (int i = 1; i <= maxManualSaves; i++)
            {
                if (HasManualSave(i))
                {
                    string filePath = Path.Combine(SaveDirectory, $"save_{i}.sav");
                    GameSaveData data = LoadFile(filePath);
                    if (data != null)
                    {
                        saveSlots.Add(new SaveSlot
                        {
                            slotIndex = i,
                            isAutoSave = false,
                            saveData = data,
                            lastSaved = data.saveTime
                        });
                    }
                }
            }
        }

        private PlayerData GetPlayerSaveData()
        {
            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats == null)
            {
                return new PlayerData();
            }

            return new PlayerData
            {
                maxHealth = playerStats.maxHealth,
                currentHealth = playerStats.currentHealth,
                maxEnergy = playerStats.maxEnergy,
                currentEnergy = playerStats.currentEnergy,
                attackPower = playerStats.attackPower,
                defense = playerStats.defense,
                moveSpeed = playerStats.moveSpeed,
                skillPoints = 0,
                credits = playerStats.credits,
                meleeSkill = playerStats.meleeSkill,
                rangedSkill = playerStats.rangedSkill,
                dodgeSkill = playerStats.dodgeSkill,
                ultimateSkill = playerStats.ultimateSkill,
                weapon = EquipmentSystem.Instance?.currentWeapon,
                armor = EquipmentSystem.Instance?.currentArmor,
                accessory = EquipmentSystem.Instance?.currentAccessory
            };
        }

        private List<string> GetUnlockedWeapons()
        {
            List<string> weapons = new List<string>();
            if (EquipmentSystem.Instance != null)
            {
                foreach (var equip in EquipmentSystem.Instance.ownedEquipment)
                {
                    weapons.Add(equip.id);
                }
            }
            return weapons;
        }

        private void ApplySaveData(GameSaveData saveData)
        {
            GameManager.Instance.currentChapter = saveData.currentChapter;
            GameManager.Instance.currentLevel = saveData.currentLevel;

            GameManager.Instance.LoadLevel(saveData.currentChapter, saveData.currentLevel);

            StartCoroutine(ApplyPlayerDataAfterLoad(saveData.playerData));

            if (SkinSystem.Instance != null)
            {
                SkinSystem.Instance.unlockedSkinIds = saveData.unlockedSkins;
            }
        }

        private System.Collections.IEnumerator ApplyPlayerDataAfterLoad(PlayerData playerData)
        {
            yield return new WaitForEndOfFrame();

            Player.PlayerStats playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats != null)
            {
                playerStats.maxHealth = playerData.maxHealth;
                playerStats.currentHealth = playerData.currentHealth;
                playerStats.maxEnergy = playerData.maxEnergy;
                playerStats.currentEnergy = playerData.currentEnergy;
                playerStats.attackPower = playerData.attackPower;
                playerStats.defense = playerData.defense;
                playerStats.moveSpeed = playerData.moveSpeed;
                playerStats.credits = playerData.credits;

                if (playerData.meleeSkill != null) playerStats.meleeSkill = playerData.meleeSkill;
                if (playerData.rangedSkill != null) playerStats.rangedSkill = playerData.rangedSkill;
                if (playerData.dodgeSkill != null) playerStats.dodgeSkill = playerData.dodgeSkill;
                if (playerData.ultimateSkill != null) playerStats.ultimateSkill = playerData.ultimateSkill;
            }
        }

        public SaveSlot GetSaveSlot(int slotIndex, bool isAutoSave)
        {
            return saveSlots.Find(s => s.slotIndex == slotIndex && s.isAutoSave == isAutoSave);
        }
    }

    [System.Serializable]
    public class SaveSlot
    {
        public int slotIndex;
        public bool isAutoSave;
        public GameSaveData saveData;
        public System.DateTime lastSaved;
    }
}
