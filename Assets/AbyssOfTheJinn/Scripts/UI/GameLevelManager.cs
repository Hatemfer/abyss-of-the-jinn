using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AbyssOfTheJinn.Core;
using AbyssOfTheJinn.Data;

namespace AbyssOfTheJinn.UI
{
    public enum LevelState
    {
        Playing,
        JinnTrial,
        GameOver,
        Victory
    }

    public class GameLevelManager : MonoBehaviour
    {
        [Header("Level Config")]
        public int levelNumber = 1;
        public string levelTitleKey = "lvl1_name";
        public string nextSceneName = "Level2_Trench";
        public bool isFinalLevel = false;
        public AbyssOfTheJinn.World.TreasureChest levelChest;

        [Header("HUD")]
        public Text levelTitleText;
        public Slider oxygenBar;
        public Image oxygenFillImage;
        public Text oxygenValueText;
        public Text goldText;
        public GameObject touchPadPanel;

        [Header("Sea Jinn Trial Modal")]
        public GameObject jinnModal;
        public Text jinnProgressText;
        public Text jinnQuestionText;
        public Text jinnFeedbackText;
        public Button[] choiceButtons = new Button[3];
        public Text[] choiceTexts = new Text[3];

        [Header("End Modals")]
        public GameObject gameOverModal;
        public Text gameOverReasonText;

        public GameObject winModal;
        public Text winTitleText;
        public Text winStarsText;
        public Text winStatsText;

        public bool IsFrozen => _state != LevelState.Playing;

        private LevelState _state = LevelState.Playing;
        private float _oxygen = 100f;
        private int _gold = 0;

        private RiddleQuestion[] _riddles;
        private int _riddleIndex;
        private int _correctCount;
        private bool _answeringLocked;

        private void Start()
        {
            AudioManager.EnsureExists();

            _state = LevelState.Playing;
            _oxygen = 100f;
            _gold = GameSettings.RunTotalGold;
            _riddles = LevelRiddleBank.GetRiddlesForLevel(levelNumber);

            if (jinnModal) jinnModal.SetActive(false);
            if (gameOverModal) gameOverModal.SetActive(false);
            if (winModal) winModal.SetActive(false);
            if (touchPadPanel) touchPadPanel.SetActive(GameSettings.ShowTouchControls);

            RefreshLocalizedTexts();
            UpdateHUD();
        }

        private void Update()
        {
            if (_state != LevelState.Playing) return;

            _oxygen -= GameSettings.GetOxygenDrainPerSecond() * Time.deltaTime;
            if (_oxygen <= 0f)
            {
                _oxygen = 0f;
                UpdateHUD();
                TriggerGameOver("gameover_o2");
                return;
            }

            UpdateHUD();
        }

        public void AddGold(int amount)
        {
            _gold += amount;
            GameSettings.RunTotalGold = _gold;
            UpdateHUD();
        }

        public void ModifyOxygen(float delta)
        {
            if (_state != LevelState.Playing) return;
            _oxygen = Mathf.Clamp(_oxygen + delta, 0f, 100f);
            UpdateHUD();

            if (_oxygen <= 0f)
            {
                TriggerGameOver("gameover_o2");
            }
        }

        public void StartJinnTrial()
        {
            if (_state != LevelState.Playing) return;
            _state = LevelState.JinnTrial;
            _riddleIndex = 0;
            _correctCount = 0;
            _answeringLocked = false;

            if (jinnModal) jinnModal.SetActive(true);
            DisplayCurrentRiddle();
        }

        private void DisplayCurrentRiddle()
        {
            var r = _riddles[_riddleIndex];

            if (jinnProgressText)
            {
                jinnProgressText.text = string.Format(
                    LocalizationService.Get("jinn_progress"),
                    _riddleIndex + 1,
                    _correctCount
                );
            }

            if (jinnQuestionText)
                jinnQuestionText.text = LocalizationService.Get(r.questionKey);

            if (jinnFeedbackText)
                jinnFeedbackText.text = _riddleIndex == 0 ? LocalizationService.Get("jinn_intro") : "";

            string[] keys = { r.choiceAKey, r.choiceBKey, r.choiceCKey };
            for (int i = 0; i < 3; i++)
            {
                if (i < choiceTexts.Length && choiceTexts[i] != null)
                    choiceTexts[i].text = LocalizationService.Get(keys[i]);
                if (i < choiceButtons.Length && choiceButtons[i] != null)
                {
                    choiceButtons[i].interactable = true;
                    var img = choiceButtons[i].GetComponent<Image>();
                    if (img != null) img.color = new Color(0.11f, 0.20f, 0.30f, 0.96f);
                }
            }
        }

        public void SelectJinnAnswer(int choiceIndex)
        {
            if (_state != LevelState.JinnTrial || _answeringLocked) return;
            _answeringLocked = true;
            StartCoroutine(HandleAnswerRoutine(choiceIndex));
        }

        private IEnumerator HandleAnswerRoutine(int choiceIndex)
        {
            var r = _riddles[_riddleIndex];
            bool isCorrect = choiceIndex == r.correctChoiceIndex;

            for (int i = 0; i < choiceButtons.Length; i++)
                if (choiceButtons[i] != null) choiceButtons[i].interactable = false;

            if (choiceIndex < choiceButtons.Length && choiceButtons[choiceIndex] != null)
            {
                var img = choiceButtons[choiceIndex].GetComponent<Image>();
                if (img != null) img.color = isCorrect ? new Color(0.16f, 0.62f, 0.38f) : new Color(0.68f, 0.20f, 0.24f);
            }

            if (isCorrect)
            {
                _correctCount++;
                _gold += 150;
                GameSettings.RunTotalGold = _gold;
                AudioManager.Instance?.PlayCorrect();
                if (jinnFeedbackText)
                {
                    jinnFeedbackText.text = LocalizationService.Get("jinn_correct");
                    jinnFeedbackText.color = new Color(0.42f, 0.98f, 0.65f);
                }
            }
            else
            {
                AudioManager.Instance?.PlayWrong();
                if (jinnFeedbackText)
                {
                    jinnFeedbackText.text = LocalizationService.Get("jinn_wrong");
                    jinnFeedbackText.color = new Color(1f, 0.42f, 0.44f);
                }
            }

            UpdateHUD();
            yield return new WaitForSeconds(1.1f);

            if (jinnFeedbackText) jinnFeedbackText.color = new Color(0.95f, 0.92f, 0.78f);

            _riddleIndex++;
            if (_riddleIndex < _riddles.Length)
            {
                _answeringLocked = false;
                DisplayCurrentRiddle();
            }
            else
            {
                if (jinnModal) jinnModal.SetActive(false);
                if (_correctCount >= 2)
                    UnlockTreasureAndContinue();
                else
                    TriggerGameOver("gameover_jinn");
            }
        }

        private void UnlockTreasureAndContinue()
        {
            _gold += 300;
            GameSettings.RunTotalGold = _gold;
            _oxygen = 100f;
            AudioManager.Instance?.PlayWin();

            var monster = FindFirstObjectByType<AbyssOfTheJinn.World.ChasingMonster>();
            if (monster != null)
            {
                VfxSpawner.SpawnBurst(monster.transform.position, new Color(0.32f, 0.96f, 1f), 28, 5.5f, 0.25f, -0.3f);
                Destroy(monster.gameObject);
            }

            if (levelChest != null)
            {
                levelChest.UnlockTreasureAndSpawnReward();
                _state = LevelState.Playing;
                UpdateHUD();
            }
            else
            {
                FinishDepthVictory();
            }
        }

        public void FinishDepthVictory()
        {
            TriggerVictory();
        }

        public void TriggerMonsterGameOver()
        {
            if (_state != LevelState.Playing) return;
            TriggerGameOver("gameover_monster");
        }

        private void TriggerGameOver(string reasonKey)
        {
            _state = LevelState.GameOver;
            AudioManager.Instance?.PlayGameOver();
            if (jinnModal) jinnModal.SetActive(false);
            if (gameOverReasonText) gameOverReasonText.text = LocalizationService.Get(reasonKey);
            if (gameOverModal) gameOverModal.SetActive(true);
        }

        private void TriggerVictory()
        {
            _state = LevelState.Victory;
            AudioManager.Instance?.PlayWin();

            if (winTitleText)
                winTitleText.text = LocalizationService.Get(isFinalLevel ? "win_final_title" : "win_level_title");

            int stars = _correctCount == 3 ? 3 : 2;
            if (winStarsText)
                winStarsText.text = new string('★', stars) + new string('☆', 3 - stars);

            if (winStatsText)
            {
                winStatsText.text = string.Format(
                    LocalizationService.Get("win_stats"),
                    _correctCount,
                    _gold,
                    Mathf.RoundToInt(_oxygen)
                );
            }

            if (winModal) winModal.SetActive(true);
        }

        public void RetryLevel()
        {
            AudioManager.Instance?.PlayClick();
            if (isFinalLevel && _state == LevelState.Victory)
            {
                GameSettings.RunTotalGold = 0;
                SceneManager.LoadScene("Level1_Shipwreck");
                return;
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void LoadNextLevel()
        {
            AudioManager.Instance?.PlayClick();
            SceneManager.LoadScene(string.IsNullOrEmpty(nextSceneName) ? "MainMenu" : nextSceneName);
        }

        public void ReturnToMenu()
        {
            AudioManager.Instance?.PlayClick();
            SceneManager.LoadScene("MainMenu");
        }

        private void UpdateHUD()
        {
            if (levelTitleText) levelTitleText.text = LocalizationService.Get(levelTitleKey);
            if (goldText) goldText.text = $"{LocalizationService.Get("hud_gold")} {_gold}";

            if (oxygenBar) oxygenBar.value = _oxygen / 100f;
            if (oxygenValueText) oxygenValueText.text = $"{LocalizationService.Get("hud_o2")} {Mathf.CeilToInt(_oxygen)}%";
            if (oxygenFillImage)
            {
                oxygenFillImage.color = _oxygen < 28f
                    ? new Color(1f, 0.28f, 0.30f)
                    : new Color(0.22f, 0.85f, 0.98f);
            }
        }

        private void RefreshLocalizedTexts()
        {
            var all = FindObjectsByType<LocalizedText>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var lt in all) lt.Refresh();
        }
    }
}
