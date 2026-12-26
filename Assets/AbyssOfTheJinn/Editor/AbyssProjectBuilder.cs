#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using AbyssOfTheJinn.Core;
using AbyssOfTheJinn.Player;
using AbyssOfTheJinn.World;
using AbyssOfTheJinn.UI;

namespace AbyssOfTheJinn.EditorTools
{
    public static class AbyssProjectBuilder
    {
        private static Font _font;
        private static Sprite _diverSprite;
        private static Sprite _jellySprite;
        private static Sprite _sharkSprite;
        private static Sprite _mineSprite;
        private static Sprite _anglerSprite;
        private static Sprite _chestSprite;
        private static Sprite _monsterSprite;

        private static readonly Color Gold = new Color(1.00f, 0.82f, 0.28f, 1f);
        private static readonly Color Cyan = new Color(0.32f, 0.94f, 1.00f, 1f);
        private static readonly Color Cream = new Color(0.97f, 0.98f, 1.00f, 1f);
        private static readonly Color PanelBg = new Color(0.03f, 0.12f, 0.23f, 0.93f);
        private static readonly Color OverlayBg = new Color(0.01f, 0.04f, 0.09f, 0.78f);
        private static readonly Color BtnOcean = new Color(0.09f, 0.26f, 0.42f, 0.96f);
        private static readonly Color BtnGold = new Color(0.88f, 0.62f, 0.12f, 1f);
        private static readonly Color BtnGreen = new Color(0.14f, 0.66f, 0.44f, 1f);
        private static readonly Color BtnRed = new Color(0.72f, 0.20f, 0.25f, 1f);

        [MenuItem("AbyssOfTheJinn/Build All Scenes")]
        public static void BuildAll()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            EnsureFolder("Assets/Scenes");

            Sprite titleBg = LoadSprite("TitleBg");
            Sprite bgShipwreck = LoadSprite("Bg_Shipwreck");
            Sprite bgTrench = LoadSprite("Bg_Trench");
            Sprite bgPalace = LoadSprite("Bg_Palace");
            Sprite jinnPortrait = LoadSprite("JinnPortrait");

            _diverSprite = LoadSprite("Sprite_Diver", 180f);
            _jellySprite = LoadSprite("Sprite_Jellyfish", 220f);
            _sharkSprite = LoadSprite("Sprite_Shark", 155f);
            _mineSprite = LoadSprite("Sprite_SeaMine", 210f);
            _anglerSprite = LoadSprite("Sprite_Anglerfish", 170f);
            _chestSprite = LoadSprite("Sprite_Chest", 150f);
            _monsterSprite = LoadSprite("Sprite_SeaMonster", 85f);

            BuildMainMenu("Assets/Scenes/MainMenu.unity", titleBg);
            BuildLevel1_Shipwreck("Assets/Scenes/Level1_Shipwreck.unity", bgShipwreck, jinnPortrait);
            BuildLevel2_Trench("Assets/Scenes/Level2_Trench.unity", bgTrench, jinnPortrait);
            BuildLevel3_Palace("Assets/Scenes/Level3_Palace.unity", bgPalace, jinnPortrait);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Level1_Shipwreck.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Level2_Trench.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Level3_Palace.unity", true),
            };

            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog(
                "Abyss of the Jinn Ready!",
                "All 4 scenes (MainMenu + 3 Underwater Depths + Sea Jinn 3-Riddle Trials) have been built!\n\nPress Play (▶) to dive!",
                "Let's Dive!"
            );
        }

        private static void BuildMainMenu(string path, Sprite bg)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var canvas = CreateResponsiveCanvas();
            CreateEventSystem();

            CreateFullScreenImage(canvas.transform, "Background", bg, Color.white);
            CreateFullScreenImage(canvas.transform, "Tint", null, new Color(0.01f, 0.05f, 0.10f, 0.42f));

            var ctrl = new GameObject("MainMenuController").AddComponent<MainMenuController>();

            var mainPanel = CreatePanel(canvas.transform, "MainPanel", new Vector2(860, 700), new Color(0.03f, 0.11f, 0.21f, 0.88f));
            ctrl.mainPanel = mainPanel;

            var titleTxt = CreateLocText(mainPanel.transform, "Title", "game_title", 58, Gold, FontStyle.Bold, new Vector2(0, 250), new Vector2(800, 82));
            titleTxt.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.75f);
            CreateLocText(mainPanel.transform, "Sub", "game_subtitle", 22, Cyan, FontStyle.Italic, new Vector2(0, 188), new Vector2(780, 40));

            var div = new GameObject("GoldDivider", typeof(RectTransform), typeof(Image));
            div.transform.SetParent(mainPanel.transform, false);
            var dr = div.GetComponent<RectTransform>();
            dr.anchorMin = new Vector2(0.5f, 0.5f); dr.anchorMax = new Vector2(0.5f, 0.5f);
            dr.anchoredPosition = new Vector2(0, 152); dr.sizeDelta = new Vector2(460, 3);
            div.GetComponent<Image>().color = new Color(1f, 0.82f, 0.28f, 0.65f);

            var playBtn = CreateLocButton(mainPanel.transform, "PlayBtn", "btn_play", BtnGold, new Vector2(0, 84), new Vector2(400, 68), 28);
            UnityEventTools.AddPersistentListener(playBtn.onClick, ctrl.PlayGame);

            var lvlBtn = CreateLocButton(mainPanel.transform, "LevelsBtn", "btn_levels", BtnOcean, new Vector2(0, 4), new Vector2(400, 58), 23);
            UnityEventTools.AddPersistentListener(lvlBtn.onClick, ctrl.OpenLevels);

            var storyBtn = CreateLocButton(mainPanel.transform, "StoryBtn", "btn_story", BtnOcean, new Vector2(0, -68), new Vector2(400, 58), 23);
            UnityEventTools.AddPersistentListener(storyBtn.onClick, ctrl.OpenStory);

            var prefBtn = CreateLocButton(mainPanel.transform, "PrefsBtn", "btn_prefs", BtnOcean, new Vector2(0, -140), new Vector2(400, 58), 23);
            UnityEventTools.AddPersistentListener(prefBtn.onClick, ctrl.OpenPrefs);

            var quitBtn = CreateLocButton(mainPanel.transform, "QuitBtn", "btn_quit", BtnRed, new Vector2(0, -212), new Vector2(400, 52), 21);
            UnityEventTools.AddPersistentListener(quitBtn.onClick, ctrl.QuitGame);

            CreateLocText(mainPanel.transform, "Tip", "controls_tip", 17, new Color(0.82f, 0.92f, 0.98f), FontStyle.Normal, new Vector2(0, -292), new Vector2(800, 48));

            var storyPanel = CreatePanel(canvas.transform, "StoryPanel", new Vector2(860, 580), PanelBg);
            ctrl.storyPanel = storyPanel;
            CreateLocText(storyPanel.transform, "Header", "story_title", 38, Gold, FontStyle.Bold, new Vector2(0, 215), new Vector2(780, 60));
            CreateLocText(storyPanel.transform, "Body", "story_body", 23, Cream, FontStyle.Normal, new Vector2(0, 15), new Vector2(760, 310));
            var storyBack = CreateLocButton(storyPanel.transform, "Back", "btn_back", BtnGold, new Vector2(0, -215), new Vector2(260, 56), 24);
            UnityEventTools.AddPersistentListener(storyBack.onClick, ctrl.BackToMain);
            storyPanel.SetActive(false);

            var lvlPanel = CreatePanel(canvas.transform, "LevelSelectPanel", new Vector2(780, 560), PanelBg);
            ctrl.levelSelectPanel = lvlPanel;
            CreateLocText(lvlPanel.transform, "Header", "levels_title", 42, Gold, FontStyle.Bold, new Vector2(0, 200), new Vector2(700, 62));

            var l1 = CreateLocButton(lvlPanel.transform, "L1", "lvl1_name", BtnOcean, new Vector2(0, 90), new Vector2(600, 70), 24);
            UnityEventTools.AddStringPersistentListener(l1.onClick, ctrl.LoadLevel, "Level1_Shipwreck");

            var l2 = CreateLocButton(lvlPanel.transform, "L2", "lvl2_name", BtnOcean, new Vector2(0, 0), new Vector2(600, 70), 24);
            UnityEventTools.AddStringPersistentListener(l2.onClick, ctrl.LoadLevel, "Level2_Trench");

            var l3 = CreateLocButton(lvlPanel.transform, "L3", "lvl3_name", BtnOcean, new Vector2(0, -90), new Vector2(600, 70), 24);
            UnityEventTools.AddStringPersistentListener(l3.onClick, ctrl.LoadLevel, "Level3_Palace");

            var lvlBack = CreateLocButton(lvlPanel.transform, "Back", "btn_back", BtnGold, new Vector2(0, -200), new Vector2(260, 56), 24);
            UnityEventTools.AddPersistentListener(lvlBack.onClick, ctrl.BackToMain);
            lvlPanel.SetActive(false);

            var prefPanel = CreatePanel(canvas.transform, "PreferencesPanel", new Vector2(840, 700), PanelBg);
            ctrl.preferencesPanel = prefPanel;
            CreateLocText(prefPanel.transform, "Header", "prefs_title", 42, Gold, FontStyle.Bold, new Vector2(0, 280), new Vector2(700, 60));

            CreateLocText(prefPanel.transform, "MusicLbl", "prefs_music", 24, Cream, FontStyle.Bold, new Vector2(-220, 195), new Vector2(280, 40), TextAnchor.MiddleLeft);
            ctrl.musicSlider = CreateSlider(prefPanel.transform, "MusicSlider", new Vector2(60, 195), new Vector2(280, 30), Gold);
            ctrl.musicValText = CreateText(prefPanel.transform, "MusicVal", "45%", 22, Gold, FontStyle.Bold, new Vector2(265, 195), new Vector2(90, 40));
            UnityEventTools.AddPersistentListener(ctrl.musicSlider.onValueChanged, ctrl.OnMusicChanged);

            CreateLocText(prefPanel.transform, "SfxLbl", "prefs_sfx", 24, Cream, FontStyle.Bold, new Vector2(-220, 125), new Vector2(280, 40), TextAnchor.MiddleLeft);
            ctrl.sfxSlider = CreateSlider(prefPanel.transform, "SfxSlider", new Vector2(60, 125), new Vector2(280, 30), Gold);
            ctrl.sfxValText = CreateText(prefPanel.transform, "SfxVal", "85%", 22, Gold, FontStyle.Bold, new Vector2(265, 125), new Vector2(90, 40));
            UnityEventTools.AddPersistentListener(ctrl.sfxSlider.onValueChanged, ctrl.OnSfxChanged);

            CreateLocText(prefPanel.transform, "DiffLbl", "prefs_diff", 24, Cream, FontStyle.Bold, new Vector2(0, 55), new Vector2(700, 38));
            ctrl.diffEasyBtn = CreateLocButton(prefPanel.transform, "Easy", "diff_easy", BtnOcean, new Vector2(-225, 0), new Vector2(210, 52), 20);
            ctrl.diffNormalBtn = CreateLocButton(prefPanel.transform, "Normal", "diff_normal", BtnGold, new Vector2(0, 0), new Vector2(210, 52), 20);
            ctrl.diffHardBtn = CreateLocButton(prefPanel.transform, "Hard", "diff_hard", BtnOcean, new Vector2(225, 0), new Vector2(210, 52), 20);
            UnityEventTools.AddIntPersistentListener(ctrl.diffEasyBtn.onClick, ctrl.SetDifficulty, 0);
            UnityEventTools.AddIntPersistentListener(ctrl.diffNormalBtn.onClick, ctrl.SetDifficulty, 1);
            UnityEventTools.AddIntPersistentListener(ctrl.diffHardBtn.onClick, ctrl.SetDifficulty, 2);

            CreateLocText(prefPanel.transform, "LangLbl", "prefs_lang", 24, Cream, FontStyle.Bold, new Vector2(0, -68), new Vector2(700, 38));
            ctrl.langFrBtn = CreateRawButton(prefPanel.transform, "LangFr", "Français", BtnGold, new Vector2(-120, -120), new Vector2(200, 50), 22);
            ctrl.langEnBtn = CreateRawButton(prefPanel.transform, "LangEn", "English", BtnOcean, new Vector2(120, -120), new Vector2(200, 50), 22);
            UnityEventTools.AddIntPersistentListener(ctrl.langFrBtn.onClick, ctrl.SetLanguage, 1);
            UnityEventTools.AddIntPersistentListener(ctrl.langEnBtn.onClick, ctrl.SetLanguage, 0);

            CreateLocText(prefPanel.transform, "TouchLbl", "prefs_touch", 22, Cream, FontStyle.Bold, new Vector2(0, -182), new Vector2(700, 36));
            ctrl.touchOnBtn = CreateLocButton(prefPanel.transform, "TouchOn", "opt_on", BtnOcean, new Vector2(-120, -230), new Vector2(180, 46), 20);
            ctrl.touchOffBtn = CreateLocButton(prefPanel.transform, "TouchOff", "opt_off", BtnGold, new Vector2(120, -230), new Vector2(180, 46), 20);
            UnityEventTools.AddIntPersistentListener(ctrl.touchOnBtn.onClick, ctrl.SetTouchControls, 1);
            UnityEventTools.AddIntPersistentListener(ctrl.touchOffBtn.onClick, ctrl.SetTouchControls, 0);

            var prefBack = CreateLocButton(prefPanel.transform, "Back", "btn_back", BtnGold, new Vector2(0, -300), new Vector2(260, 52), 24);
            UnityEventTools.AddPersistentListener(prefBack.onClick, ctrl.BackToMain);
            prefPanel.SetActive(false);

            EditorSceneManager.SaveScene(scene, path);
        }

        private static void BuildLevel1_Shipwreck(string path, Sprite bg, Sprite jinn)
        {
            var ctx = CreateUnderwaterLevel(1, bg, jinn, "lvl1_name", "Level2_Trench", false, 34f, Color.white);

            Vector2[] coins = {
                new Vector2(2f, 0.6f), new Vector2(5f, -1.2f), new Vector2(9f, 1.8f),
                new Vector2(14f, -0.5f), new Vector2(19f, 2.0f), new Vector2(24f, -1.8f),
                new Vector2(29f, 0.8f), new Vector2(33f, -0.8f)
            };
            foreach (var c in coins) SpawnCoin(ctx.manager, c);

            SpawnOxygenVent(ctx.manager, new Vector2(12f, -3.2f));
            SpawnOxygenVent(ctx.manager, new Vector2(25f, -3.0f));

            SpawnHazard(ctx.manager, "Jelly1", HazardKind.Jellyfish, new Vector2(7f, 0f), 2.3f, 1.8f);
            SpawnHazard(ctx.manager, "Jelly2", HazardKind.Jellyfish, new Vector2(17f, 0.3f), 2.5f, 2.1f);
            SpawnHazard(ctx.manager, "Shark1", HazardKind.Shark, new Vector2(23f, 1.8f), 4.5f, 3.0f);
            SpawnHazard(ctx.manager, "Jelly3", HazardKind.Jellyfish, new Vector2(30f, -0.4f), 2.4f, 2.2f);

            SpawnTreasureChest(ctx.manager, new Vector2(37f, -2.5f));

            SpawnChasingMonster(ctx.manager, ctx.diver.transform, new Vector2(-11.5f, 0.4f), 2.7f);

            EditorSceneManager.SaveScene(ctx.scene, path);
        }

        private static void BuildLevel2_Trench(string path, Sprite bg, Sprite jinn)
        {
            var ctx = CreateUnderwaterLevel(2, bg, jinn, "lvl2_name", "Level3_Palace", false, 40f, new Color(0.85f, 0.92f, 1f));

            Vector2[] coins = {
                new Vector2(3f, -1.5f), new Vector2(8f, 1.8f), new Vector2(13f, -1.2f),
                new Vector2(18f, 2.4f), new Vector2(23f, -2.0f), new Vector2(28f, 1.5f),
                new Vector2(34f, -1.0f), new Vector2(39f, 0.8f)
            };
            foreach (var c in coins) SpawnCoin(ctx.manager, c);

            SpawnOxygenVent(ctx.manager, new Vector2(11f, -3.3f));
            SpawnOxygenVent(ctx.manager, new Vector2(23f, -3.3f));
            SpawnOxygenVent(ctx.manager, new Vector2(35f, -3.3f));

            SpawnHazard(ctx.manager, ctx.diver.transform, "Jelly1", HazardKind.Jellyfish, new Vector2(6f, 0.4f), 2.8f, 2.4f, 22f);
            SpawnHazard(ctx.manager, ctx.diver.transform, "SeaMine1", HazardKind.SeaMine, new Vector2(12f, -0.4f), 0f, 1.8f, 32f);
            SpawnHazard(ctx.manager, ctx.diver.transform, "Shark1", HazardKind.Shark, new Vector2(18f, 1.8f), 5.0f, 3.6f, 25f);
            SpawnHazard(ctx.manager, ctx.diver.transform, "SeaMine2", HazardKind.SeaMine, new Vector2(25f, 0.6f), 0f, 1.8f, 32f);
            SpawnHazard(ctx.manager, ctx.diver.transform, "Shark2", HazardKind.Shark, new Vector2(31f, -1.4f), 5.5f, 4.0f, 25f);
            SpawnHazard(ctx.manager, ctx.diver.transform, "Jelly2", HazardKind.Jellyfish, new Vector2(37f, 0.5f), 2.8f, 2.8f, 22f);

            SpawnTreasureChest(ctx.manager, new Vector2(43f, -2.4f));
            SpawnChasingMonster(ctx.manager, ctx.diver.transform, new Vector2(-11.5f, 0.4f), 3.3f);

            EditorSceneManager.SaveScene(ctx.scene, path);
        }

        private static void BuildLevel3_Palace(string path, Sprite bg, Sprite jinn)
        {
            var ctx = CreateUnderwaterLevel(3, bg, jinn, "lvl3_name", "MainMenu", true, 44f, new Color(0.76f, 0.82f, 1f));

            Vector2[] coins = {
                new Vector2(3f, 1.5f), new Vector2(8f, -1.8f), new Vector2(14f, 2.2f),
                new Vector2(19f, -1.6f), new Vector2(25f, 2.0f), new Vector2(31f, -1.5f),
                new Vector2(37f, 1.6f), new Vector2(42f, -0.5f)
            };
            foreach (var c in coins) SpawnCoin(ctx.manager, c);

            SpawnOxygenVent(ctx.manager, new Vector2(10f, -3.3f));
            SpawnOxygenVent(ctx.manager, new Vector2(22f, -3.3f));
            SpawnOxygenVent(ctx.manager, new Vector2(34f, -3.3f));

            SpawnHazard(ctx.manager, ctx.diver.transform, "Shark1", HazardKind.Shark, new Vector2(9f, 1.8f), 5.2f, 4.2f, 25f);
            SpawnHazard(ctx.manager, ctx.diver.transform, "SeaMine1", HazardKind.SeaMine, new Vector2(15f, -0.2f), 0f, 1.8f, 35f);
            SpawnHazard(ctx.manager, ctx.diver.transform, "Angler1", HazardKind.Anglerfish, new Vector2(23f, 0.8f), 4.5f, 3.6f, 28f);
            SpawnHazard(ctx.manager, ctx.diver.transform, "SeaMine2", HazardKind.SeaMine, new Vector2(30f, -1.0f), 0f, 1.8f, 35f);
            SpawnHazard(ctx.manager, ctx.diver.transform, "Angler2", HazardKind.Anglerfish, new Vector2(38f, 1.0f), 4.5f, 3.9f, 28f);
            SpawnHazard(ctx.manager, ctx.diver.transform, "Shark2", HazardKind.Shark, new Vector2(43f, -1.2f), 4.5f, 4.6f, 25f);

            SpawnTreasureChest(ctx.manager, new Vector2(47f, -2.3f));
            SpawnChasingMonster(ctx.manager, ctx.diver.transform, new Vector2(-11.5f, 0.4f), 3.8f);

            EditorSceneManager.SaveScene(ctx.scene, path);
        }

        private struct LevelCtx
        {
            public UnityEngine.SceneManagement.Scene scene;
            public GameLevelManager manager;
            public DiverController diver;
        }

        private static LevelCtx CreateUnderwaterLevel(int levelNum, Sprite bgSprite, Sprite jinnSprite, string titleKey, string nextScene, bool isFinal, float maxCamX, Color bgTint)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var cam = Camera.main;
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.backgroundColor = new Color(0.02f, 0.08f, 0.16f);
            cam.transform.position = new Vector3(0f, 0f, -10f);

            var bgGo = new GameObject("OceanBackground", typeof(SpriteRenderer));
            var bgSr = bgGo.GetComponent<SpriteRenderer>();
            bgSr.sprite = bgSprite;
            bgSr.color = bgTint;
            bgSr.sortingOrder = -100;
            if (bgSprite != null)
            {
                float h = cam.orthographicSize * 2.8f;
                float s = h / bgSprite.bounds.size.y;
                bgGo.transform.localScale = new Vector3(s, s, 1f);
            }
            bgGo.transform.position = new Vector3(0f, 0f, 10f);

            var mgr = new GameObject("GameLevelManager").AddComponent<GameLevelManager>();
            mgr.levelNumber = levelNum;
            mgr.levelTitleKey = titleKey;
            mgr.nextSceneName = nextScene;
            mgr.isFinalLevel = isFinal;

            var diverGo = new GameObject("Diver", typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(DiverController));
            diverGo.transform.position = new Vector3(-3.5f, 0.8f, 0f);
            var diverSr = diverGo.GetComponent<SpriteRenderer>();
            diverSr.sprite = _diverSprite;
            diverSr.sortingOrder = 10;
            var diver = diverGo.GetComponent<DiverController>();
            diver.levelManager = mgr;
            diver.minBounds = new Vector2(-6.5f, -4.0f);
            diver.maxBounds = new Vector2(maxCamX + 5.5f, 4.0f);

            var follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.target = diverGo.transform;
            follow.backgroundParallax = bgGo.transform;
            follow.minX = 0f;
            follow.maxX = maxCamX;

            var canvas = CreateResponsiveCanvas();
            CreateEventSystem();

            var hud = new GameObject("TopHUD", typeof(RectTransform), typeof(Image));
            hud.transform.SetParent(canvas.transform, false);
            var hr = hud.GetComponent<RectTransform>();
            hr.anchorMin = new Vector2(0, 1); hr.anchorMax = new Vector2(1, 1);
            hr.pivot = new Vector2(0.5f, 1); hr.sizeDelta = new Vector2(0, 82);
            hr.anchoredPosition = Vector2.zero;
            hud.GetComponent<Image>().color = new Color(0.02f, 0.08f, 0.14f, 0.86f);

            mgr.levelTitleText = CreateAnchoredText(hud.transform, "LevelTitle", "Depth", 22, Gold, FontStyle.Bold, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(24, 0), new Vector2(540, 48), TextAnchor.MiddleLeft);

            mgr.oxygenBar = CreateSlider(hud.transform, "OxygenBar", new Vector2(-35, 0), new Vector2(260, 28), Cyan);
            mgr.oxygenBar.interactable = false;
            mgr.oxygenFillImage = mgr.oxygenBar.fillRect.GetComponent<Image>();
            mgr.oxygenBar.handleRect.gameObject.SetActive(false);
            mgr.oxygenValueText = CreateText(hud.transform, "O2Text", "O₂ 100%", 22, Cyan, FontStyle.Bold, new Vector2(-240, 0), new Vector2(130, 44));

            mgr.goldText = CreateText(hud.transform, "GoldText", "Gold: 0", 24, Gold, FontStyle.Bold, new Vector2(230, 0), new Vector2(220, 44));

            var menuBtn = CreateLocButton(hud.transform, "MenuBtn", "btn_menu", BtnOcean, Vector2.zero, new Vector2(130, 46), 20);
            var mbr = menuBtn.GetComponent<RectTransform>();
            mbr.anchorMin = new Vector2(1, 0.5f); mbr.anchorMax = new Vector2(1, 0.5f);
            mbr.pivot = new Vector2(1, 0.5f); mbr.anchoredPosition = new Vector2(-20, 0);
            UnityEventTools.AddPersistentListener(menuBtn.onClick, mgr.ReturnToMenu);

            var touchPad = new GameObject("TouchSwimPad", typeof(RectTransform));
            touchPad.transform.SetParent(canvas.transform, false);
            var tpr = touchPad.GetComponent<RectTransform>();
            tpr.anchorMin = Vector2.zero; tpr.anchorMax = Vector2.one;
            tpr.offsetMin = Vector2.zero; tpr.offsetMax = Vector2.zero;
            mgr.touchPadPanel = touchPad;

            CreateTouchBtn(touchPad.transform, "TouchLeft", "◀", new Vector2(0, 0), new Vector2(110, 120), diver, 0);
            CreateTouchBtn(touchPad.transform, "TouchRight", "▶", new Vector2(0, 0), new Vector2(250, 120), diver, 1);
            CreateTouchBtn(touchPad.transform, "TouchUp", "▲", new Vector2(1, 0), new Vector2(-140, 210), diver, 2);
            CreateTouchBtn(touchPad.transform, "TouchDown", "▼", new Vector2(1, 0), new Vector2(-140, 90), diver, 3);

            var jModal = CreateModalBackdrop(canvas.transform, "JinnTrialModal");
            var jBox = CreatePanel(jModal.transform, "JinnBox", new Vector2(1060, 680), PanelBg);
            mgr.jinnModal = jModal;

            var portraitGo = new GameObject("JinnPortrait", typeof(RectTransform), typeof(Image), typeof(Outline));
            portraitGo.transform.SetParent(jBox.transform, false);
            var pr = portraitGo.GetComponent<RectTransform>();
            pr.anchorMin = new Vector2(0.5f, 0.5f); pr.anchorMax = new Vector2(0.5f, 0.5f);
            pr.anchoredPosition = new Vector2(-340, 20);
            pr.sizeDelta = new Vector2(300, 300);
            var pImg = portraitGo.GetComponent<Image>();
            pImg.sprite = jinnSprite;
            pImg.preserveAspect = true;
            var pOut = portraitGo.GetComponent<Outline>();
            pOut.effectColor = Gold; pOut.effectDistance = new Vector2(3, -3);

            CreateLocText(jBox.transform, "JinnTitle", "jinn_title", 34, Gold, FontStyle.Bold, new Vector2(150, 270), new Vector2(640, 54));
            mgr.jinnProgressText = CreateText(jBox.transform, "Progress", "Riddle 1 / 3  •  Correct: 0", 22, Cyan, FontStyle.Bold, new Vector2(150, 215), new Vector2(640, 38));
            mgr.jinnQuestionText = CreateText(jBox.transform, "Question", "Riddle...", 25, Cream, FontStyle.Italic, new Vector2(150, 110), new Vector2(630, 145));

            mgr.choiceButtons = new Button[3];
            mgr.choiceTexts = new Text[3];
            for (int i = 0; i < 3; i++)
            {
                var cBtn = CreateRawButton(jBox.transform, "Choice_" + i, "Option", BtnOcean, new Vector2(150, -30 - i * 78), new Vector2(600, 62), 23);
                mgr.choiceButtons[i] = cBtn;
                mgr.choiceTexts[i] = cBtn.GetComponentInChildren<Text>();
                UnityEventTools.AddIntPersistentListener(cBtn.onClick, mgr.SelectJinnAnswer, i);
            }

            mgr.jinnFeedbackText = CreateText(jBox.transform, "Feedback", "", 22, Gold, FontStyle.Bold, new Vector2(0, -285), new Vector2(960, 44));
            jModal.SetActive(false);

            var goModal = CreateModalBackdrop(canvas.transform, "GameOverModal");
            var goBox = CreatePanel(goModal.transform, "GameOverBox", new Vector2(760, 430), PanelBg);
            mgr.gameOverModal = goModal;
            CreateLocText(goBox.transform, "Title", "gameover_title", 48, new Color(1f, 0.36f, 0.38f), FontStyle.Bold, new Vector2(0, 125), new Vector2(700, 68));
            mgr.gameOverReasonText = CreateText(goBox.transform, "Reason", "Oxygen empty!", 24, Cream, FontStyle.Normal, new Vector2(0, 22), new Vector2(680, 96));

            var retryBtn = CreateLocButton(goBox.transform, "RetryBtn", "btn_retry", BtnGold, new Vector2(-145, -110), new Vector2(245, 60), 22);
            UnityEventTools.AddPersistentListener(retryBtn.onClick, mgr.RetryLevel);
            var goMenu = CreateLocButton(goBox.transform, "MenuBtn", "btn_menu", BtnOcean, new Vector2(145, -110), new Vector2(245, 60), 22);
            UnityEventTools.AddPersistentListener(goMenu.onClick, mgr.ReturnToMenu);
            goModal.SetActive(false);

            var winModal = CreateModalBackdrop(canvas.transform, "WinModal");
            var winBox = CreatePanel(winModal.transform, "WinBox", new Vector2(820, 470), PanelBg);
            mgr.winModal = winModal;
            mgr.winTitleText = CreateText(winBox.transform, "Title", "TREASURE CLAIMED!", 44, Gold, FontStyle.Bold, new Vector2(0, 150), new Vector2(740, 66));
            mgr.winStarsText = CreateText(winBox.transform, "Stars", "★★★", 56, Gold, FontStyle.Bold, new Vector2(0, 66), new Vector2(400, 74));
            mgr.winStatsText = CreateText(winBox.transform, "Stats", "Jinn Trial: 3/3 | Gold: 500", 24, Cream, FontStyle.Normal, new Vector2(0, -18), new Vector2(740, 56));

            var nextBtn = CreateLocButton(winBox.transform, "NextBtn", isFinal ? "btn_play_again" : "btn_next", BtnGreen, new Vector2(-150, -135), new Vector2(270, 62), 23);
            if (isFinal) UnityEventTools.AddPersistentListener(nextBtn.onClick, mgr.RetryLevel);
            else UnityEventTools.AddPersistentListener(nextBtn.onClick, mgr.LoadNextLevel);

            var winMenu = CreateLocButton(winBox.transform, "MenuBtn", "btn_menu", BtnOcean, new Vector2(150, -135), new Vector2(250, 62), 23);
            UnityEventTools.AddPersistentListener(winMenu.onClick, mgr.ReturnToMenu);
            winModal.SetActive(false);

            return new LevelCtx { scene = scene, manager = mgr, diver = diver };
        }

        private static void SpawnCoin(GameLevelManager mgr, Vector2 pos)
        {
            var go = new GameObject("GoldCoin", typeof(SpriteRenderer), typeof(CircleCollider2D), typeof(GoldCoin));
            go.transform.position = pos;
            go.GetComponent<SpriteRenderer>().sortingOrder = 5;
            var col = go.GetComponent<CircleCollider2D>();
            col.isTrigger = true; col.radius = 0.45f;
            go.GetComponent<GoldCoin>().levelManager = mgr;
        }

        private static void SpawnOxygenVent(GameLevelManager mgr, Vector2 pos)
        {
            var go = new GameObject("OxygenBubbles", typeof(SpriteRenderer), typeof(CircleCollider2D), typeof(OxygenVent));
            go.transform.position = pos;
            go.GetComponent<SpriteRenderer>().sortingOrder = 5;
            var col = go.GetComponent<CircleCollider2D>();
            col.isTrigger = true; col.radius = 0.58f;
            go.GetComponent<OxygenVent>().levelManager = mgr;
        }

        private static void SpawnHazard(GameLevelManager mgr, string name, HazardKind kind, Vector2 pos, float range, float speed)
        {
            SpawnHazard(mgr, null, name, kind, pos, range, speed, 22f);
        }

        private static void SpawnHazard(GameLevelManager mgr, Transform diver, string name, HazardKind kind, Vector2 pos, float range, float speed, float o2Damage)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(SeaHazard));
            go.transform.position = pos;
            var sr = go.GetComponent<SpriteRenderer>();
            switch (kind)
            {
                case HazardKind.Shark: sr.sprite = _sharkSprite; break;
                case HazardKind.SeaMine: sr.sprite = _mineSprite; break;
                case HazardKind.Anglerfish: sr.sprite = _anglerSprite; break;
                default: sr.sprite = _jellySprite; break;
            }
            sr.sortingOrder = 7;

            var col = go.GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            switch (kind)
            {
                case HazardKind.Shark: col.size = new Vector2(2.20f, 0.90f); break;
                case HazardKind.SeaMine: col.size = new Vector2(1.45f, 1.45f); break;
                case HazardKind.Anglerfish: col.size = new Vector2(1.85f, 1.30f); break;
                default: col.size = new Vector2(0.95f, 1.50f); break;
            }

            var h = go.GetComponent<SeaHazard>();
            h.kind = kind;
            h.levelManager = mgr;
            h.diverTarget = diver;
            h.patrolRange = range;
            h.baseSpeed = speed;
            h.oxygenDamage = o2Damage;
        }

        private static void SpawnTreasureChest(GameLevelManager mgr, Vector2 pos)
        {
            var go = new GameObject("SunkenTreasureChest", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(TreasureChest));
            go.transform.position = pos;
            go.transform.localScale = Vector3.one;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = _chestSprite;
            sr.sortingOrder = 6;
            var col = go.GetComponent<BoxCollider2D>();
            col.isTrigger = true; col.size = new Vector2(2.20f, 1.80f);
            var chest = go.GetComponent<TreasureChest>();
            chest.levelManager = mgr;
            mgr.levelChest = chest;
        }

        private static void SpawnChasingMonster(GameLevelManager mgr, Transform diver, Vector2 startPos, float chaseSpeed)
        {
            var go = new GameObject("AbyssalSeaMonster", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(ChasingMonster));
            go.transform.position = startPos;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = _monsterSprite;
            sr.sortingOrder = 12;
            var col = go.GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(3.6f, 2.2f);
            col.offset = new Vector2(0.4f, 0f);
            var m = go.GetComponent<ChasingMonster>();
            m.diverTarget = diver;
            m.levelManager = mgr;
            m.chaseSpeed = chaseSpeed;
        }

        private static void CreateTouchBtn(Transform parent, string name, string label, Vector2 anchor, Vector2 pos, DiverController diver, int dir)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(TouchSwimButton));
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = anchor; r.anchorMax = anchor;
            r.anchoredPosition = pos; r.sizeDelta = new Vector2(105, 105);
            go.GetComponent<Image>().color = new Color(0.06f, 0.16f, 0.26f, 0.72f);
            var tb = go.GetComponent<TouchSwimButton>();
            tb.diver = diver; tb.direction = dir;
            CreateText(go.transform, "Txt", label, 40, Gold, FontStyle.Bold, Vector2.zero, new Vector2(90, 90));
        }

        private static Canvas CreateResponsiveCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var s = go.GetComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920, 1080);
            s.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            s.matchWidthOrHeight = 0.5f;
            return go.GetComponent<Canvas>();
        }

        private static void CreateEventSystem()
        {
            var es = new GameObject("EventSystem", typeof(EventSystem));
            Type t = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (t != null) es.AddComponent(t);
            else es.AddComponent<StandaloneInputModule>();
        }

        private static Image CreateFullScreenImage(Transform parent, string name, Sprite sprite, Color tint)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.sprite = sprite; img.color = tint;
            return img;
        }

        private static GameObject CreateModalBackdrop(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = OverlayBg;
            return go;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(UIPanelSkin), typeof(Shadow));
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(0.5f, 0.5f); r.anchorMax = new Vector2(0.5f, 0.5f);
            r.sizeDelta = size; r.anchoredPosition = Vector2.zero;
            go.GetComponent<Image>().color = color;
            var sh = go.GetComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
            sh.effectDistance = new Vector2(0, -8);
            return go;
        }

        private static Text CreateAnchoredText(Transform parent, string name, string content, int size, Color color, FontStyle style, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 rectSize, TextAnchor align)
        {
            var t = CreateText(parent, name, content, size, color, style, pos, rectSize, align);
            var r = t.GetComponent<RectTransform>();
            r.anchorMin = anchor; r.anchorMax = anchor; r.pivot = pivot; r.anchoredPosition = pos;
            return t;
        }

        private static Text CreateText(Transform parent, string name, string content, int size, Color color, FontStyle style, Vector2 pos, Vector2 rectSize, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(0.5f, 0.5f); r.anchorMax = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = pos; r.sizeDelta = rectSize;
            var t = go.GetComponent<Text>();
            t.font = _font; t.text = content; t.fontSize = size;
            t.color = color; t.fontStyle = style; t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        private static Text CreateLocText(Transform parent, string name, string key, int size, Color color, FontStyle style, Vector2 pos, Vector2 rectSize, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var t = CreateText(parent, name, LocalizationService.Get(key), size, color, style, pos, rectSize, align);
            t.gameObject.AddComponent<LocalizedText>().key = key;
            return t;
        }

        private static Button CreateLocButton(Transform parent, string name, string key, Color bg, Vector2 pos, Vector2 size, int fontSize)
        {
            var b = CreateRawButton(parent, name, LocalizationService.Get(key), bg, pos, size, fontSize);
            b.GetComponentInChildren<Text>().gameObject.AddComponent<LocalizedText>().key = key;
            return b;
        }

        private static Button CreateRawButton(Transform parent, string name, string label, Color bg, Vector2 pos, Vector2 size, int fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(UIButtonJuice), typeof(Shadow));
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(0.5f, 0.5f); r.anchorMax = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = pos; r.sizeDelta = size;
            go.GetComponent<Image>().color = bg;
            var sh = go.GetComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.45f);
            sh.effectDistance = new Vector2(0, -4);
            var t = CreateText(go.transform, "Text", label, fontSize, Cream, FontStyle.Bold, Vector2.zero, size - new Vector2(22, 8));
            t.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.65f);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 14; t.resizeTextMaxSize = fontSize;
            return go.GetComponent<Button>();
        }

        private static Slider CreateSlider(Transform parent, string name, Vector2 pos, Vector2 size, Color fillColor)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Slider));
            root.transform.SetParent(parent, false);
            var r = root.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(0.5f, 0.5f); r.anchorMax = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = pos; r.sizeDelta = size;

            var bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(root.transform, false);
            var bgr = bg.GetComponent<RectTransform>();
            bgr.anchorMin = new Vector2(0, 0.22f); bgr.anchorMax = new Vector2(1, 0.78f);
            bgr.offsetMin = Vector2.zero; bgr.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0.12f, 0.20f, 0.30f, 1f);

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(root.transform, false);
            var far = fillArea.GetComponent<RectTransform>();
            far.anchorMin = new Vector2(0, 0.22f); far.anchorMax = new Vector2(1, 0.78f);
            far.offsetMin = Vector2.zero; far.offsetMax = Vector2.zero;

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            var fr = fill.GetComponent<RectTransform>();
            fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one;
            fr.offsetMin = Vector2.zero; fr.offsetMax = Vector2.zero;
            fill.GetComponent<Image>().color = fillColor;

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(root.transform, false);
            var har = handleArea.GetComponent<RectTransform>();
            har.anchorMin = Vector2.zero; har.anchorMax = Vector2.one;
            har.offsetMin = Vector2.zero; har.offsetMax = Vector2.zero;

            var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(handleArea.transform, false);
            handle.GetComponent<RectTransform>().sizeDelta = new Vector2(22, 32);
            handle.GetComponent<Image>().color = Cream;

            var s = root.GetComponent<Slider>();
            s.fillRect = fr; s.handleRect = handle.GetComponent<RectTransform>();
            s.targetGraphic = handle.GetComponent<Image>();
            s.minValue = 0f; s.maxValue = 1f; s.value = 1f;
            return s;
        }

        private static Sprite LoadSprite(string name, float pixelsPerUnit = 100f)
        {
            string[] guids = AssetDatabase.FindAssets(name + " t:Texture2D");
            if (guids.Length == 0) return null;
            string assetPath = AssetDatabase.GUIDToAssetPath(guids[0]);
            var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp != null && (imp.textureType != TextureImporterType.Sprite || Mathf.Abs(imp.spritePixelsPerUnit - pixelsPerUnit) > 0.1f))
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = pixelsPerUnit;
                imp.alphaIsTransparency = true;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath)) return;
            AssetDatabase.CreateFolder(Path.GetDirectoryName(folderPath).Replace("\\", "/"), Path.GetFileName(folderPath));
        }
    }
}
#endif
