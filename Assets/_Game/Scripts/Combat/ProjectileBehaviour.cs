using System.Collections.Generic;
using UnityEngine;
using AnimeArena.Core;

namespace AnimeArena.Combat
{
    public enum ProjectileKind { Purple, VoidHole, Saw, Shuriken, RasenShuriken, BlackMoonWave, EnemyShot }

    public class ProjectileBehaviour : MonoBehaviour
    {
        private ProjectileKind _kind;
        private Vector2 _velocity;
        private float _radius;
        private float _damage;
        private float _life;
        private int _pierce;
        private int _bounces;
        private Color _color;
        private readonly HashSet<EnemyController> _hitSet = new HashSet<EnemyController>();

        public static ProjectileBehaviour Spawn(
            ProjectileKind kind, Vector3 pos, Vector2 velocity, float radius,
            float damage, float life, int pierce, int bounces, Color color, AssetRegistry assets)
        {
            var go = new GameObject("Proj_" + kind);
            go.transform.position = pos;
            var p = go.AddComponent<ProjectileBehaviour>();
            p._kind = kind;
            p._velocity = velocity;
            p._radius = radius;
            p._damage = damage;
            p._life = life;
            p._pierce = pierce;
            p._bounces = bounces;
            p._color = color;

            var sr = go.AddComponent<SpriteRenderer>();
            bool usedCustomSprite = false;
            if ((kind == ProjectileKind.Purple || kind == ProjectileKind.VoidHole)
                && assets != null && assets.hollowPurpleSprite != null
                && assets.hollowPurpleSprite.texture != null
                && assets.hollowPurpleSprite.rect.width > 1f && assets.hollowPurpleSprite.rect.height > 1f)
            {
                sr.sprite = assets.hollowPurpleSprite;
                usedCustomSprite = true;
            }
            else if (kind == ProjectileKind.BlackMoonWave)
                sr.sprite = RuntimeSpriteFactory.SlashArc;
            else if (kind == ProjectileKind.Shuriken || kind == ProjectileKind.RasenShuriken)
                sr.sprite = RuntimeSpriteFactory.Diamond;
            else
                sr.sprite = RuntimeSpriteFactory.OutlinedDisc;

            if (sr.sprite == null)
            {
                sr.sprite = RuntimeSpriteFactory.OutlinedDisc;
                usedCustomSprite = false;
            }

            sr.color = usedCustomSprite ? Color.white : color;
            sr.sortingOrder = 14;
            go.transform.localScale = Vector3.one * (radius * 2f);
            float ang = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
            go.transform.rotation = Quaternion.Euler(0, 0, ang);
            return p;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing) return;

            float dt = Time.deltaTime;
            bool frozen = gm.IsTimeStopped;

            if (_kind == ProjectileKind.EnemyShot)
            {
                if (!frozen)
                {
                    transform.position += (Vector3)(_velocity * dt);
                    _life -= dt;
                }
                if (gm.Player != null && Vector2.Distance(transform.position, gm.Player.transform.position) <= _radius + gm.Player.Radius)
                {
                    gm.Player.TakeDamage(_damage);
                    Destroy(gameObject);
                    return;
                }
                if (_life <= 0f) Destroy(gameObject);
                return;
            }

            transform.position += (Vector3)(_velocity * dt);
            _life -= dt;
            if (_kind == ProjectileKind.Saw || _kind == ProjectileKind.Shuriken || _kind == ProjectileKind.RasenShuriken)
                transform.Rotate(0f, 0f, 680f * dt);

            // Kara delik evrimi düşmanları içine çeker
            if (_kind == ProjectileKind.VoidHole)
            {
                var list = gm.ActiveEnemies;
                for (int i = 0; i < list.Count; i++)
                {
                    var e = list[i];
                    if (e == null || e.IsDead) continue;
                    Vector3 toCenter = transform.position - e.transform.position;
                    float d = toCenter.magnitude;
                    if (d < 4.5f && d > 0.25f)
                        e.transform.position += toCenter.normalized * (4.0f * dt);
                }
            }

            // Düşman çarpışma kontrolü
            var enemies = gm.ActiveEnemies;
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var e = enemies[i];
                if (e == null || e.IsDead || _hitSet.Contains(e)) continue;
                if (Vector2.Distance(transform.position, e.transform.position) <= _radius + e.Radius)
                {
                    e.TakeDamage(_damage, _velocity.normalized * 0.25f, _color, false);
                    _hitSet.Add(e);

                    if (_kind == ProjectileKind.RasenShuriken)
                    {
                        VisualEffectBehaviour.SpawnRingBurst(e.transform.position, 1.8f, _color, gm.Assets);
                        for (int k = enemies.Count - 1; k >= 0; k--)
                        {
                            var other = enemies[k];
                            if (other != null && other != e && !other.IsDead && Vector2.Distance(other.transform.position, e.transform.position) < 2.0f)
                                other.TakeDamage(_damage * 0.55f, Vector2.zero, _color, false);
                        }
                    }

                    if (_bounces > 0)
                    {
                        _bounces--;
                        EnemyController next = gm.FindNearestEnemy(transform.position, 6.5f, _hitSet);
                        if (next != null)
                        {
                            float spd = _velocity.magnitude;
                            _velocity = ((Vector2)(next.transform.position - transform.position)).normalized * spd;
                            continue;
                        }
                    }

                    _pierce--;
                    if (_pierce <= 0) { Destroy(gameObject); return; }
                }
            }

            if (_life <= 0f) Destroy(gameObject);
        }
    }
}
