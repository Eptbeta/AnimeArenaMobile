using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using AnimeArena.Core;

namespace AnimeArena.UI
{
    /// <summary>
    /// 9:16 Dikey Portre Mobil Arayüzü çalışma zamanında hatasız ve ölçekli kurar.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        private GameObject _titlePanel;
        private GameObject _hudPanel;
        private GameObject _levelUpPanel;
        private GameObject _pausePanel;
        private GameObject _gameOverPanel;

        private Text _bestRecordText;
        private readonly Dictionary<HeroId, Image> _heroCardBgs = new Dictionary<HeroId, Image>();
        private Text _titleAutoText;
        private Text _hudAutoText;
        private Image _hudAutoBg;
        private Text _pauseAutoText;
        private Text _sfxBtnText;

        private Image _xpFill;
        private Text _xpLabel;
        private Image _hpFill;
        private Text _hpLabel;
        private Text _timeText;
        private Text _killsText;
        private Text _comboText;
        private Image _ultFill;
        private Text _ultBtnText;
        private Image _dashFill;
        private Text _dashBtnText;

        private Text _levelUpHeader;
        private Text _rerollBtnText;
        private Transform _upgradeCardContainer;

        private Text _pauseStatsText;
        private Text _gameOverStatsText;
        private GameObject _newRecordObj;

        private Font _font;

        public FloatingJoystick BuildMobileUI(Canvas canvas)
        {
            _font = RuntimeSpriteFactory.GetDefaultFont();
            RectTransform root = canvas.GetComponent<RectTransform>();

            // 1. Joystick dokunma alanı (ekranın tamamı, butonların arkasında)
            GameObject joyArea = CreatePanel("TouchJoystickArea", root, Color.clear);
            StretchFull(joyArea.GetComponent<RectTransform>());
            var joystick = joyArea.AddComponent<FloatingJoystick>();

            GameObject joyBase = CreateImage("JoyBase", joyArea.transform, RuntimeSpriteFactory.Ring, new Color(1f, 1f, 1f, 0.3f));
            var baseRt = joyBase.GetComponent<RectTransform>();
            baseRt.sizeDelta = new Vector2(180, 180);

            GameObject joyKnob = CreateImage("JoyKnob", joyBase.transform, RuntimeSpriteFactory.SoftCircle, new Color(0.66f, 0.33f, 0.97f, 0.9f));
            var knobRt = joyKnob.GetComponent<RectTransform>();
            knobRt.sizeDelta = new Vector2(78, 78);
            joystick.BaseRect = baseRt;
            joystick.KnobRect = knobRt;

            // 2. Oyun içi HUD
            BuildHud(root);

            // 3. Ana Menü
            BuildTitleScreen(root);

            // 4. Seviye Atlama Kart Ekranı
            BuildLevelUpScreen(root);

            // 5. Duraklatma & Oyun Sonu
            BuildPauseScreen(root);
            BuildGameOverScreen(root);

            return joystick;
        }

        private void BuildHud(RectTransform root)
        {
            _hudPanel = CreatePanel("HUD", root, Color.clear);
            var hrt = _hudPanel.GetComponent<RectTransform>();
            StretchFull(hrt);
            _hudPanel.GetComponent<Image>().raycastTarget = false;

            // Üst XP Çubuğu
            var xpBg = CreatePanel("XpBar", hrt, new Color(0.08f, 0.1f, 0.2f, 0.85f));
            var xpRt = xpBg.GetComponent<RectTransform>();
            xpRt.anchorMin = new Vector2(0.04f, 0.955f);
            xpRt.anchorMax = new Vector2(0.96f, 0.975f);
            xpRt.offsetMin = xpRt.offsetMax = Vector2.zero;

            var xpFillGo = CreatePanel("XpFill", xpRt, new Color(0.45f, 0.48f, 0.98f));
            _xpFill = xpFillGo.GetComponent<Image>();
            _xpFill.type = Image.Type.Filled;
            _xpFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_xpFill.rectTransform);
            _xpLabel = CreateText("XpLabel", xpRt, "SV 1", 20, TextAnchor.MiddleRight, Color.white);
            StretchFull(_xpLabel.rectTransform, -10, 0);

            // Süre & Leş & Kombo
            _timeText = CreateText("TimeText", hrt, "00:00", 30, TextAnchor.MiddleLeft, Color.white);
            AnchorRect(_timeText.rectTransform, 0.04f, 0.905f, 0.30f, 0.945f);
            _killsText = CreateText("KillsText", hrt, "LES: 0", 28, TextAnchor.MiddleLeft, new Color(0.88f, 0.91f, 1f));
            AnchorRect(_killsText.rectTransform, 0.31f, 0.905f, 0.56f, 0.945f);
            _comboText = CreateText("ComboText", hrt, "", 28, TextAnchor.MiddleLeft, new Color(0.99f, 0.88f, 0.28f));
            AnchorRect(_comboText.rectTransform, 0.04f, 0.825f, 0.45f, 0.86f);

            // Sağ Üst: ⚡ OTO & Duraklat
            var autoBtn = CreateButton("HudAutoBtn", hrt, "OTO: ACIK", new Color(0.06f, 0.65f, 0.45f, 0.92f), 24, () => GameManager.Instance.ToggleAutoAbilities());
            AnchorRect(autoBtn.GetComponent<RectTransform>(), 0.58f, 0.90f, 0.82f, 0.948f);
            _hudAutoBg = autoBtn.GetComponent<Image>();
            _hudAutoText = autoBtn.GetComponentInChildren<Text>();

            var pauseBtn = CreateButton("PauseBtn", hrt, "||", new Color(0.14f, 0.17f, 0.3f, 0.92f), 28, () => GameManager.Instance.TogglePause());
            AnchorRect(pauseBtn.GetComponent<RectTransform>(), 0.84f, 0.90f, 0.96f, 0.948f);

            // HP Barı
            var hpBg = CreatePanel("HpBar", hrt, new Color(0.12f, 0.08f, 0.14f, 0.9f));
            AnchorRect(hpBg.GetComponent<RectTransform>(), 0.04f, 0.865f, 0.56f, 0.895f);
            var hpFillGo = CreatePanel("HpFill", hpBg.transform, new Color(0.94f, 0.27f, 0.36f));
            _hpFill = hpFillGo.GetComponent<Image>();
            _hpFill.type = Image.Type.Filled;
            _hpFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_hpFill.rectTransform);
            _hpLabel = CreateText("HpLabel", hpBg.transform, "100 / 100", 22, TextAnchor.MiddleCenter, Color.white);
            StretchFull(_hpLabel.rectTransform);

            // Sağ Alt: Ulti ve Atıl Gösterge / Manuel Butonları
            var ultBtn = CreateButton("UltBtn", hrt, "OTO\nULTI", new Color(0.32f, 0.14f, 0.52f, 0.85f), 22, () => GameManager.Instance.Player?.TriggerUlt(false));
            AnchorRect(ultBtn.GetComponent<RectTransform>(), 0.76f, 0.14f, 0.95f, 0.24f);
            _ultFill = ultBtn.GetComponent<Image>();
            _ultBtnText = ultBtn.GetComponentInChildren<Text>();

            var dashBtn = CreateButton("DashBtn", hrt, "OTO\nATIL", new Color(0.08f, 0.35f, 0.48f, 0.85f), 22, () => GameManager.Instance.Player?.TriggerDash(false));
            AnchorRect(dashBtn.GetComponent<RectTransform>(), 0.76f, 0.03f, 0.95f, 0.13f);
            _dashFill = dashBtn.GetComponent<Image>();
            _dashBtnText = dashBtn.GetComponentInChildren<Text>();
        }

        private void BuildTitleScreen(RectTransform root)
        {
            _titlePanel = CreatePanel("TitleScreen", root, new Color(0.04f, 0.05f, 0.1f, 0.96f));
            var rt = _titlePanel.GetComponent<RectTransform>();
            StretchFull(rt);

            var title = CreateText("Title", rt, "ANIME ARENA", 68, TextAnchor.MiddleCenter, Color.white);
            AnchorRect(title.rectTransform, 0.05f, 0.83f, 0.95f, 0.93f);

            var sub = CreateText("Sub", rt, "UNITY MOBIL v3.0 • TAM OTO YETENEK & ULTI", 22, TextAnchor.MiddleCenter, new Color(0.55f, 0.9f, 0.85f));
            AnchorRect(sub.rectTransform, 0.05f, 0.78f, 0.95f, 0.83f);

            _bestRecordText = CreateText("BestRec", rt, "REKOR: 00:00  •  EN COK: 0 LES", 24, TextAnchor.MiddleCenter, new Color(0.98f, 0.75f, 0.14f));
            AnchorRect(_bestRecordText.rectTransform, 0.05f, 0.72f, 0.95f, 0.77f);

            // 3 Kahraman Kartı
            float top = 0.69f;
            foreach (var h in GameDatabase.Heroes)
            {
                HeroId captured = h.id;
                var cardBtn = CreateButton("Hero_" + h.id, rt, $"{h.displayName}  [{h.tag}]\n{h.description}", new Color(0.11f, 0.13f, 0.24f, 0.96f), 24, () =>
                {
                    GameManager.Instance.SelectHero(captured);
                    HighlightSelectedHero(captured);
                });
                AnchorRect(cardBtn.GetComponent<RectTransform>(), 0.06f, top - 0.125f, 0.94f, top);
                _heroCardBgs[h.id] = cardBtn.GetComponent<Image>();
                top -= 0.14f;
            }
            HighlightSelectedHero(HeroId.Sorcerer);

            var playBtn = CreateButton("PlayBtn", rt, "ARENAYA GIR", new Color(0.52f, 0.25f, 0.92f, 1f), 38, () => GameManager.Instance.StartNewRun());
            AnchorRect(playBtn.GetComponent<RectTransform>(), 0.06f, 0.14f, 0.94f, 0.235f);

            var autoBtn = CreateButton("TitleAutoBtn", rt, "OTO: ACIK", new Color(0.06f, 0.55f, 0.38f, 0.95f), 25, () => GameManager.Instance.ToggleAutoAbilities());
            AnchorRect(autoBtn.GetComponent<RectTransform>(), 0.06f, 0.05f, 0.48f, 0.12f);
            _titleAutoText = autoBtn.GetComponentInChildren<Text>();

            var sfxBtn = CreateButton("SfxBtn", rt, "SES: ACIK", new Color(0.16f, 0.19f, 0.32f, 0.95f), 25, () =>
            {
                bool on = AudioManager.Instance.ToggleSound();
                _sfxBtnText.text = on ? "SES: ACIK" : "SES: KAPALI";
            });
            AnchorRect(sfxBtn.GetComponent<RectTransform>(), 0.52f, 0.05f, 0.94f, 0.12f);
            _sfxBtnText = sfxBtn.GetComponentInChildren<Text>();
        }

        private void HighlightSelectedHero(HeroId selected)
        {
            foreach (var kv in _heroCardBgs)
            {
                var h = GameDatabase.GetHero(kv.Key);
                kv.Value.color = kv.Key == selected
                    ? Color.Lerp(h.primaryColor, new Color(0.14f, 0.12f, 0.28f), 0.45f)
                    : new Color(0.10f, 0.12f, 0.22f, 0.92f);
            }
        }

        private void BuildLevelUpScreen(RectTransform root)
        {
            _levelUpPanel = CreatePanel("LevelUpPanel", root, new Color(0.03f, 0.04f, 0.09f, 0.90f));
            var rt = _levelUpPanel.GetComponent<RectTransform>();
            StretchFull(rt);

            _levelUpHeader = CreateText("LvHeader", rt, "SEVIYE 2 - GUC SEC", 42, TextAnchor.MiddleCenter, new Color(0.45f, 0.92f, 1f));
            AnchorRect(_levelUpHeader.rectTransform, 0.05f, 0.80f, 0.95f, 0.89f);

            var container = CreatePanel("CardList", rt, Color.clear);
            AnchorRect(container.GetComponent<RectTransform>(), 0.06f, 0.20f, 0.94f, 0.78f);
            _upgradeCardContainer = container.transform;

            var rerollBtn = CreateButton("RerollBtn", rt, "KARTLARI YENILE (2)", new Color(0.18f, 0.22f, 0.36f, 0.95f), 26, () => GameManager.Instance.RerollUpgrades());
            AnchorRect(rerollBtn.GetComponent<RectTransform>(), 0.16f, 0.10f, 0.84f, 0.17f);
            _rerollBtnText = rerollBtn.GetComponentInChildren<Text>();
        }

        private void BuildPauseScreen(RectTransform root)
        {
            _pausePanel = CreatePanel("PausePanel", root, new Color(0.03f, 0.04f, 0.09f, 0.90f));
            var rt = _pausePanel.GetComponent<RectTransform>();
            StretchFull(rt);

            var header = CreateText("PHeader", rt, "DURAKLATILDI", 48, TextAnchor.MiddleCenter, Color.white);
            AnchorRect(header.rectTransform, 0.05f, 0.74f, 0.95f, 0.83f);

            _pauseStatsText = CreateText("PStats", rt, "", 28, TextAnchor.MiddleCenter, new Color(0.82f, 0.86f, 0.96f));
            AnchorRect(_pauseStatsText.rectTransform, 0.08f, 0.58f, 0.92f, 0.72f);

            var resumeBtn = CreateButton("ResumeBtn", rt, "DEVAM ET", new Color(0.52f, 0.25f, 0.92f, 1f), 32, () => GameManager.Instance.TogglePause());
            AnchorRect(resumeBtn.GetComponent<RectTransform>(), 0.12f, 0.45f, 0.88f, 0.54f);

            var autoBtn = CreateButton("PauseAutoBtn", rt, "TAM OTO: ACIK", new Color(0.06f, 0.55f, 0.38f, 0.95f), 26, () => GameManager.Instance.ToggleAutoAbilities());
            AnchorRect(autoBtn.GetComponent<RectTransform>(), 0.12f, 0.34f, 0.88f, 0.42f);
            _pauseAutoText = autoBtn.GetComponentInChildren<Text>();

            var restartBtn = CreateButton("RestartBtn", rt, "YENIDEN BASLA", new Color(0.16f, 0.19f, 0.32f, 0.95f), 26, () => GameManager.Instance.StartNewRun());
            AnchorRect(restartBtn.GetComponent<RectTransform>(), 0.12f, 0.23f, 0.88f, 0.31f);

            var menuBtn = CreateButton("MenuBtn", rt, "ANA MENU", new Color(0.24f, 0.12f, 0.18f, 0.92f), 26, () => GameManager.Instance.ReturnToTitle());
            AnchorRect(menuBtn.GetComponent<RectTransform>(), 0.12f, 0.12f, 0.88f, 0.20f);
        }

        private void BuildGameOverScreen(RectTransform root)
        {
            _gameOverPanel = CreatePanel("GameOverPanel", root, new Color(0.05f, 0.03f, 0.08f, 0.93f));
            var rt = _gameOverPanel.GetComponent<RectTransform>();
            StretchFull(rt);

            var header = CreateText("GOHeader", rt, "SAVAS BITTI", 52, TextAnchor.MiddleCenter, new Color(0.98f, 0.44f, 0.52f));
            AnchorRect(header.rectTransform, 0.05f, 0.74f, 0.95f, 0.84f);

            _gameOverStatsText = CreateText("GOStats", rt, "", 30, TextAnchor.MiddleCenter, Color.white);
            AnchorRect(_gameOverStatsText.rectTransform, 0.08f, 0.52f, 0.92f, 0.71f);

            var recText = CreateText("NewRec", rt, "* YENI REKOR! *", 34, TextAnchor.MiddleCenter, new Color(0.98f, 0.75f, 0.14f));
            AnchorRect(recText.rectTransform, 0.10f, 0.43f, 0.90f, 0.50f);
            _newRecordObj = recText.gameObject;

            var retryBtn = CreateButton("RetryBtn", rt, "TEKRAR OYNA", new Color(0.52f, 0.25f, 0.92f, 1f), 34, () => GameManager.Instance.StartNewRun());
            AnchorRect(retryBtn.GetComponent<RectTransform>(), 0.12f, 0.29f, 0.88f, 0.39f);

            var menuBtn = CreateButton("GOMenuBtn", rt, "KARAKTER DEGISTIR", new Color(0.16f, 0.19f, 0.32f, 0.95f), 26, () => GameManager.Instance.ReturnToTitle());
            AnchorRect(menuBtn.GetComponent<RectTransform>(), 0.12f, 0.17f, 0.88f, 0.26f);
        }

        public void ShowTitle()
        {
            _titlePanel.SetActive(true);
            _hudPanel.SetActive(false);
            _levelUpPanel.SetActive(false);
            _pausePanel.SetActive(false);
            _gameOverPanel.SetActive(false);
        }

        public void ShowPlaying()
        {
            _titlePanel.SetActive(false);
            _hudPanel.SetActive(true);
            HideModals();
        }

        public void HideModals()
        {
            _levelUpPanel.SetActive(false);
            _pausePanel.SetActive(false);
            _gameOverPanel.SetActive(false);
        }

        public void ShowLevelUp(int level, int rerolls, List<UpgradeChoice> choices)
        {
            _levelUpHeader.text = $"SEVIYE {level} — GUC SEC";
            _rerollBtnText.text = $"KARTLARI YENILE ({rerolls})";
            for (int i = _upgradeCardContainer.childCount - 1; i >= 0; i--)
                Destroy(_upgradeCardContainer.GetChild(i).gameObject);

            float slotH = 0.30f;
            for (int i = 0; i < choices.Count; i++)
            {
                int captured = i;
                var c = choices[i];
                Color bg = c.IsEvolution ? new Color(0.55f, 0.32f, 0.05f, 0.98f) : new Color(0.12f, 0.14f, 0.26f, 0.96f);
                var btn = CreateButton("Choice_" + i, _upgradeCardContainer, $"[{c.Badge}]  {c.Title}\n{c.Description}", bg, 25, () => GameManager.Instance.ApplyUpgrade(captured));
                float yMax = 1f - i * (slotH + 0.04f);
                AnchorRect(btn.GetComponent<RectTransform>(), 0f, yMax - slotH, 1f, yMax);

                if (c.Icon != null)
                {
                    var iconGo = CreateImage("Icon", btn.transform, c.Icon, Color.white);
                    var iconImg = iconGo.GetComponent<Image>();
                    iconImg.preserveAspect = true;
                    AnchorRect(iconGo.GetComponent<RectTransform>(), 0.03f, 0.14f, 0.23f, 0.86f);

                    var label = btn.GetComponentInChildren<Text>();
                    if (label != null)
                    {
                        label.alignment = TextAnchor.MiddleLeft;
                        AnchorRect(label.rectTransform, 0.26f, 0.08f, 0.96f, 0.92f);
                    }
                }
            }
            _levelUpPanel.SetActive(true);
        }

        public void ShowPause(GameManager gm)
        {
            _pauseStatsText.text = $"Sure: {FormatTime(gm.RunTime)}   |   Les: {gm.Kills}\nSeviye: {gm.Level}   |   Hasar: {gm.TotalDamage:0}";
            _pausePanel.SetActive(true);
        }

        public void ShowGameOver(GameManager gm, bool isNewRecord)
        {
            _gameOverStatsText.text = $"Sure: {FormatTime(gm.RunTime)}\nLes: {gm.Kills}\nSeviye: {gm.Level}  |  En Iyi Kombo: x{gm.MaxCombo}";
            _newRecordObj.SetActive(isNewRecord);
            _gameOverPanel.SetActive(true);
        }

        public void RefreshTitleRecords(float bestTime, int bestKills)
        {
            if (_bestRecordText != null)
                _bestRecordText.text = $"REKOR: {FormatTime(bestTime)}  •  EN COK: {bestKills} LES";
        }

        public void SyncAutoButtons(bool autoOn)
        {
            if (_hudAutoText != null) _hudAutoText.text = autoOn ? "OTO: ACIK" : "MANUEL";
            if (_hudAutoBg != null) _hudAutoBg.color = autoOn ? new Color(0.06f, 0.65f, 0.45f, 0.92f) : new Color(0.22f, 0.24f, 0.34f, 0.92f);
            if (_titleAutoText != null) _titleAutoText.text = autoOn ? "OTO: ACIK" : "OTO: KAPALI";
            if (_pauseAutoText != null) _pauseAutoText.text = autoOn ? "TAM OTO (ULTI+ATIL): ACIK" : "TAM OTO (ULTI+ATIL): KAPALI";
            if (_ultBtnText != null) _ultBtnText.text = autoOn ? "OTO\nULTI" : "ULTI";
            if (_dashBtnText != null) _dashBtnText.text = autoOn ? "OTO\nATIL" : "ATIL";
        }

        public void UpdateHud(GameManager gm)
        {
            if (gm.Player == null) return;
            _xpFill.fillAmount = Mathf.Clamp01(gm.Xp / gm.XpNext);
            _xpLabel.text = "SV " + gm.Level;
            _hpFill.fillAmount = Mathf.Clamp01(gm.Player.CurrentHp / gm.Player.MaxHp);
            _hpLabel.text = $"{gm.Player.CurrentHp:0} / {gm.Player.MaxHp:0}";
            _timeText.text = FormatTime(gm.RunTime);
            _killsText.text = "LES: " + gm.Kills;
            _comboText.text = gm.Combo >= 5 ? "KOMBO x" + gm.Combo : "";

            float ultPct = gm.Player.UltCharge / 100f;
            _ultFill.color = ultPct >= 0.99f ? new Color(0.75f, 0.32f, 0.98f, 0.95f) : new Color(0.22f, 0.12f, 0.38f, 0.55f + ultPct * 0.35f);
            float dashReady = 1f - Mathf.Clamp01(gm.Player.DashCooldownRemaining / gm.Player.DashMaxCooldown);
            _dashFill.color = new Color(0.08f, 0.35f, 0.48f, 0.45f + dashReady * 0.45f);
        }

        private static string FormatTime(float sec)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(sec));
            return $"{s / 60:00}:{s % 60:00}";
        }

        // ---- UI Yardımcıları ----
        private GameObject CreatePanel(string name, Transform parent, Color col)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = col;
            return go;
        }

        private GameObject CreateImage(string name, Transform parent, Sprite sprite, Color col)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = col;
            img.raycastTarget = false;
            return go;
        }

        private Text CreateText(string name, Transform parent, string text, int size, TextAnchor align, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.font = _font;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            t.fontStyle = FontStyle.Bold;
            t.raycastTarget = false;
            return t;
        }

        private Button CreateButton(string name, Transform parent, string label, Color bg, int fontSize, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = bg;
            var btn = go.GetComponent<Button>();
            btn.onClick.AddListener(onClick);
            var txt = CreateText("Label", go.transform, label, fontSize, TextAnchor.MiddleCenter, Color.white);
            StretchFull(txt.rectTransform, 14, 8);
            return btn;
        }

        private static void StretchFull(RectTransform rt, float padX = 0f, float padY = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padX, padY);
            rt.offsetMax = new Vector2(-padX, -padY);
        }

        private static void AnchorRect(RectTransform rt, float xMin, float yMin, float xMax, float yMax)
        {
            rt.anchorMin = new Vector2(xMin, yMin);
            rt.anchorMax = new Vector2(xMax, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
