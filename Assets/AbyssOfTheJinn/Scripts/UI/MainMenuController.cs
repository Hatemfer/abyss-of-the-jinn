using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AbyssOfTheJinn.Core;

namespace AbyssOfTheJinn.UI
{
    public class MainMenuController : MonoBehaviour
    {
        public GameObject mainPanel;
        public GameObject levelSelectPanel;
        public GameObject preferencesPanel;
        public GameObject storyPanel;

        public Slider musicSlider;
        public Text musicValText;
        public Slider sfxSlider;
        public Text sfxValText;

        public Button diffEasyBtn;
        public Button diffNormalBtn;
        public Button diffHardBtn;

        public Button langFrBtn;
        public Button langEnBtn;

        public Button touchOnBtn;
        public Button touchOffBtn;

        private static readonly Color ActiveColor = new Color(0.90f, 0.68f, 0.18f, 1f);
        private static readonly Color IdleColor = new Color(0.10f, 0.20f, 0.30f, 0.95f);

        private void Start()
        {
            AudioManager.EnsureExists();
            ShowMain();
            SyncPrefs();
            RefreshLocalized();
        }

        public void ShowMain()
        {
            if (mainPanel) mainPanel.SetActive(true);
            if (levelSelectPanel) levelSelectPanel.SetActive(false);
            if (preferencesPanel) preferencesPanel.SetActive(false);
            if (storyPanel) storyPanel.SetActive(false);
        }

        public void OpenLevels()
        {
            AudioManager.Instance?.PlayClick();
            if (mainPanel) mainPanel.SetActive(false);
            if (levelSelectPanel) levelSelectPanel.SetActive(true);
            if (preferencesPanel) preferencesPanel.SetActive(false);
            if (storyPanel) storyPanel.SetActive(false);
        }

        public void OpenPrefs()
        {
            AudioManager.Instance?.PlayClick();
            if (mainPanel) mainPanel.SetActive(false);
            if (levelSelectPanel) levelSelectPanel.SetActive(false);
            if (preferencesPanel) preferencesPanel.SetActive(true);
            if (storyPanel) storyPanel.SetActive(false);
            SyncPrefs();
        }

        public void OpenStory()
        {
            AudioManager.Instance?.PlayClick();
            if (mainPanel) mainPanel.SetActive(false);
            if (levelSelectPanel) levelSelectPanel.SetActive(false);
            if (preferencesPanel) preferencesPanel.SetActive(false);
            if (storyPanel) storyPanel.SetActive(true);
        }

        public void BackToMain()
        {
            AudioManager.Instance?.PlayClick();
            ShowMain();
        }

        public void PlayGame()
        {
            AudioManager.Instance?.PlayClick();
            GameSettings.RunTotalGold = 0;
            SceneManager.LoadScene("Level1_Shipwreck");
        }

        public void LoadLevel(string sceneName)
        {
            AudioManager.Instance?.PlayClick();
            GameSettings.RunTotalGold = 0;
            SceneManager.LoadScene(sceneName);
        }

        public void QuitGame()
        {
            AudioManager.Instance?.PlayClick();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void OnMusicChanged(float v)
        {
            GameSettings.MusicVolume = v;
            AudioManager.Instance?.ApplyVolumes();
            if (musicValText) musicValText.text = Mathf.RoundToInt(v * 100f) + "%";
        }

        public void OnSfxChanged(float v)
        {
            GameSettings.SfxVolume = v;
            AudioManager.Instance?.ApplyVolumes();
            if (sfxValText) sfxValText.text = Mathf.RoundToInt(v * 100f) + "%";
        }

        public void SetDifficulty(int d)
        {
            GameSettings.Difficulty = (DifficultyLevel)d;
            AudioManager.Instance?.PlayClick();
            UpdateHighlights();
        }

        public void SetLanguage(int l)
        {
            GameSettings.Language = (LanguageCode)l;
            AudioManager.Instance?.PlayClick();
            RefreshLocalized();
            UpdateHighlights();
        }

        public void SetTouchControls(int on)
        {
            GameSettings.ShowTouchControls = on == 1;
            AudioManager.Instance?.PlayClick();
            UpdateHighlights();
        }

        private void SyncPrefs()
        {
            if (musicSlider)
            {
                musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
                if (musicValText) musicValText.text = Mathf.RoundToInt(GameSettings.MusicVolume * 100f) + "%";
            }
            if (sfxSlider)
            {
                sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
                if (sfxValText) sfxValText.text = Mathf.RoundToInt(GameSettings.SfxVolume * 100f) + "%";
            }
            UpdateHighlights();
        }

        private void UpdateHighlights()
        {
            Highlight(diffEasyBtn, GameSettings.Difficulty == DifficultyLevel.Easy);
            Highlight(diffNormalBtn, GameSettings.Difficulty == DifficultyLevel.Normal);
            Highlight(diffHardBtn, GameSettings.Difficulty == DifficultyLevel.Hard);
            Highlight(langFrBtn, GameSettings.Language == LanguageCode.French);
            Highlight(langEnBtn, GameSettings.Language == LanguageCode.English);
            Highlight(touchOnBtn, GameSettings.ShowTouchControls);
            Highlight(touchOffBtn, !GameSettings.ShowTouchControls);
        }

        private static void Highlight(Button b, bool active)
        {
            if (b == null) return;
            var img = b.GetComponent<Image>();
            if (img != null) img.color = active ? ActiveColor : IdleColor;
        }

        private void RefreshLocalized()
        {
            var all = FindObjectsByType<LocalizedText>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var lt in all) lt.Refresh();
        }
    }
}
