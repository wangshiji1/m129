using UnityEngine;
using UnityEngine.UI;
using CyberpunkAction.Core;
using CyberpunkAction.Systems;

namespace CyberpunkAction.UI
{
    public class MainMenu : MonoBehaviour
    {
        [Header("菜单面板")]
        public GameObject mainMenuPanel;
        public GameObject newGamePanel;
        public GameObject loadGamePanel;
        public GameObject settingsPanel;
        public GameObject creditsPanel;

        [Header("按钮")]
        public Button newGameButton;
        public Button continueButton;
        public Button loadGameButton;
        public Button settingsButton;
        public Button creditsButton;
        public Button quitButton;

        [Header("设置")]
        public Slider musicSlider;
        public Slider sfxSlider;
        public Toggle fullscreenToggle;
        public Dropdown resolutionDropdown;

        [Header("存档槽位")]
        public GameObject[] saveSlotButtons;
        public Text[] saveSlotInfo;

        private void Start()
        {
            InitializeButtons();
            InitializeSettings();
            UpdateSaveSlots();
            ShowMainMenu();
        }

        private void InitializeButtons()
        {
            if (newGameButton != null) newGameButton.onClick.AddListener(OnNewGame);
            if (continueButton != null) continueButton.onClick.AddListener(OnContinue);
            if (loadGameButton != null) loadGameButton.onClick.AddListener(OnLoadGame);
            if (settingsButton != null) settingsButton.onClick.AddListener(OnSettings);
            if (creditsButton != null) creditsButton.onClick.AddListener(OnCredits);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuit);

            continueButton.interactable = SaveSystem.Instance?.HasAutoSave() ?? false;
        }

        private void InitializeSettings()
        {
            if (musicSlider != null)
            {
                musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
                musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }

            if (sfxSlider != null)
            {
                sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
                sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            }

            if (fullscreenToggle != null)
            {
                fullscreenToggle.isOn = Screen.fullScreen;
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
            }
        }

        private void UpdateSaveSlots()
        {
            if (SaveSystem.Instance == null) return;

            for (int i = 0; i < saveSlotButtons.Length; i++)
            {
                int slotIndex = i + 1;
                bool hasSave = SaveSystem.Instance.HasManualSave(slotIndex);
                saveSlotButtons[i].SetActive(hasSave);

                if (hasSave && saveSlotInfo[i] != null)
                {
                    SaveSlot slot = SaveSystem.Instance.GetSaveSlot(slotIndex, false);
                    if (slot != null)
                    {
                        saveSlotInfo[i].text = $"章节 {slot.saveData.currentChapter} - 关卡 {slot.saveData.currentLevel}\n" +
                            $"保存时间: {slot.lastSaved:yyyy/MM/dd HH:mm}";
                    }
                }
            }
        }

        public void ShowMainMenu()
        {
            HideAllPanels();
            mainMenuPanel?.SetActive(true);
        }

        public void ShowNewGamePanel()
        {
            HideAllPanels();
            newGamePanel?.SetActive(true);
        }

        public void ShowLoadGamePanel()
        {
            UpdateSaveSlots();
            HideAllPanels();
            loadGamePanel?.SetActive(true);
        }

        public void ShowSettingsPanel()
        {
            HideAllPanels();
            settingsPanel?.SetActive(true);
        }

        public void ShowCreditsPanel()
        {
            HideAllPanels();
            creditsPanel?.SetActive(true);
        }

        private void HideAllPanels()
        {
            mainMenuPanel?.SetActive(false);
            newGamePanel?.SetActive(false);
            loadGamePanel?.SetActive(false);
            settingsPanel?.SetActive(false);
            creditsPanel?.SetActive(false);
        }

        private void OnNewGame()
        {
            GameManager.Instance?.StartNewGame();
        }

        private void OnContinue()
        {
            SaveSystem.Instance?.LoadGame(0, true);
        }

        private void OnLoadGame()
        {
            ShowLoadGamePanel();
        }

        public void OnLoadSaveSlot(int slotIndex)
        {
            SaveSystem.Instance?.LoadGame(slotIndex, false);
        }

        private void OnSettings()
        {
            ShowSettingsPanel();
        }

        private void OnCredits()
        {
            ShowCreditsPanel();
        }

        private void OnQuit()
        {
            Application.Quit();
        }

        private void OnMusicVolumeChanged(float value)
        {
            PlayerPrefs.SetFloat("MusicVolume", value);
            AudioManager.Instance?.SetMusicVolume(value);
        }

        private void OnSFXVolumeChanged(float value)
        {
            PlayerPrefs.SetFloat("SFXVolume", value);
            AudioManager.Instance?.SetSFXVolume(value);
        }

        private void OnFullscreenChanged(bool isFullscreen)
        {
            Screen.fullScreen = isFullscreen;
        }

        public void OnBackToMainMenu()
        {
            ShowMainMenu();
        }
    }
}
