using UnityEngine;
using AnimeArena.Core;

namespace AnimeArena.Combat
{
    public class EnemyController : MonoBehaviour
    {
        public EnemyId TypeId { get; private set; }
        public string DisplayName { get; private set; }
        public float MaxHp { get; private set; }
        public float CurrentHp { get; private set; }
        public float Radius { get; private set; }
        public bool IsBoss { get; private set; }
        public bool IsDead { get; private set; }

        private float _moveSpeed;
        private float _contactDamage;
        private float _xpValue;
        private bool _isRanged;
        private float _shotCooldown;
        private float _flashTimer;
        private float _wobbleSeed;
        private Color _baseColor;
        private SpriteRenderer _sr;

        public static EnemyController Spawn(EnemyDefinition def, Vector3 pos, float statScale, AssetRegistry assets)
        {
            var go = new GameObject(def.isBoss ? "BOSS_" + def.id : "Enemy_" + def.id);
            go.transform.position = pos;
            var e = go.AddComponent<EnemyController>();
            e.TypeId = def.id;
            e.DisplayName = def.displayName;
            e.MaxHp = Mathf.Round(def.maxHp * statScale);
            e.CurrentHp = e.MaxHp;
            e._moveSpeed = def.moveSpeed * Mathf.Min(1.45f, 1f + (statScale - 1f) * 0.35f);
            e._contactDamage = Mathf.Round(def.contactDamage * (1f + (statScale - 1f) * 0.5f));
            e.Radius = def.radius;
            e._xpValue = def.xpValue;
            e._isRanged = def.isRanged;
            e.IsBoss = def.isBoss;
            e._shotCooldown = Random.Range(1.6f, 2.6f);
            e._wobbleSeed = Random.Range(0f, 6.28f);
            e._baseColor = def.color;

            e._sr = go.AddComponent<SpriteRenderer>();
            Sprite custom = assets != null ? assets.GetEnemySprite(def.id) : null;
            bool validCustom = custom != null && custom.texture != null && custom.rect.width > 1f && custom.rect.height > 1f;
            if (validCustom)
            {
                e._sr.sprite = custom;
                e._sr.color = Color.white;
                e._baseColor = Color.white;
            }
            else
            {
                e._sr.sprite = RuntimeSpriteFactory.OutlinedDisc;
                e._sr.color = def.color;
            }
            e._sr.sortingOrder = def.isBoss ? 11 : 9;
            float visualScale = def.radius * (def.isBoss ? 2.4f : 2.15f);
            go.transform.localScale = Vector3.one * visualScale;

            // Zemin gölgesi
            var shadow = new GameObject("Shadow");
            shadow.transform.SetParent(go.transform, false);
            shadow.transform.localPosition = new Vector3(0f, -0.38f, 0f);
            shadow.transform.localScale = new Vector3(0.9f, 0.32f, 1f);
            var ssr = shadow.AddComponent<SpriteRenderer>();
            ssr.sprite = RuntimeSpriteFactory.SoftCircle;
            ssr.color = new Color(0f, 0f, 0f, 0.45f);
            ssr.sortingOrder = 2;

            return e;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (IsDead || gm == null || gm.State != GameState.Playing || gm.Player == null) return;

            float dt = Time.deltaTime;
            if (_flashTimer > 0f)
            {
                _flashTimer -= dt * 6f;
                _sr.color = Color.Lerp(_baseColor, Color.white, Mathf.Clamp01(_flashTimer));
            }

            if (gm.IsTimeStopped) return;

            Vector3 toPlayer = gm.Player.transform.position - transform.position;
            float dist = toPlayer.magnitude;
            if (dist > 0.01f)
            {
                _sr.flipX = toPlayer.x < 0f;
                Vector3 dir = toPlayer / dist;
                if (_isRanged && dist < 5.2f && dist > 3.0f)
                {
                    Vector3 strafe = new Vector3(-dir.y, dir.x, 0f);
                    transform.position += strafe * (_moveSpeed * 0.4f * dt);
                }
                else
                {
                    transform.position += dir * (_moveSpeed * dt);
                }
            }

            // Menzilli düşman / Boss mermisi
            if (_isRanged || IsBoss)
            {
                _shotCooldown -= dt;
                if (_shotCooldown <= 0f)
                {
                    _shotCooldown = IsBoss ? 2.4f : 2.8f;
                    int shots = IsBoss ? 6 : 1;
                    float baseAngle = Mathf.Atan2(toPlayer.y, toPlayer.x);
                    for (int s = 0; s < shots; s++)
                    {
                        float a = baseAngle + (IsBoss ? (s * Mathf.PI * 2f) / shots : 0f);
                        Vector2 vel = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (IsBoss ? 4.8f : 4.2f);
                        ProjectileBehaviour.Spawn(
                            ProjectileKind.EnemyShot, transform.position, vel,
                            IsBoss ? 0.22f : 0.16f, IsBoss ? 14f : 9f, 3.2f, 1, 0,
                            IsBoss ? new Color(0.98f, 0.44f, 0.52f) : new Color(0.98f, 0.75f, 0.14f),
                            gm.Assets
                        );
                    }
                }
            }

            // Oyuncuya temas hasarı
            if (dist < Radius + gm.Player.Radius * 0.85f)
            {
                gm.Player.TakeDamage(_contactDamage);
            }
        }

        public void TakeDamage(float rawDamage, Vector2 knockback, Color textColor, bool forceCrit)
        {
            if (IsDead) return;
            bool crit = forceCrit || Random.value < 0.15f;
            float dmg = Mathf.Round(rawDamage * (crit ? 1.55f : 1f));
            CurrentHp -= dmg;
            _flashTimer = 1f;
            _sr.color = Color.white;

            transform.position += (Vector3)(knockback * (IsBoss ? 0.12f : 1f));
            var gm = GameManager.Instance;
            gm.RecordDamage(dmg);

            FloatingTextBehaviour.Spawn(
                transform.position,
                dmg.ToString("0"),
                crit ? new Color(0.99f, 0.88f, 0.28f) : textColor,
                crit ? 0.135f : 0.105f
            );
            VisualEffectBehaviour.SpawnHitSpark(transform.position, textColor, gm.Assets);
            AudioManager.Instance?.PlayHit();

            if (CurrentHp <= 0f) Die();
        }

        private void Die()
        {
            IsDead = true;
            var gm = GameManager.Instance;
            gm.OnEnemyKilled(this, _xpValue);
            Destroy(gameObject);
        }
    }
}
