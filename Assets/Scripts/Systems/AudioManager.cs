using UnityEngine;
using System.Collections.Generic;
using CyberpunkAction.Core;

namespace CyberpunkAction.Systems
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("音频源")]
        public AudioSource musicSource;
        public AudioSource sfxSource;
        public AudioSource ambientSource;

        [Header("音量设置")]
        [Range(0f, 1f)] public float musicVolume = 0.7f;
        [Range(0f, 1f)] public float sfxVolume = 1f;
        [Range(0f, 1f)] public float ambientVolume = 0.5f;

        [Header("BGM列表")]
        public List<BGMTrack> bgmTracks = new List<BGMTrack>();
        private BGMTrack currentBGM;

        [Header("SFX列表")]
        public List<SFXClip> sfxClips = new List<SFXClip>();
        private Dictionary<string, AudioClip> sfxDictionary = new Dictionary<string, AudioClip>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeAudio();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            GameManager.Instance.OnGameStateChanged += OnGameStateChanged;
        }

        private void InitializeAudio()
        {
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }

            if (ambientSource == null)
            {
                ambientSource = gameObject.AddComponent<AudioSource>();
                ambientSource.loop = true;
                ambientSource.playOnAwake = false;
            }

            foreach (var sfx in sfxClips)
            {
                if (!sfxDictionary.ContainsKey(sfx.id) && sfx.clip != null)
                {
                    sfxDictionary.Add(sfx.id, sfx.clip);
                }
            }

            UpdateVolume();
        }

        private void OnGameStateChanged(GameState newState)
        {
            switch (newState)
            {
                case GameState.MainMenu:
                    PlayBGM("MainMenu");
                    break;
                case GameState.Playing:
                    PlayLevelBGM();
                    break;
                case GameState.Paused:
                    musicSource.Pause();
                    break;
                case GameState.GameOver:
                    PlayBGM("GameOver");
                    break;
                case GameState.LevelComplete:
                    PlayBGM("LevelComplete");
                    break;
            }
        }

        private void PlayLevelBGM()
        {
            if (LevelManager.Instance != null)
            {
                if (LevelManager.Instance.isBossLevel)
                {
                    PlayBGM("BossBattle");
                }
                else
                {
                    string bgmName = $"Chapter_{LevelManager.Instance.chapterNumber}";
                    if (!PlayBGM(bgmName))
                    {
                        PlayBGM("Gameplay");
                    }
                }
            }
            else
            {
                PlayBGM("Gameplay");
            }
        }

        public bool PlayBGM(string trackId)
        {
            BGMTrack track = bgmTracks.Find(t => t.id == trackId);
            if (track != null && track.clip != null)
            {
                if (currentBGM == null || currentBGM.id != trackId)
                {
                    StartCoroutine(FadeInBGM(track.clip, 1f));
                    currentBGM = track;
                }
                return true;
            }
            return false;
        }

        private System.Collections.IEnumerator FadeInBGM(AudioClip clip, float fadeTime)
        {
            if (musicSource.isPlaying)
            {
                float startVolume = musicSource.volume;
                for (float t = 0; t < fadeTime; t += Time.deltaTime)
                {
                    musicSource.volume = startVolume * (1 - t / fadeTime);
                    yield return null;
                }
            }

            musicSource.clip = clip;
            musicSource.Play();

            for (float t = 0; t < fadeTime; t += Time.deltaTime)
            {
                musicSource.volume = musicVolume * (t / fadeTime);
                yield return null;
            }

            musicSource.volume = musicVolume;
        }

        public void StopBGM()
        {
            musicSource.Stop();
            currentBGM = null;
        }

        public void PlaySFX(string sfxId)
        {
            if (sfxDictionary.TryGetValue(sfxId, out AudioClip clip))
            {
                sfxSource.PlayOneShot(clip, sfxVolume);
            }
        }

        public void PlaySFXAtPosition(string sfxId, Vector3 position)
        {
            if (sfxDictionary.TryGetValue(sfxId, out AudioClip clip))
            {
                AudioSource.PlayClipAtPoint(clip, position, sfxVolume);
            }
        }

        public void PlaySoundEffect(AudioClip clip, float volume = 1f)
        {
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip, volume * sfxVolume);
            }
        }

        public void PlayAmbient(AudioClip clip)
        {
            if (clip != null)
            {
                ambientSource.clip = clip;
                ambientSource.volume = ambientVolume;
                ambientSource.Play();
            }
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            musicSource.volume = musicVolume;
        }

        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
        }

        public void SetAmbientVolume(float volume)
        {
            ambientVolume = Mathf.Clamp01(volume);
            ambientSource.volume = ambientVolume;
        }

        private void UpdateVolume()
        {
            musicSource.volume = musicVolume;
            ambientSource.volume = ambientVolume;
        }

        public void PauseAll()
        {
            musicSource.Pause();
            sfxSource.Pause();
            ambientSource.Pause();
        }

        public void ResumeAll()
        {
            musicSource.UnPause();
            sfxSource.UnPause();
            ambientSource.UnPause();
        }

        private void OnDestroy()
        {
            if (Instance == this && GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;
            }
        }
    }

    [System.Serializable]
    public class BGMTrack
    {
        public string id;
        public string trackName;
        public AudioClip clip;
    }

    [System.Serializable]
    public class SFXClip
    {
        public string id;
        public string clipName;
        public AudioClip clip;
    }
}
