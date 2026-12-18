using System.Collections.Generic;
using UnityEngine;
using AnimeArena.Core;
using AnimeArena.Combat;

namespace AnimeArena.Player
{
    /// <summary>
    /// 10 Aktif Anime Gücü + 5 Evrim (Sinerji) sistemi.
    /// Tüm yetenekler bekleme süresi dolduğunda tamamen otomatik tetiklenir.
    /// </summary>
    public class SkillSystem : MonoBehaviour
    {
        public readonly Dictionary<SkillId, int> Levels = new Dictionary<SkillId, int>();
        public readonly HashSet<SkillId> Evolved = new HashSet<SkillId>();

        private readonly Dictionary<SkillId, float> _timers = new Dictionary<SkillId, float>();
        private readonly List<Transform> _orbitBlades = new List<Transform>();
        private Transform _atFieldVisual;
        private float _orbitAngle;
        private PlayerController _player;

        public void Initialize(PlayerController player, SkillId starter)
        {
            _player = player;
            Levels.Clear();
            Evolved.Clear();
            _timers.Clear();
            ClearOrbitVisuals();
            if (_atFieldVisual != null) Destroy(_atFieldVisual.gameObject);

            AddOrUpgradeSkill(starter);
        }

        public void AddOrUpgradeSkill(SkillId id)
        {
            int next = GetLevel(id) + 1;
            Levels[id] = next;
            if (!_timers.ContainsKey(id)) _timers[id] = 0.18f;
            if (id == SkillId.TornadoSlash) RebuildOrbitVisuals();
            if (id == SkillId.AtField) EnsureAtFieldVisual();
        }

        public void EvolveSkill(SkillId id)
        {
            Evolved.Add(id);
            if (id == SkillId.TornadoSlash) RebuildOrbitVisuals();
        }

        public int GetLevel(SkillId id) => Levels.TryGetValue(id, out int lv) ? lv : 0;
        public bool IsEvolved(SkillId id) => Evolved.Contains(id);

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing || _player == null) return;

            float dt = Time.deltaTime;
            UpdateOrbitVisuals(dt);
            UpdateAtFieldVisual(dt);

            var activeKeys = new List<SkillId>(Levels.Keys);
            for (int i = 0; i < activeKeys.Count; i++)
            {
                SkillId id = activeKeys[i];
                _timers[id] -= dt;
                if (_timers[id] <= 0f)
                {
                    var def = GameDatabase.Skills[id];
                    bool evo = IsEvolved(id);
                    float cd = Mathf.Max(0.22f, def.cooldown * _player.GetCooldownMultiplier() * (evo ? 0.85f : 1f));
                    _timers[id] = cd;
                    FireSkill(id, Levels[id], evo);
                }
            }
        }

        private void FireSkill(SkillId id, int lv, bool evo)
        {
            var gm = GameManager.Instance;
            var def = GameDatabase.Skills[id];
            float dmg = def.baseDamage * (1f + (lv - 1) * 0.34f) * _player.GetDamageMultiplier() * (evo ? 1.55f : 1f);
            float area = _player.GetAreaMultiplier() * (evo ? 1.35f : 1f);

            var nearest = gm.FindNearestEnemy(_player.transform.position, 11f);
            Vector2 dir = nearest != null
                ? ((Vector2)(nearest.transform.position - _player.transform.position)).normalized
                : _player.AimDirection;
            float baseAngle = Mathf.Atan2(dir.y, dir.x);

            switch (id)
            {
                case SkillId.HollowPurple:
                {
                    int count = (evo || lv >= 4) ? 2 : 1;
                    for (int i = 0; i < count; i++)
                    {
                        float a = baseAngle + (i - (count - 1) * 0.5f) * 0.24f;
                        Vector2 vel = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (evo ? 5.6f : 8.2f);
                        ProjectileBehaviour.Spawn(
                            evo ? ProjectileKind.VoidHole : ProjectileKind.Purple,
                            _player.transform.position, vel,
                            (evo ? 0.85f : 0.45f + lv * 0.05f) * area,
                            dmg, evo ? 2.4f : 1.5f, evo ? 99 : 3 + lv, 0, def.color, gm.Assets
                        );
                    }
                    AudioManager.Instance?.PlaySlash();
                    break;
                }
                case SkillId.Dragonslayer:
                {
                    float rad = (evo ? 2.9f : 2.1f + lv * 0.2f) * area;
                    VisualEffectBehaviour.SpawnSlash(_player.transform.position, baseAngle * Mathf.Rad2Deg, rad, def.color, _player.transform, gm.Assets);
                    if (evo) VisualEffectBehaviour.SpawnRingBurst(_player.transform.position, rad, def.color, gm.Assets);
                    AudioManager.Instance?.PlaySlash();

                    var list = gm.ActiveEnemies;
                    for (int i = list.Count - 1; i >= 0; i--)
                    {
                        var e = list[i];
                        if (e == null || e.IsDead) continue;
                        Vector2 diff = e.transform.position - _player.transform.position;
                        if (diff.magnitude <= rad + e.Radius)
                        {
                            float ang = Mathf.Atan2(diff.y, diff.x);
                            float delta = Mathf.Abs(Mathf.DeltaAngle(baseAngle * Mathf.Rad2Deg, ang * Mathf.Rad2Deg));
                            if (evo || delta <= 62f + lv * 5f)
                            {
                                e.TakeDamage(dmg, diff.normalized * 0.35f, def.color, false);
                                if (evo && Random.value < 0.14f) _player.Heal(1.5f);
                            }
                        }
                    }
                    break;
                }
                case SkillId.TornadoSlash:
                {
                    float rad = (evo ? 2.4f : 1.85f) * area;
                    float hitR = evo ? 0.72f : 0.52f;
                    var list = gm.ActiveEnemies;
                    for (int b = 0; b < _orbitBlades.Count; b++)
                    {
                        Vector3 bp = _orbitBlades[b].position;
                        for (int i = list.Count - 1; i >= 0; i--)
                        {
                            var e = list[i];
                            if (e != null && !e.IsDead && Vector2.Distance(bp, e.transform.position) <= hitR + e.Radius)
                                e.TakeDamage(dmg, ((Vector2)(e.transform.position - _player.transform.position)).normalized * 0.2f, def.color, false);
                        }
                    }
                    break;
                }
                case SkillId.KameBeam:
                {
                    float len = 9.5f * area;
                    float w = (evo ? 0.95f : 0.55f + lv * 0.06f) * area;
                    float[] angles = evo ? new[] { baseAngle, baseAngle + Mathf.PI } : new[] { baseAngle };
                    var list = gm.ActiveEnemies;
                    foreach (float ang in angles)
                    {
                        VisualEffectBehaviour.SpawnBeam(_player.transform.position, ang * Mathf.Rad2Deg, len, w, evo ? Color.white : def.color);
                        Vector2 u = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                        for (int i = list.Count - 1; i >= 0; i--)
                        {
                            var e = list[i];
                            if (e == null || e.IsDead) continue;
                            Vector2 r = e.transform.position - _player.transform.position;
                            float proj = Vector2.Dot(r, u);
                            float perp = Mathf.Abs(-r.x * u.y + r.y * u.x);
                            if (proj >= -0.3f && proj <= len && perp <= w * 0.65f + e.Radius)
                                e.TakeDamage(dmg, u * 0.28f, def.color, false);
                        }
                    }
                    AudioManager.Instance?.PlaySlash();
                    break;
                }
                case SkillId.ChainsawRush:
                {
                    int cnt = Mathf.Min(5, 1 + (lv + 1) / 2);
                    for (int i = 0; i < cnt; i++)
                    {
                        float a = baseAngle + (Mathf.PI * 2f * i) / cnt;
                        Vector2 vel = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 6.8f;
                        ProjectileBehaviour.Spawn(ProjectileKind.Saw, _player.transform.position, vel, 0.36f * area, dmg, 1.7f, 8, 0, def.color, gm.Assets);
                    }
                    break;
                }
                case SkillId.ShadowShuriken:
                {
                    int cnt = Mathf.Min(4, 1 + lv / 2);
                    for (int i = 0; i < cnt; i++)
                    {
                        float a = baseAngle + (i - (cnt - 1) * 0.5f) * 0.22f;
                        Vector2 vel = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 10.5f;
                        ProjectileBehaviour.Spawn(
                            evo ? ProjectileKind.RasenShuriken : ProjectileKind.Shuriken,
                            _player.transform.position, vel,
                            (evo ? 0.44f : 0.28f) * area, dmg, 1.35f, evo ? 3 : 1, 2 + lv / 2, def.color, gm.Assets
                        );
                    }
                    break;
                }
                case SkillId.GoldenWorld:
                {
                    gm.TriggerTimeStop(2.2f + lv * 0.35f);
                    float rad = 8.2f * area;
                    VisualEffectBehaviour.SpawnRingBurst(_player.transform.position, rad, def.color, gm.Assets);
                    FloatingTextBehaviour.Spawn(_player.transform.position + Vector3.up * 0.8f, "ZAMAN DURDU!", def.color, 0.14f);
                    var list = gm.ActiveEnemies;
                    for (int i = list.Count - 1; i >= 0; i--)
                    {
                        var e = list[i];
                        if (e != null && !e.IsDead && Vector2.Distance(_player.transform.position, e.transform.position) <= rad)
                            e.TakeDamage(dmg, Vector2.zero, def.color, true);
                    }
                    break;
                }
                case SkillId.AtField:
                {
                    float rad = (1.8f + lv * 0.25f) * area;
                    var list = gm.ActiveEnemies;
                    for (int i = list.Count - 1; i >= 0; i--)
                    {
                        var e = list[i];
                        if (e == null || e.IsDead) continue;
                        Vector2 diff = e.transform.position - _player.transform.position;
                        if (diff.magnitude <= rad + e.Radius)
                            e.TakeDamage(dmg, diff.normalized * 0.24f, def.color, false);
                    }
                    break;
                }
                case SkillId.BlackMoon:
                {
                    Vector2 vel = dir * 8.6f;
                    ProjectileBehaviour.Spawn(ProjectileKind.BlackMoonWave, _player.transform.position, vel, (0.85f + lv * 0.1f) * area, dmg, 1.3f, 99, 0, def.color, gm.Assets);
                    AudioManager.Instance?.PlaySlash();
                    break;
                }
                case SkillId.FlameBreath:
                {
                    float len = (3.0f + lv * 0.26f) * area;
                    VisualEffectBehaviour.SpawnSlash(_player.transform.position, baseAngle * Mathf.Rad2Deg, len * 0.85f, def.color, _player.transform, gm.Assets);
                    var list = gm.ActiveEnemies;
                    for (int i = list.Count - 1; i >= 0; i--)
                    {
                        var e = list[i];
                        if (e == null || e.IsDead) continue;
                        Vector2 diff = e.transform.position - _player.transform.position;
                        if (diff.magnitude <= len + e.Radius)
                        {
                            float delta = Mathf.Abs(Mathf.DeltaAngle(baseAngle * Mathf.Rad2Deg, Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg));
                            if (delta <= 42f) e.TakeDamage(dmg, diff.normalized * 0.15f, def.color, false);
                        }
                    }
                    break;
                }
            }
        }

        private void ClearOrbitVisuals()
        {
            foreach (var b in _orbitBlades) if (b != null) Destroy(b.gameObject);
            _orbitBlades.Clear();
        }

        private void RebuildOrbitVisuals()
        {
            ClearOrbitVisuals();
            int lv = GetLevel(SkillId.TornadoSlash);
            if (lv <= 0) return;
            bool evo = IsEvolved(SkillId.TornadoSlash);
            int count = evo ? 4 : Mathf.Min(3, 1 + lv / 2);
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("OrbitBlade_" + i);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = RuntimeSpriteFactory.SlashArc;
                sr.color = evo ? new Color(0.99f, 0.88f, 0.28f) : new Color(0.20f, 0.83f, 0.60f);
                sr.sortingOrder = 15;
                go.transform.localScale = Vector3.one * (evo ? 0.95f : 0.72f);
                _orbitBlades.Add(go.transform);
            }
        }

        private void UpdateOrbitVisuals(float dt)
        {
            if (_orbitBlades.Count == 0) return;
            int lv = GetLevel(SkillId.TornadoSlash);
            bool evo = IsEvolved(SkillId.TornadoSlash);
            _orbitAngle += dt * (evo ? 5.6f : 4.1f + lv * 0.25f);
            float rad = (evo ? 2.4f : 1.85f) * _player.GetAreaMultiplier();
            for (int i = 0; i < _orbitBlades.Count; i++)
            {
                float a = _orbitAngle + (i * Mathf.PI * 2f) / _orbitBlades.Count;
                _orbitBlades[i].position = _player.transform.position + new Vector3(Mathf.Cos(a) * rad, Mathf.Sin(a) * rad, 0f);
                _orbitBlades[i].Rotate(0f, 0f, 520f * dt);
            }
        }

        private void EnsureAtFieldVisual()
        {
            if (_atFieldVisual != null) return;
            var go = new GameObject("AT_Field_Visual");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = RuntimeSpriteFactory.Ring;
            sr.color = new Color(0.98f, 0.75f, 0.14f, 0.52f);
            sr.sortingOrder = 6;
            _atFieldVisual = go.transform;
        }

        private void UpdateAtFieldVisual(float dt)
        {
            if (_atFieldVisual == null) return;
            int lv = GetLevel(SkillId.AtField);
            float rad = (1.8f + lv * 0.25f) * _player.GetAreaMultiplier();
            _atFieldVisual.position = _player.transform.position;
            _atFieldVisual.localScale = Vector3.one * (rad * 2f);
            _atFieldVisual.Rotate(0f, 0f, 45f * dt);
        }
    }
}
