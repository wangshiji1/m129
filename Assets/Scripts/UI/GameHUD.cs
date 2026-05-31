using UnityEngine;
using UnityEngine.UI;
using CyberpunkAction.Core;
using CyberpunkAction.Systems;

namespace CyberpunkAction.UI
{
    public class GameHUD : MonoBehaviour
    {
        [Header("生命值")]
        public Slider healthSlider;
        public Text healthText;
        public Image healthFillImage;

        [Header("能量值")]
        public Slider energySlider;
        public Text energyText;
        public Image energyFillImage;

        [Header("技能冷却")]
        public Image[] skillCooldownImages;
        public Text[] skillCooldownTexts;

        [Header("游戏信息")]
        public Text chapterLevelText;
        public Text creditsText;
        public Text enemiesText;

        [Header("面板")]
        public GameObject pausePanel;
        public GameObject gameOverPanel;
        public GameObject levelCompletePanel;
        public GameObject equipmentPanel;
        public GameObject skinPanel;

        [Header("按钮")]
        public Button pauseButton;
        public Button equipmentButton;
        public Button skinButton;
        public Button saveButton;

        private Player.PlayerStats playerStats;

        private void Start()
        {
            InitializeHUD();
            SubscribeEvents();
        }

        private void InitializeHUD()
        {
            playerStats = FindObjectOfType<Player.PlayerStats>();

            UpdateHealthBar();
            UpdateEnergyBar();
            UpdateCredits();
            UpdateLevelInfo();
            UpdateEnemies();

            if (pauseButton != null) pauseButton.onClick.AddListener(OnPause);
            if (equipmentButton != null) equipmentButton.onClick.AddListener(OnOpenEquipment);
            if (skinButton != null) skinButton.onClick.AddListener(OnOpenSkin);
            if (saveButton != null) saveButton.onClick.AddListener(OnManualSave);

            HideAllPanels();
        }

        private void SubscribeEvents()
        {
            EventManager.Subscribe<int>(EventNames.PlayerDamaged, OnPlayerDamaged);
            EventManager.Subscribe<int>(EventNames.PlayerHealed, OnPlayerHealed);
            EventManager.Subscribe<int>(EventNames.PlayerEnergyChanged, OnEnergyChanged);
            EventManager.Subscribe<int>(EventNames.CreditsChanged, OnCreditsChanged);
            EventManager.Subscribe<string>(EventNames.SkillUsed, OnSkillUsed);
            EventManager.Subscribe(EventNames.PlayerDied, OnPlayerDied);
            EventManager.Subscribe(EventNames.LevelCompleted, OnLevelCompleted);
        }

        private void Update()
        {
            UpdateSkillCooldowns();
        }

        public void UpdateHealthBar()
        {
            if (playerStats == null) playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats == null) return;

            if (healthSlider != null)
            {
                healthSlider.maxValue = playerStats.maxHealth;
                healthSlider.value = playerStats.currentHealth;
            }

            if (healthText != null)
            {
                healthText.text = $"{playerStats.currentHealth}/{playerStats.maxHealth}";
            }

            float healthPercent = (float)playerStats.currentHealth / playerStats.maxHealth;
            if (healthFillImage != null)
            {
                healthFillImage.color = Color.Lerp(Color.red, Color.green, healthPercent);
            }
        }

        public void UpdateEnergyBar()
        {
            if (playerStats == null) playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats == null) return;

            if (energySlider != null)
            {
                energySlider.maxValue = playerStats.maxEnergy;
                energySlider.value = playerStats.currentEnergy;
            }

            if (energyText != null)
            {
                energyText.text = $"{Mathf.FloorToInt(playerStats.currentEnergy)}/{playerStats.maxEnergy}";
            }
        }

        private void UpdateSkillCooldowns()
        {
            if (playerStats == null) return;

            UpdateSkillCooldown(0, playerStats.meleeSkill);
            UpdateSkillCooldown(1, playerStats.rangedSkill);
            UpdateSkillCooldown(2, playerStats.dodgeSkill);
            UpdateSkillCooldown(3, playerStats.ultimateSkill);
        }

        private void UpdateSkillCooldown(int index, SkillData skill)
        {
            if (skill == null || skillCooldownImages.Length <= index) return;

            float cooldownPercent = skill.currentCooldown > 0 ? skill.currentCooldown / skill.cooldown : 0;
            
            if (skillCooldownImages[index] != null)
            {
                skillCooldownImages[index].fillAmount = cooldownPercent;
                skillCooldownImages[index].gameObject.SetActive(skill.currentCooldown > 0);
            }

            if (skillCooldownTexts.Length > index && skillCooldownTexts[index] != null)
            {
                skillCooldownTexts[index].text = skill.currentCooldown > 0 ? 
                    Mathf.Ceil(skill.currentCooldown).ToString() : "";
            }
        }

        public void UpdateCredits()
        {
            if (playerStats == null) playerStats = FindObjectOfType<Player.PlayerStats>();
            if (playerStats == null) return;

            if (creditsText != null)
            {
                creditsText.text = $"$ {playerStats.credits:N0}";
            }
        }

        public void UpdateLevelInfo()
        {
            if (chapterLevelText != null && LevelManager.Instance != null)
            {
                chapterLevelText.text = $"章节 {LevelManager.Instance.chapterNumber} - 关卡 {LevelManager.Instance.levelNumber}";
            }
        }

        public void UpdateEnemies()
        {
            if (enemiesText != null && LevelManager.Instance != null)
            {
                enemiesText.text = $"敌人: {LevelManager.Instance.enemiesKilled}/{LevelManager.Instance.totalEnemies}";
            }
        }

        private void OnPlayerDamaged(int damage)
        {
            UpdateHealthBar();
        }

        private void OnPlayerHealed(int amount)
        {
            UpdateHealthBar();
        }

        private void OnEnergyChanged(int energy)
        {
            UpdateEnergyBar();
        }

        private void OnCreditsChanged(int credits)
        {
            UpdateCredits();
        }

        private void OnSkillUsed(string skillType)
        {
        }

        private void OnPlayerDied()
        {
            ShowGameOverPanel();
        }

        private void OnLevelCompleted()
        {
            ShowLevelCompletePanel();
        }

        private void HideAllPanels()
        {
            pausePanel?.SetActive(false);
            gameOverPanel?.SetActive(false);
            levelCompletePanel?.SetActive(false);
            equipmentPanel?.SetActive(false);
            skinPanel?.SetActive(false);
        }

        public void ShowPausePanel()
        {
            HideAllPanels();
            pausePanel?.SetActive(true);
            GameManager.Instance?.PauseGame();
        }

        public void ShowGameOverPanel()
        {
            HideAllPanels();
            gameOverPanel?.SetActive(true);
        }

        public void ShowLevelCompletePanel()
        {
            HideAllPanels();
            levelCompletePanel?.SetActive(true);
        }

        public void ShowEquipmentPanel()
        {
            HideAllPanels();
            equipmentPanel?.SetActive(true);
        }

        public void ShowSkinPanel()
        {
            HideAllPanels();
            skinPanel?.SetActive(true);
        }

        private void OnPause()
        {
            if (GameManager.Instance.currentState == GameState.Playing)
            {
                ShowPausePanel();
            }
            else if (GameManager.Instance.currentState == GameState.Paused)
            {
                OnResume();
            }
        }

        public void OnResume()
        {
            HideAllPanels();
            GameManager.Instance?.ResumeGame();
        }

        public void OnRetry()
        {
            HideAllPanels();
            LevelManager.Instance?.RespawnPlayer();
            GameManager.Instance?.ChangeState(GameState.Playing);
        }

        public void OnNextLevel()
        {
            HideAllPanels();
            GameManager.Instance?.NextLevel();
        }

        public void OnReturnToMenu()
        {
            HideAllPanels();
            GameManager.Instance?.ReturnToMainMenu();
        }

        private void OnOpenEquipment()
        {
            ShowEquipmentPanel();
            GameManager.Instance?.PauseGame();
        }

        private void OnOpenSkin()
        {
            ShowSkinPanel();
            GameManager.Instance?.PauseGame();
        }

        private void OnManualSave()
        {
            SaveSystem.Instance?.SaveGame(1, false);
        }

        private void OnDestroy()
        {
            EventManager.Unsubscribe<int>(EventNames.PlayerDamaged, OnPlayerDamaged);
            EventManager.Unsubscribe<int>(EventNames.PlayerHealed, OnPlayerHealed);
            EventManager.Unsubscribe<int>(EventNames.PlayerEnergyChanged, OnEnergyChanged);
            EventManager.Unsubscribe<int>(EventNames.CreditsChanged, OnCreditsChanged);
            EventManager.Unsubscribe<string>(EventNames.SkillUsed, OnSkillUsed);
            EventManager.Unsubscribe(EventNames.PlayerDied, OnPlayerDied);
            EventManager.Unsubscribe(EventNames.LevelCompleted, OnLevelCompleted);
        }
    }
}
