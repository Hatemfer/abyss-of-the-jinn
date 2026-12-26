using UnityEngine;

namespace AbyssOfTheJinn.Core
{
    public enum DifficultyLevel
    {
        Easy = 0,
        Normal = 1,
        Hard = 2
    }

    public enum LanguageCode
    {
        English = 0,
        French = 1
    }

    public static class GameSettings
    {
        private const string KeyMusic = "Abyss_MusicVol";
        private const string KeySfx = "Abyss_SfxVol";
        private const string KeyDiff = "Abyss_Difficulty";
        private const string KeyLang = "Abyss_Language";
        private const string KeyTouch = "Abyss_TouchControls";

        public static int RunTotalGold { get; set; } = 0;

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(KeyMusic, 0.45f);
            set { PlayerPrefs.SetFloat(KeyMusic, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static float SfxVolume
        {
            get => PlayerPrefs.GetFloat(KeySfx, 0.85f);
            set { PlayerPrefs.SetFloat(KeySfx, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static DifficultyLevel Difficulty
        {
            get => (DifficultyLevel)PlayerPrefs.GetInt(KeyDiff, (int)DifficultyLevel.Normal);
            set { PlayerPrefs.SetInt(KeyDiff, (int)value); PlayerPrefs.Save(); }
        }

        public static LanguageCode Language
        {
            get => (LanguageCode)PlayerPrefs.GetInt(KeyLang, (int)LanguageCode.French);
            set { PlayerPrefs.SetInt(KeyLang, (int)value); PlayerPrefs.Save(); }
        }

        public static bool ShowTouchControls
        {
            get => PlayerPrefs.GetInt(KeyTouch, Application.isMobilePlatform ? 1 : 0) == 1;
            set { PlayerPrefs.SetInt(KeyTouch, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool IsFrench => Language == LanguageCode.French;

        public static float GetOxygenDrainPerSecond()
        {
            switch (Difficulty)
            {
                case DifficultyLevel.Easy: return 1.4f;
                case DifficultyLevel.Hard: return 3.2f;
                default: return 2.2f;
            }
        }

        public static float GetHazardSpeedMultiplier()
        {
            switch (Difficulty)
            {
                case DifficultyLevel.Easy: return 0.75f;
                case DifficultyLevel.Hard: return 1.35f;
                default: return 1.0f;
            }
        }
    }
}
