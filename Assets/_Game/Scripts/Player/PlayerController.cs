using System.Collections.Generic;
using UnityEngine;
using AnimeArena.Core;
using AnimeArena.Combat;
using AnimeArena.UI;

namespace AnimeArena.Player
{
    /// <summary>
    /// Oyuncu hareketi, FloatingJoystick + Klavye girişi,
    /// KOŞULSUZ TAM OTO ULTİ (%100 dolduğu an anında tetiklenir) ve
    /// TAM OTO ATILIM (Shunpo) sistemlerini yönetir.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        public HeroDefinition Hero { get; private set; }
        public float MaxHp { get; private set; }
        public float CurrentHp { get; private set; }
        public float Radius => 0.44f;

        public float UltCharge { get; private set; }
        public float DashCooldownRemaining { get; private set; }
        public float DashMaxCooldown => Mathf.Max(1.3f, 2.8f * (1f - GetPassiveLevel(PassiveId.HasteBoots) * 0.08f));
        public Vector2 AimDirection { get; private set; } = Vector2.right;

        public readonly Dictionary<PassiveId, int> Passives = new Dictionary<PassiveId, int>();

        private SpriteRenderer _sr;
        private Transform _ultRingTransform;
        private SpriteRenderer _ultRingSr;
        private FloatingJoystick _joystick;

        private float _invulnTimer;
        private float _hitFlashTimer;
        private float _dashTimer;
        private Vector2 _dashDir = Vector2.right;
        private Color _baseColor = Color.white;

        public void Initialize(HeroDefinition hero, FloatingJoystick joystick, AssetRegistry assets)
        {
            Hero = hero;
            _joystick = joystick;
            MaxHp = hero.maxHp;
            CurrentHp = hero.maxHp;
            UltCharge = 40f;
            DashCooldownRemaining = 0.9f;
            Passives.Clear();
            transform.position = Vector3.zero;

            _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();

            Sprite custom = assets != null ? assets.GetHeroSprite(hero.id) : null;
            bool validCustom = custom != null && custom.texture != null && custom.rect.width > 1f && custom.rect.height > 1f;
            if (validCustom)
            {
                _sr.sprite = custom;
                _baseColor = Color.white;
            }
            else
            {
                _sr.sprite = RuntimeSpriteFactory.OutlinedDisc;
                _baseColor = hero.primaryColor;
            }
            _sr.color = _baseColor;
            _sr.sortingOrder = 12;
            transform.localScale = Vector3.one * 1.15f;

            Debug.Log($"[AnimeArena][Spawn] Hero={hero.displayName} ({hero.id}) sprite={(_sr.sprite != null ? _sr.sprite.name : "NULL")} worldBounds={_sr.bounds.size:F2} sortingOrder={_sr.sortingOrder} pos={transform.position:F2}");

            SetupUnderfootRing(hero.accentColor);
        }

        private void SetupUnderfootRing(Color color)
        {
            if (_ultRingTransform != null) Destroy(_ultRingTransform.gameObject);
            var ringGo = new GameObject("UltEnergyRing");
            ringGo.transform.SetParent(transform, false);
            ringGo.transform.localPosition = new Vector3(0f, -0.42f, 0f);
            ringGo.transform.localScale = new Vector3(1.15f, 0.42f, 1f);
            _ultRingTransform = ringGo.transform;
            _ultRingSr = ringGo.AddComponent<SpriteRenderer>();
            _ultRingSr.sprite = RuntimeSpriteFactory.Ring;
            _ultRingSr.color = color;
            _ultRingSr.sortingOrder = 4;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing) return;

            float dt = Time.deltaTime;

            // Pasif ulti dolumu: Etrafta az düşman olsa bile bar sürekli dolar
            UltCharge = Mathf.Min(100f, UltCharge + dt * 3.8f);

            if (DashCooldownRemaining > 0f) DashCooldownRemaining = Mathf.Max(0f, DashCooldownRemaining - dt);
            if (_invulnTimer > 0f) _invulnTimer -= dt;
            if (_hitFlashTimer > 0f)
            {
                _hitFlashTimer -= dt * 4f;
                _sr.color = Color.Lerp(_baseColor, Color.white, Mathf.Clamp01(_hitFlashTimer));
            }

            // 1) KOMPLE AKTİF OTO ULTİ: %100 dolduğu AN koşulsuz patlat!
            if (gm.AutoAbilitiesEnabled && UltCharge >= 100f)
            {
                TriggerUlt(true);
            }

            // 2) OTO ATILIM (SHUNPO): Süresi dolduğu an otomatik aktifleşir!
            if (gm.AutoAbilitiesEnabled && DashCooldownRemaining <= 0f && _dashTimer <= 0f)
            {
                TriggerDash(true);
            }

            Vector2 input = ReadMoveInput();
            if (input.sqrMagnitude > 0.01f)
            {
                AimDirection = input.normalized;
                if (Mathf.Abs(input.x) > 0.05f) _sr.flipX = input.x < 0f;
            }

            float moveSpeed = GetMoveSpeed();
            if (_dashTimer > 0f)
            {
                _dashTimer -= dt;
                transform.position += (Vector3)(_dashDir * (moveSpeed * 2.95f * dt));
            }
            else
            {
                transform.position += (Vector3)(input * (moveSpeed * dt));
            }

            UpdateUnderfootRing();
            HandleKeyboardShortcuts();
        }

        private Vector2 ReadMoveInput()
        {
            if (_joystick != null && _joystick.IsActive) return _joystick.Direction;

            Vector2 v = Vector2.zero;
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) v.x -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) v.x += 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v.y += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v.y -= 1f;
#endif
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }

        private void HandleKeyboardShortcuts()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.LeftShift)) TriggerDash(false);
            if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.E)) TriggerUlt(false);
            if (Input.GetKeyDown(KeyCode.T)) GameManager.Instance.ToggleAutoAbilities();
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)) GameManager.Instance.TogglePause();
#endif
        }

        private void UpdateUnderfootRing()
        {
            if (_ultRingSr == null) return;
            float frac = UltCharge / 100f;
            float pulse = frac >= 0.99f ? (1f + Mathf.Sin(Time.time * 14f) * 0.1f) : Mathf.Lerp(0.55f, 1.15f, frac);
            _ultRingTransform.localScale = new Vector3(pulse * 1.15f, pulse * 0.42f, 1f);
            Color c = frac >= 0.99f ? new Color(0.98f, 0.75f, 0.14f, 0.95f) : new Color(Hero.accentColor.r, Hero.accentColor.g, Hero.accentColor.b, 0.35f + frac * 0.55f);
            _ultRingSr.color = c;
        }

        public void TriggerDash(bool isAuto)
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing || DashCooldownRemaining > 0f) return;

            Vector2 move = ReadMoveInput();
            if (move.sqrMagnitude > 0.05f)
            {
                _dashDir = move.normalized;
            }
            else
            {
                var near = gm.FindNearestEnemy(transform.position, 6f);
                _dashDir = near != null
                    ? ((Vector2)(transform.position - near.transform.position)).normalized
                    : AimDirection;
            }

            _dashTimer = 0.16f;
            _invulnTimer = Mathf.Max(_invulnTimer, 0.25f);
            DashCooldownRemaining = DashMaxCooldown;
            VisualEffectBehaviour.SpawnHitSpark(transform.position, Hero.accentColor, gm.Assets);
            if (isAuto) FloatingTextBehaviour.Spawn(transform.position, "SHUNPO!", Hero.accentColor, 0.095f);
            AudioManager.Instance?.PlayDash();
        }

        public void TriggerUlt(bool isAuto)
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing || UltCharge < 100f) return;

            UltCharge = 0f;
            float radius = 7.8f * GetAreaMultiplier();
            float dmg = 145f * GetDamageMultiplier();

            AudioManager.Instance?.PlayUlt();
            gm.ShakeCamera(0.35f, 0.28f);
            VisualEffectBehaviour.SpawnRingBurst(transform.position, radius, Hero.primaryColor, gm.Assets);
            FloatingTextBehaviour.Spawn(
                transform.position + Vector3.up * 0.6f,
                (isAuto ? "OTO: " : "") + Hero.ultName + "!",
                Hero.accentColor,
                0.15f
            );

            var enemies = gm.ActiveEnemies;
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var e = enemies[i];
                if (e == null || e.IsDead) continue;
                float d = Vector2.Distance(transform.position, e.transform.position);
                if (d <= radius + e.Radius)
                {
                    Vector2 push = ((Vector2)(e.transform.position - transform.position)).normalized * 0.7f;
                    e.TakeDamage(dmg, push, new Color(0.99f, 0.88f, 0.28f), true);
                }
            }
        }

        public void AddUltCharge(float amount)
        {
            UltCharge = Mathf.Min(100f, UltCharge + amount);
        }

        public void Heal(float amount)
        {
            CurrentHp = Mathf.Min(MaxHp, CurrentHp + amount);
        }

        public void AddPassive(PassiveId id)
        {
            Passives[id] = GetPassiveLevel(id) + 1;
            if (id == PassiveId.TitanArmor)
            {
                MaxHp += 22f;
                CurrentHp = Mathf.Min(MaxHp, CurrentHp + 22f);
            }
        }

        public void TakeDamage(float rawDamage)
        {
            if (_invulnTimer > 0f) return;
            float armor = Mathf.Min(0.55f, Hero.baseArmor + GetPassiveLevel(PassiveId.TitanArmor) * 0.08f);
            float finalDmg = Mathf.Max(2f, Mathf.Round(rawDamage * (1f - armor)));
            CurrentHp -= finalDmg;
            _invulnTimer = 0.52f;
            _hitFlashTimer = 1f;
            _sr.color = Color.white;

            AudioManager.Instance?.PlayHurt();
            GameManager.Instance.ShakeCamera(0.18f, 0.16f);
            FloatingTextBehaviour.Spawn(transform.position, "-" + finalDmg.ToString("0"), new Color(0.98f, 0.44f, 0.52f), 0.12f);

            if (CurrentHp <= 0f)
            {
                CurrentHp = 0f;
                GameManager.Instance.TriggerGameOver();
            }
        }

        public int GetPassiveLevel(PassiveId id) => Passives.TryGetValue(id, out int lv) ? lv : 0;
        public float GetDamageMultiplier() => 1f + GetPassiveLevel(PassiveId.CursedCore) * 0.16f;
        public float GetMoveSpeed() => Hero.moveSpeed * (1f + GetPassiveLevel(PassiveId.HasteBoots) * 0.12f);
        public float GetAreaMultiplier() => 1f + GetPassiveLevel(PassiveId.DomainRing) * 0.16f;
        public float GetCooldownMultiplier() => Mathf.Max(0.45f, 1f - GetPassiveLevel(PassiveId.FocusScroll) * 0.10f);
        public float GetMagnetRadius() => 2.5f * (1f + GetPassiveLevel(PassiveId.MagnetCharm) * 0.35f);
        public float GetXpMultiplier() => 1f + GetPassiveLevel(PassiveId.MagnetCharm) * 0.14f;
    }
}
