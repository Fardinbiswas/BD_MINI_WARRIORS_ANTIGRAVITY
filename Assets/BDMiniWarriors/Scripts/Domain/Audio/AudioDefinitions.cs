using BDMiniWarriors.Core;

namespace BDMiniWarriors.Domain.Audio
{
    public sealed class AudioSettingsState
    {
        public GameLanguage VoiceLanguage = GameLanguage.Bangla;
        public bool VoiceEnabled = true;
        public bool Muted = false;
        public float MusicVolume = 0.65f;
        public float SfxVolume = 0.85f;
        public float VoiceVolume = 0.90f;
        public float AmbienceVolume = 0.55f;

        public float EffectiveGain(AudioMixerGroupId group)
        {
            if (Muted) return 0f;
            switch (group)
            {
                case AudioMixerGroupId.Music: return MathHelpers.Clamp(MusicVolume, 0f, 1f);
                case AudioMixerGroupId.SFX: return MathHelpers.Clamp(SfxVolume, 0f, 1f);
                case AudioMixerGroupId.Voice: return VoiceEnabled ? MathHelpers.Clamp(VoiceVolume, 0f, 1f) : 0f;
                case AudioMixerGroupId.Ambience: return MathHelpers.Clamp(AmbienceVolume, 0f, 1f);
                default: return 1f;
            }
        }
    }

    public sealed class VoiceLineSpec
    {
        public VoiceLineId Id;
        public string SubtitleLocalizationKey;
        public string BanglaResourceKey;
        public string EnglishResourceKey;
        public float CooldownSeconds;
        public int Priority;
    }

    /// <summary>Offline bundled voice line descriptors (never calls internet TTS).</summary>
    public static class VoiceLineCatalog
    {
        private static readonly VoiceLineSpec[] _all = new VoiceLineSpec[]
        {
            new VoiceLineSpec { Id = VoiceLineId.EnemyAhead, SubtitleLocalizationKey = "vo.EnemyAhead", BanglaResourceKey = "Voice/Bangla/VO_BN_EnemyAhead", EnglishResourceKey = "Voice/English/VO_EN_EnemyAhead", CooldownSeconds = 4.0f, Priority = 2 },
            new VoiceLineSpec { Id = VoiceLineId.OutOfAmmo, SubtitleLocalizationKey = "vo.OutOfAmmo", BanglaResourceKey = "Voice/Bangla/VO_BN_OutOfAmmo", EnglishResourceKey = "Voice/English/VO_EN_OutOfAmmo", CooldownSeconds = 3.0f, Priority = 3 },
            new VoiceLineSpec { Id = VoiceLineId.GrenadeWatchOut, SubtitleLocalizationKey = "vo.GrenadeWatchOut", BanglaResourceKey = "Voice/Bangla/VO_BN_GrenadeWatchOut", EnglishResourceKey = "Voice/English/VO_EN_GrenadeWatchOut", CooldownSeconds = 2.5f, Priority = 4 },
            new VoiceLineSpec { Id = VoiceLineId.EnemyBehind, SubtitleLocalizationKey = "vo.EnemyBehind", BanglaResourceKey = "Voice/Bangla/VO_BN_EnemyBehind", EnglishResourceKey = "Voice/English/VO_EN_EnemyBehind", CooldownSeconds = 4.0f, Priority = 3 },
            new VoiceLineSpec { Id = VoiceLineId.WellPlayed, SubtitleLocalizationKey = "vo.WellPlayed", BanglaResourceKey = "Voice/Bangla/VO_BN_WellPlayed", EnglishResourceKey = "Voice/English/VO_EN_WellPlayed", CooldownSeconds = 3.5f, Priority = 2 },
            new VoiceLineSpec { Id = VoiceLineId.WeWon, SubtitleLocalizationKey = "vo.WeWon", BanglaResourceKey = "Voice/Bangla/VO_BN_WeWon", EnglishResourceKey = "Voice/English/VO_EN_WeWon", CooldownSeconds = 1.0f, Priority = 5 },
            new VoiceLineSpec { Id = VoiceLineId.StartAgain, SubtitleLocalizationKey = "vo.StartAgain", BanglaResourceKey = "Voice/Bangla/VO_BN_StartAgain", EnglishResourceKey = "Voice/English/VO_EN_StartAgain", CooldownSeconds = 2.0f, Priority = 3 },
            new VoiceLineSpec { Id = VoiceLineId.DoubleKill, SubtitleLocalizationKey = "vo.DoubleKill", BanglaResourceKey = "Voice/Bangla/VO_BN_DoubleKill", EnglishResourceKey = "Voice/English/VO_EN_DoubleKill", CooldownSeconds = 1.5f, Priority = 4 },
            new VoiceLineSpec { Id = VoiceLineId.MatchStart, SubtitleLocalizationKey = "vo.MatchStart", BanglaResourceKey = "Voice/Bangla/VO_BN_MatchStart", EnglishResourceKey = "Voice/English/VO_EN_MatchStart", CooldownSeconds = 1.0f, Priority = 5 },
            new VoiceLineSpec { Id = VoiceLineId.MatchLost, SubtitleLocalizationKey = "vo.MatchLost", BanglaResourceKey = "Voice/Bangla/VO_BN_MatchLost", EnglishResourceKey = "Voice/English/VO_EN_MatchLost", CooldownSeconds = 1.0f, Priority = 5 }
        };

        public static VoiceLineSpec[] GetAll() { return _all; }

        public static VoiceLineSpec GetById(VoiceLineId id)
        {
            for (int i = 0; i < _all.Length; i++)
            {
                if (_all[i].Id == id) return _all[i];
            }
            return _all[0];
        }
    }
}
