using UnityEngine;
using UnityEngine.SceneManagement;
using CyberpunkAction.Systems;
using CyberpunkAction.Effects;
using CyberpunkAction.Networking;
using CyberpunkAction.Collectibles;

namespace CyberpunkAction.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("游戏状态")]
        public GameState currentState;
        public int currentChapter = 1;
        public int currentLevel = 1;

        [Header("全局设置")]
        public float gameTimeScale = 1f;
        public bool isPaused = false;

        public delegate void GameStateChanged(GameState newState);
        public event GameStateChanged OnGameStateChanged;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeGame();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeGame()
        {
            InitializeSystems();
            ChangeState(GameState.MainMenu);
        }

        private void InitializeSystems()
        {
            if (SaveSystem.Instance == null)
            {
                GameObject saveSystemObj = new GameObject("SaveSystem");
                saveSystemObj.AddComponent<SaveSystem>();
                DontDestroyOnLoad(saveSystemObj);
            }

            if (AchievementSystem.Instance == null)
            {
                GameObject achievementObj = new GameObject("AchievementSystem");
                achievementObj.AddComponent<AchievementSystem>();
                DontDestroyOnLoad(achievementObj);
            }

            if (AudioManager.Instance == null)
            {
                GameObject audioObj = new GameObject("AudioManager");
                audioObj.AddComponent<AudioManager>();
                DontDestroyOnLoad(audioObj);
            }

            if (EquipmentSystem.Instance == null)
            {
                GameObject equipmentObj = new GameObject("EquipmentSystem");
                equipmentObj.AddComponent<EquipmentSystem>();
                DontDestroyOnLoad(equipmentObj);
            }

            if (WeaponSkinSystem.Instance == null)
            {
                GameObject skinObj = new GameObject("WeaponSkinSystem");
                skinObj.AddComponent<WeaponSkinSystem>();
                DontDestroyOnLoad(skinObj);
            }

            if (EffectManager.Instance == null)
            {
                GameObject effectObj = new GameObject("EffectManager");
                effectObj.AddComponent<EffectManager>();
                DontDestroyOnLoad(effectObj);
            }

            if (CollectibleManager.Instance == null)
            {
                GameObject collectibleObj = new GameObject("CollectibleManager");
                collectibleObj.AddComponent<CollectibleManager>();
                DontDestroyOnLoad(collectibleObj);
            }

            if (NetworkManager.Instance == null)
            {
                GameObject networkObj = new GameObject("NetworkManager");
                networkObj.AddComponent<NetworkManager>();
                DontDestroyOnLoad(networkObj);
            }

            if (Camera.main != null && Camera.main.GetComponent<CameraShake>() == null)
            {
                Camera.main.gameObject.AddComponent<CameraShake>();
            }

            if (SlowMotionEffect.Instance == null)
            {
                GameObject slowMoObj = new GameObject("SlowMotionEffect");
                slowMoObj.AddComponent<SlowMotionEffect>();
                DontDestroyOnLoad(slowMoObj);
            }

            if (HitStopEffect.Instance == null)
            {
                GameObject hitStopObj = new GameObject("HitStopEffect");
                hitStopObj.AddComponent<HitStopEffect>();
                DontDestroyOnLoad(hitStopObj);
            }
        }

        public void ChangeState(GameState newState)
        {
            currentState = newState;
            OnGameStateChanged?.Invoke(newState);

            switch (newState)
            {
                case GameState.MainMenu:
                    Time.timeScale = 1f;
                    break;
                case GameState.Playing:
                    Time.timeScale = gameTimeScale;
                    isPaused = false;
                    break;
                case GameState.Paused:
                    Time.timeScale = 0f;
                    isPaused = true;
                    break;
                case GameState.GameOver:
                    Time.timeScale = 0.5f;
                    break;
                case GameState.LevelComplete:
                    Time.timeScale = 1f;
                    SaveSystem.Instance?.SaveOnLevelComplete();
                    break;
            }
        }

        public void StartNewGame()
        {
            currentChapter = 1;
            currentLevel = 1;
            LoadLevel(currentChapter, currentLevel);
        }

        public void LoadLevel(int chapter, int level)
        {
            currentChapter = chapter;
            currentLevel = level;
            string sceneName = $"Chapter_{chapter}_Level_{level}";
            SceneManager.LoadScene(sceneName);
            ChangeState(GameState.Playing);
        }

        public void NextLevel()
        {
            currentLevel++;
            if (currentLevel > 3)
            {
                currentLevel = 1;
                currentChapter++;
            }
            
            if (currentChapter > 5)
            {
                ChangeState(GameState.GameComplete);
            }
            else
            {
                LoadLevel(currentChapter, currentLevel);
            }
        }

        public void PauseGame()
        {
            if (currentState == GameState.Playing)
            {
                ChangeState(GameState.Paused);
            }
        }

        public void ResumeGame()
        {
            if (currentState == GameState.Paused)
            {
                ChangeState(GameState.Playing);
            }
        }

        public void GameOver()
        {
            ChangeState(GameState.GameOver);
        }

        public void ReturnToMainMenu()
        {
            SceneManager.LoadScene("MainMenu");
            ChangeState(GameState.MainMenu);
        }
    }

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver,
        LevelComplete,
        GameComplete
    }
}
