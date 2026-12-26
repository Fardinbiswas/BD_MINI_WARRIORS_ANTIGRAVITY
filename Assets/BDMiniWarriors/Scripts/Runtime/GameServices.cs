using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Audio;
using BDMiniWarriors.Domain.Localization;
using BDMiniWarriors.Domain.Progression;
using BDMiniWarriors.Domain.SaveSystem;

namespace BDMiniWarriors.Runtime
{
    /// <summary>Localized string lookup backed by LocalizationCatalog (Bangla + English, fully offline).</summary>
    public sealed class LocalizationService
    {
        public GameLanguage CurrentLanguage { get; private set; }
        public event Action<GameLanguage> OnLanguageChanged;

        public LocalizationService(GameLanguage initial)
        {
            CurrentLanguage = initial;
        }

        public void SetLanguage(GameLanguage language)
        {
            if (CurrentLanguage == language) return;
            CurrentLanguage = language;
            if (OnLanguageChanged != null) OnLanguageChanged(language);
        }

        public string Get(string key)
        {
            return LocalizationCatalog.Get(key, CurrentLanguage);
        }

        public string Format(string key, object arg0)
        {
            string pattern = Get(key);
            try { return string.Format(pattern, arg0); }
            catch { return pattern; }
        }
    }

    /// <summary>Safe local profile persistence wrapping AtomicJsonSaveStore.</summary>
    public sealed class SaveService
    {
        private readonly AtomicJsonSaveStore _store;
        public PlayerProfileData Profile { get; private set; }
        public bool RecoveredFromBackup { get; private set; }
        public string LastStatus { get; private set; }

        public SaveService(string saveDirectory)
        {
            string path = System.IO.Path.Combine(saveDirectory, "bdmw_profile_v1.json");
            _store = new AtomicJsonSaveStore(path);
            SaveLoadResult res = _store.Load();
            Profile = res.Profile;
            RecoveredFromBackup = res.RecoveredFromBackup;
            LastStatus = res.StatusMessage;
        }

        public void SaveProfile()
        {
            if (Profile == null) return;
            try
            {
                _store.Save(Profile);
                LastStatus = "Saved profile.";
            }
            catch (Exception ex)
            {
                LastStatus = "Save error: " + ex.Message;
                Debug.LogWarning("[BDMW SaveService] " + LastStatus);
            }
        }
    }

    /// <summary>Offline bundled audio controller with separate Music, SFX, Voice, and Ambience channels.</summary>
    public sealed class AudioService : MonoBehaviour
    {
        public AudioSettingsState Settings = new AudioSettingsState();
        public AudioMixer MasterMixer;

        private AudioSource _musicSource;
        private AudioSource _ambienceSource;
        private AudioSource _sfxSource;
        private AudioSource _voiceSource;

        private readonly Dictionary<VoiceLineId, float> _voiceCooldowns = new Dictionary<VoiceLineId, float>();
        private readonly Dictionary<string, AudioClip> _clipCache = new Dictionary<string, AudioClip>();

        public event Action<string> OnVoiceSubtitle;

        private void Awake()
        {
            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;

            _ambienceSource = gameObject.AddComponent<AudioSource>();
            _ambienceSource.loop = true;
            _ambienceSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;

            _voiceSource = gameObject.AddComponent<AudioSource>();
            _voiceSource.loop = false;
            _voiceSource.playOnAwake = false;

            ApplyVolumes();
        }

        public void ApplyFromProfile(PlayerProfileData profile)
        {
            if (profile == null) return;
            Settings.VoiceLanguage = profile.VoiceLanguage;
            Settings.VoiceEnabled = profile.VoiceEnabled;
            Settings.Muted = profile.Muted;
            Settings.MusicVolume = profile.MusicVolume;
            Settings.SfxVolume = profile.SfxVolume;
            Settings.VoiceVolume = profile.VoiceVolume;
            Settings.AmbienceVolume = profile.AmbienceVolume;
            ApplyVolumes();
        }

        public void ApplyVolumes()
        {
            float musicGain = Settings.EffectiveGain(AudioMixerGroupId.Music);
            float sfxGain = Settings.EffectiveGain(AudioMixerGroupId.SFX);
            float voiceGain = Settings.EffectiveGain(AudioMixerGroupId.Voice);
            float ambGain = Settings.EffectiveGain(AudioMixerGroupId.Ambience);

            if (_musicSource != null) _musicSource.volume = musicGain;
            if (_sfxSource != null) _sfxSource.volume = sfxGain;
            if (_voiceSource != null) _voiceSource.volume = voiceGain;
            if (_ambienceSource != null) _ambienceSource.volume = ambGain;

            if (MasterMixer != null)
            {
                MasterMixer.SetFloat("MusicVolumeDb", LinearToDb(musicGain));
                MasterMixer.SetFloat("SfxVolumeDb", LinearToDb(sfxGain));
                MasterMixer.SetFloat("VoiceVolumeDb", LinearToDb(voiceGain));
                MasterMixer.SetFloat("AmbienceVolumeDb", LinearToDb(ambGain));
            }
        }

        public void PlaySfx(string resourceKey, float pitchJitter)
        {
            float gain = Settings.EffectiveGain(AudioMixerGroupId.SFX);
            if (gain <= 0.001f || string.IsNullOrEmpty(resourceKey)) return;

            AudioClip clip = LoadClipCached("Audio/SFX/" + resourceKey);
            if (clip == null) return;
            _sfxSource.pitch = pitchJitter > 0f ? UnityEngine.Random.Range(1f - pitchJitter, 1f + pitchJitter) : 1f;
            _sfxSource.PlayOneShot(clip, gain);
        }

        public void PlayMusic(string resourceKey)
        {
            if (string.IsNullOrEmpty(resourceKey)) return;
            AudioClip clip = LoadClipCached("Audio/Music/" + resourceKey);
            if (clip == null || _musicSource.clip == clip) return;
            _musicSource.clip = clip;
            _musicSource.volume = Settings.EffectiveGain(AudioMixerGroupId.Music);
            _musicSource.Play();
        }

        public void PlayAmbience(string resourceKey)
        {
            if (string.IsNullOrEmpty(resourceKey))
            {
                if (_ambienceSource != null) _ambienceSource.Stop();
                return;
            }
            AudioClip clip = LoadClipCached("Audio/Ambience/" + resourceKey);
            if (clip == null)
            {
                _ambienceSource.Stop();
                return;
            }
            if (_ambienceSource.clip == clip && _ambienceSource.isPlaying) return;
            _ambienceSource.clip = clip;
            _ambienceSource.volume = Settings.EffectiveGain(AudioMixerGroupId.Ambience);
            _ambienceSource.Play();
        }

        public void PlayVoice(VoiceLineId lineId, LocalizationService loc)
        {
            VoiceLineSpec spec = VoiceLineCatalog.GetById(lineId);
            float now = Time.unscaledTime;
            float nextAllowed;
            if (_voiceCooldowns.TryGetValue(lineId, out nextAllowed) && now < nextAllowed) return;
            _voiceCooldowns[lineId] = now + spec.CooldownSeconds;

            string subtitle = loc != null ? loc.Get(spec.SubtitleLocalizationKey) : spec.SubtitleLocalizationKey;
            if (OnVoiceSubtitle != null) OnVoiceSubtitle(subtitle);

            float gain = Settings.EffectiveGain(AudioMixerGroupId.Voice);
            if (gain <= 0.001f) return;

            string key = Settings.VoiceLanguage == GameLanguage.Bangla ? spec.BanglaResourceKey : spec.EnglishResourceKey;
            AudioClip clip = LoadClipCached(key);
            if (clip != null)
            {
                _voiceSource.Stop();
                _voiceSource.clip = clip;
                _voiceSource.volume = gain;
                _voiceSource.Play();
            }
        }

        private AudioClip LoadClipCached(string path)
        {
            AudioClip cached;
            if (_clipCache.TryGetValue(path, out cached)) return cached;
            AudioClip loaded = Resources.Load<AudioClip>(path);
            _clipCache[path] = loaded;
            return loaded;
        }

        private static float LinearToDb(float linear)
        {
            if (linear <= 0.0001f) return -80f;
            return Mathf.Log10(Mathf.Clamp01(linear)) * 20f;
        }
    }

    /// <summary>Centralized scene names matching Build Settings order.</summary>
    public static class SceneNames
    {
        public const string Boot = "Boot";
        public const string MainMenu = "MainMenu";
        public const string CharacterSelect = "CharacterSelect";
        public const string LanLobby = "LanLobby";
        public const string Gameplay = "Gameplay";
        public const string Results = "Results";
        public const string Training = "Training";

        public static void Load(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return;
            SceneManager.LoadScene(sceneName);
        }
    }
}
