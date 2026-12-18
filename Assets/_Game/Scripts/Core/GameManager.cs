using System.Collections.Generic;
using UnityEngine;
using AnimeArena.Player;
using AnimeArena.Combat;
using AnimeArena.UI;

namespace AnimeArena.Core
{
    public enum GameState { Title, Playing, LevelUp, Paused, GameOver }

    public class UpgradeChoice
    {
        public bool IsEvolution;
        public bool IsPassive;
        public SkillId SkillId;
        public PassiveId PassiveId;
        public string Title;
        public string Badge;
        public string Description;
        public Color Accent;
        public Sprite Icon;
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public AssetRegistry Assets;
        public GameState State { get; private set; } = GameState.Title;
        public PlayerController Player { get; private set; }
        public SkillSystem Skills { get; private set; }
        public readonly List<EnemyController> ActiveEnemies = new List<EnemyController>();

        public HeroId SelectedHero { get; private set; } = HeroId.Sorcerer;
        public bool AutoAbilitiesEnabled { get; private set; } = true;
        public bool IsTimeStopped => _timeStopTimer > 0f;

        public float RunTime { get; private set; }
        public int Level { get; private set; } = 1;
        public float Xp { get; private set; }
        public float XpNext { get; private set; } = 38f;
        public int Kills { get; private set; }
        public int Combo { get; private set; }
        public int MaxCombo { get; private set; }
        public float TotalDamage { get; private set; }
        public int RerollsLeft { get; private set; } = 2;

        private UIManager _ui;
        private FloatingJoystick _joystick;
        private Camera _cam;
        private Transform _groundTransform;
        private float _groundTileScale = 4f;
        private int _debugEnemyLogCount;

        private float _spawnTimer;
        private float _nextBossTime = 75f;
        private int _bossIndex;
        private float _comboTimer;
        private float _timeStopTimer;
        private float _shakeTimer;
        private float _shakeIntensity;
        private List<UpgradeChoice> _currentChoices = new List<UpgradeChoice>();

        private const string PrefAuto = "AnimeArena_AutoAll";
        private const string PrefBestKills = "AnimeArena_BestKills";
        private const string PrefBestTime = "AnimeArena_BestTime";

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            AutoAbilitiesEnabled = PlayerPrefs.GetInt(PrefAuto, 1) == 1;
        }

        public void BindSystems(UIManager ui, FloatingJoystick joystick, Camera cam, AssetRegistry assets)
        {
            _ui = ui;
            _joystick = joystick;
            _cam = cam;
            Assets = assets;
            AudioManager.Instance?.SetRegistry(assets);
            SetupInfiniteGround();
            _ui.RefreshTitleRecords(PlayerPrefs.GetFloat(PrefBestTime, 0f), PlayerPrefs.GetInt(PrefBestKills, 0));
            _ui.SyncAutoButtons(AutoAbilitiesEnabled);
            _ui.ShowTitle();
        }

        private void SetupInfiniteGround()
        {
            if (_groundTransform != null) Destroy(_groundTransform.gameObject);

            var groundGo = new GameObject("ArenaGround");
            groundGo.transform.position = new Vector3(0f, 0f, 5f);
            var sr = groundGo.AddComponent<SpriteRenderer>();

            Texture2D tex = (Assets != null && Assets.groundTileTexture != null)
                ? Assets.groundTileTexture
                : RuntimeSpriteFactory.DefaultGroundTex;
            tex.wrapMode = TextureWrapMode.Repeat;

            _groundTileScale = (Assets != null && Assets.groundTileScale > 0.5f) ? Assets.groundTileScale : 4f;
            float ppu = Mathf.Max(1f, tex.width / _groundTileScale);
            Sprite tileSprite = Sprite.Create(
                tex,
                new Rect(0f, 0f, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                ppu,
                0,
                SpriteMeshType.FullRect
            );

            sr.sprite = tileSprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = new Vector2(_groundTileScale * 14f, _groundTileScale * 14f);
            sr.color = Color.white;
            sr.sortingOrder = -100;

            Shader sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            if (sh != null) sr.sharedMaterial = new Material(sh);

            _groundTransform = groundGo.transform;
            Debug.Log($"[AnimeArena][Ground] tex={tex.name} ({tex.width}x{tex.height}) tileScale={_groundTileScale} sortingOrder={sr.sortingOrder} shader={(sh != null ? sh.name : "default")}");
        }

        public void SelectHero(HeroId id)
        {
            SelectedHero = id;
        }

        public void ToggleAutoAbilities()
        {
            AutoAbilitiesEnabled = !AutoAbilitiesEnabled;
            PlayerPrefs.SetInt(PrefAuto, AutoAbilitiesEnabled ? 1 : 0);
            PlayerPrefs.Save();
            _ui?.SyncAutoButtons(AutoAbilitiesEnabled);
            if (State == GameState.Playing && Player != null)
            {
                FloatingTextBehaviour.Spawn(
                    Player.transform.position + Vector3.up * 0.7f,
                    AutoAbilitiesEnabled ? "TAM OTO AÇIK" : "MANUEL MOD",
                    AutoAbilitiesEnabled ? new Color(0.20f, 0.83f, 0.60f) : Color.gray,
                    0.12f
                );
            }
        }

        public void StartNewRun()
        {
            ClearWorldEntities();
            var hero = GameDatabase.GetHero(SelectedHero);

            var playerGo = new GameObject("Player_" + hero.id);
            Player = playerGo.AddComponent<PlayerController>();
            Skills = playerGo.AddComponent<SkillSystem>();
            Player.Initialize(hero, _joystick, Assets);
            Skills.Initialize(Player, hero.starterSkill);

            RunTime = 0f;
            Level = 1;
            Xp = 0f;
            XpNext = 38f;
            Kills = 0;
            Combo = 0;
            MaxCombo = 0;
            TotalDamage = 0f;
            RerollsLeft = 2;
            _spawnTimer = 0.2f;
            _nextBossTime = 75f;
            _bossIndex = 0;
            _timeStopTimer = 0f;
            _debugEnemyLogCount = 0;

            State = GameState.Playing;
            AudioManager.Instance?.StartBgm();
            _ui.ShowPlaying();
            _ui.SyncAutoButtons(AutoAbilitiesEnabled);

            for (int i = 0; i < 6; i++) SpawnEnemy(EnemyId.CurseSlime);
        }

        private void ClearWorldEntities()
        {
            foreach (var e in ActiveEnemies) if (e != null) Destroy(e.gameObject);
            ActiveEnemies.Clear();
            if (Player != null) Destroy(Player.gameObject);
            foreach (var p in FindObjectsOfType<ProjectileBehaviour>()) Destroy(p.gameObject);
            foreach (var g in FindObjectsOfType<XpGemBehaviour>()) Destroy(g.gameObject);
            foreach (var v in FindObjectsOfType<VisualEffectBehaviour>()) Destroy(v.gameObject);
        }

        private void Update()
        {
            if (State != GameState.Playing || Player == null) return;

            float dt = Time.deltaTime;
            RunTime += dt;

            if (_timeStopTimer > 0f) _timeStopTimer = Mathf.Max(0f, _timeStopTimer - dt);
            if (_comboTimer > 0f)
            {
                _comboTimer -= dt;
                if (_comboTimer <= 0f) Combo = 0;
            }

            // Kamera takibi + sonsuz zemin kaydırma
            Vector3 targetCam = new Vector3(Player.transform.position.x, Player.transform.position.y, -10f);
            Vector3 smooth = Vector3.Lerp(_cam.transform.position, targetCam, Mathf.Min(1f, dt * 8.5f));
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= dt;
                smooth += (Vector3)(Random.insideUnitCircle * _shakeIntensity);
            }
            _cam.transform.position = smooth;

            if (_groundTransform != null)
            {
                float sx = Mathf.Floor(smooth.x / _groundTileScale) * _groundTileScale;
                float sy = Mathf.Floor(smooth.y / _groundTileScale) * _groundTileScale;
                _groundTransform.position = new Vector3(sx, sy, 5f);
            }

            // Dalga & Boss üretimi
            if (RunTime >= _nextBossTime)
            {
                SpawnBoss();
                _nextBossTime += 85f;
            }

            _spawnTimer -= dt;
            int cap = Mathf.Min(90, 18 + Mathf.FloorToInt(RunTime * 0.7f));
            if (_spawnTimer <= 0f && ActiveEnemies.Count < cap)
            {
                _spawnTimer = Mathf.Max(0.28f, 1.12f - RunTime / 190f);
                int batch = 1 + (RunTime > 45f ? 1 : 0) + (RunTime > 110f ? 1 : 0);
                for (int i = 0; i < batch; i++)
                {
                    float r = Random.value;
                    if (RunTime > 55f && r < 0.16f) SpawnEnemy(EnemyId.SoulArcher);
                    else if (RunTime > 30f && r < 0.34f) SpawnEnemy(EnemyId.CrimsonOni);
                    else if (RunTime > 12f && r < 0.62f) SpawnEnemy(EnemyId.ShadowNinja);
                    else SpawnEnemy(EnemyId.CurseSlime);
                }
            }

            _ui.UpdateHud(this);
        }

        private void SpawnEnemy(EnemyId id)
        {
            var def = GameDatabase.Enemies[id];
            float ang = Random.Range(0f, Mathf.PI * 2f);
            float dist = _cam.orthographicSize * 1.45f;
            Vector3 pos = Player.transform.position + new Vector3(Mathf.Cos(ang) * dist, Mathf.Sin(ang) * dist, 0f);
            var e = EnemyController.Spawn(def, pos, 1f + RunTime / 145f, Assets);
            ActiveEnemies.Add(e);
            LogEnemySpawnDebug(e);
        }

        private void SpawnBoss()
        {
            EnemyId id = (_bossIndex % 2 == 0) ? EnemyId.BossKing : EnemyId.BossTitan;
            _bossIndex++;
            var def = GameDatabase.Enemies[id];
            Vector3 pos = Player.transform.position + new Vector3(Random.Range(-2f, 2f), _cam.orthographicSize * 1.25f, 0f);
            var boss = EnemyController.Spawn(def, pos, 1f + (_bossIndex - 1) * 0.55f, Assets);
            ActiveEnemies.Add(boss);
            LogEnemySpawnDebug(boss);
            AudioManager.Instance?.PlayTimeStop();
            ShakeCamera(0.3f, 0.25f);
            FloatingTextBehaviour.Spawn(Player.transform.position + Vector3.up * 2f, "BOSS: " + def.displayName, def.color, 0.16f);
        }

        private void LogEnemySpawnDebug(EnemyController e)
        {
            if (e == null || (!e.IsBoss && _debugEnemyLogCount >= 6)) return;
            _debugEnemyLogCount++;
            var esr = e.GetComponent<SpriteRenderer>();
            string spName = (esr != null && esr.sprite != null) ? esr.sprite.name : "NULL";
            string bounds = esr != null ? esr.bounds.size.ToString("F2") : "N/A";
            int order = esr != null ? esr.sortingOrder : -999;
            Debug.Log($"[AnimeArena][Spawn] Enemy={e.name} sprite={spName} worldBounds={bounds} sortingOrder={order} pos={e.transform.position:F2}");
        }

        public EnemyController FindNearestEnemy(Vector3 from, float maxDist, HashSet<EnemyController> exclude = null)
        {
            EnemyController best = null;
            float bestSqr = maxDist * maxDist;
            for (int i = 0; i < ActiveEnemies.Count; i++)
            {
                var e = ActiveEnemies[i];
                if (e == null || e.IsDead) continue;
                if (exclude != null && exclude.Contains(e)) continue;
                float sqr = (e.transform.position - from).sqrMagnitude;
                if (sqr < bestSqr) { bestSqr = sqr; best = e; }
            }
            return best;
        }

        public void RecordDamage(float dmg) => TotalDamage += dmg;

        public void OnEnemyKilled(EnemyController e, float xp)
        {
            ActiveEnemies.Remove(e);
            Kills++;
            Combo++;
            _comboTimer = 3.2f;
            if (Combo > MaxCombo) MaxCombo = Combo;

            Player?.AddUltCharge(e.IsBoss ? 45f : 3.2f);
            if (e.IsBoss)
            {
                ShakeCamera(0.35f, 0.3f);
                Player?.Heal(30f);
                for (int i = 0; i < 8; i++)
                    XpGemBehaviour.Spawn(e.transform.position + (Vector3)(Random.insideUnitCircle * 1.2f), xp / 8f, new Color(0.98f, 0.75f, 0.14f));
            }
            else
            {
                XpGemBehaviour.Spawn(e.transform.position, xp, xp >= 24f ? new Color(0.75f, 0.52f, 0.99f) : new Color(0.13f, 0.83f, 0.93f));
            }
        }

        public void AddXp(float rawXp)
        {
            if (Player == null) return;
            Xp += rawXp * Player.GetXpMultiplier();
            AudioManager.Instance?.PlayXp(Combo);
            if (Xp >= XpNext)
            {
                Xp -= XpNext;
                Level++;
                XpNext = Mathf.Round(XpNext * 1.24f + 16f);
                OpenLevelUp();
            }
        }

        public void TriggerTimeStop(float seconds)
        {
            _timeStopTimer = Mathf.Max(_timeStopTimer, seconds);
            AudioManager.Instance?.PlayTimeStop();
            ShakeCamera(0.25f, 0.2f);
        }

        public void ShakeCamera(float duration, float intensity)
        {
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
        }

        private void OpenLevelUp()
        {
            State = GameState.LevelUp;
            AudioManager.Instance?.PlayLevelUp();
            _currentChoices = RollUpgradeChoices();
            if (_currentChoices.Count == 0)
            {
                Player.Heal(35f);
                State = GameState.Playing;
                return;
            }
            _ui.ShowLevelUp(Level, RerollsLeft, _currentChoices);
        }

        public void RerollUpgrades()
        {
            if (RerollsLeft <= 0 || State != GameState.LevelUp) return;
            RerollsLeft--;
            _currentChoices = RollUpgradeChoices();
            _ui.ShowLevelUp(Level, RerollsLeft, _currentChoices);
        }

        public void ApplyUpgrade(int index)
        {
            if (index < 0 || index >= _currentChoices.Count) return;
            var c = _currentChoices[index];
            if (c.IsEvolution) Skills.EvolveSkill(c.SkillId);
            else if (c.IsPassive) Player.AddPassive(c.PassiveId);
            else Skills.AddOrUpgradeSkill(c.SkillId);

            State = GameState.Playing;
            _ui.HideModals();
        }

        private List<UpgradeChoice> RollUpgradeChoices()
        {
            var pool = new List<UpgradeChoice>();

            // Evrimler öncelikli
            foreach (var kv in Skills.Levels)
            {
                var def = GameDatabase.Skills[kv.Key];
                if (def.hasEvolution && kv.Value >= def.maxLevel && Player.GetPassiveLevel(def.evoPassive) >= 1 && !Skills.IsEvolved(kv.Key))
                {
                    pool.Add(new UpgradeChoice
                    {
                        IsEvolution = true, SkillId = kv.Key, Title = def.evoName,
                        Badge = "EVRİM!", Description = def.evoDescription,
                        Accent = new Color(0.98f, 0.75f, 0.14f),
                        Icon = Assets != null ? Assets.GetSkillIcon(kv.Key) : null
                    });
                }
            }

            foreach (var def in GameDatabase.Skills.Values)
            {
                int lv = Skills.GetLevel(def.id);
                if (lv < def.maxLevel && (lv > 0 || Skills.Levels.Count < 6))
                {
                    pool.Add(new UpgradeChoice
                    {
                        SkillId = def.id, Title = def.displayName,
                        Badge = lv == 0 ? "YENİ GÜÇ" : "SV " + (lv + 1),
                        Description = def.description, Accent = def.color,
                        Icon = Assets != null ? Assets.GetSkillIcon(def.id) : null
                    });
                }
            }

            foreach (var def in GameDatabase.Passives.Values)
            {
                int lv = Player.GetPassiveLevel(def.id);
                if (lv < def.maxLevel && (lv > 0 || Player.Passives.Count < 6))
                {
                    pool.Add(new UpgradeChoice
                    {
                        IsPassive = true, PassiveId = def.id, Title = def.displayName,
                        Badge = "PASİF SV " + (lv + 1), Description = def.description, Accent = def.color
                    });
                }
            }

            var picked = new List<UpgradeChoice>();
            var evo = pool.Find(x => x.IsEvolution);
            if (evo != null) { picked.Add(evo); pool.Remove(evo); }

            while (picked.Count < 3 && pool.Count > 0)
            {
                int r = Random.Range(0, pool.Count);
                picked.Add(pool[r]);
                pool.RemoveAt(r);
            }
            return picked;
        }

        public void TogglePause()
        {
            if (State == GameState.Playing)
            {
                State = GameState.Paused;
                _ui.ShowPause(this);
            }
            else if (State == GameState.Paused)
            {
                State = GameState.Playing;
                _ui.HideModals();
            }
        }

        public void ReturnToTitle()
        {
            AudioManager.Instance?.StopBgm();
            ClearWorldEntities();
            State = GameState.Title;
            _ui.RefreshTitleRecords(PlayerPrefs.GetFloat(PrefBestTime, 0f), PlayerPrefs.GetInt(PrefBestKills, 0));
            _ui.ShowTitle();
        }

        public void TriggerGameOver()
        {
            State = GameState.GameOver;
            AudioManager.Instance?.StopBgm();
            bool isNew = false;
            int bestK = PlayerPrefs.GetInt(PrefBestKills, 0);
            float bestT = PlayerPrefs.GetFloat(PrefBestTime, 0f);
            if (Kills > bestK || (Kills == bestK && RunTime > bestT))
            {
                isNew = true;
                PlayerPrefs.SetInt(PrefBestKills, Mathf.Max(bestK, Kills));
                PlayerPrefs.SetFloat(PrefBestTime, Mathf.Max(bestT, RunTime));
                PlayerPrefs.Save();
            }
            _ui.ShowGameOver(this, isNew);
        }
    }
}
