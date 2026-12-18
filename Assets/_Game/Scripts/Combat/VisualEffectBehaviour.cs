using UnityEngine;
using AnimeArena.Core;

namespace AnimeArena.Combat
{
    /// <summary>
    /// Kısa ömürlü kesik yayları, Kame Dalga ışınları, ulti patlama halkaları
    /// ve uçuşan hasar sayıları için hafif görsel efekt bileşeni.
    /// </summary>
    public class VisualEffectBehaviour : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private float _life;
        private float _maxLife;
        private Vector3 _startScale;
        private Vector3 _endScale;
        private Transform _followTarget;
        private Color _baseColor;

        public void Init(Sprite sprite, Color color, float duration, Vector3 startScale, Vector3 endScale, Transform follow = null, int sortOrder = 15)
        {
            _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sprite = (sprite != null && sprite.texture != null) ? sprite : RuntimeSpriteFactory.SoftCircle;
            _sr.color = color;
            _sr.sortingOrder = sortOrder;
            _baseColor = color;
            _life = duration;
            _maxLife = duration;
            _startScale = startScale;
            _endScale = endScale;
            _followTarget = follow;
            transform.localScale = startScale;
        }

        private void Update()
        {
            if (_followTarget != null) transform.position = _followTarget.position;
            _life -= Time.deltaTime;
            if (_life <= 0f) { Destroy(gameObject); return; }

            float t = 1f - (_life / _maxLife);
            transform.localScale = Vector3.Lerp(_startScale, _endScale, t);
            Color c = _baseColor;
            c.a = _baseColor.a * (1f - t);
            _sr.color = c;
        }

        public static void SpawnSlash(Vector3 pos, float angleDeg, float radius, Color color, Transform follow, AssetRegistry assets)
        {
            var go = new GameObject("VFX_Slash");
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0, 0, angleDeg);
            var vfx = go.AddComponent<VisualEffectBehaviour>();
            bool hasCustom = assets != null && assets.slashVfxSprite != null && assets.slashVfxSprite.texture != null
                             && assets.slashVfxSprite.rect.width > 1f && assets.slashVfxSprite.rect.height > 1f;
            Sprite sp = hasCustom ? assets.slashVfxSprite : RuntimeSpriteFactory.SlashArc;
            Color tint = hasCustom ? Color.white : color;
            Vector3 s = Vector3.one * (radius * 2.1f);
            vfx.Init(sp, tint, 0.24f, s * 0.85f, s * 1.15f, follow, 16);
        }

        public static void SpawnRingBurst(Vector3 pos, float radius, Color color, AssetRegistry assets)
        {
            if (assets != null && assets.customUltVfxPrefab != null)
            {
                var inst = Instantiate(assets.customUltVfxPrefab, pos, Quaternion.identity);
                Destroy(inst, 1.5f);
                return;
            }
            var go = new GameObject("VFX_Burst");
            go.transform.position = pos;
            var vfx = go.AddComponent<VisualEffectBehaviour>();
            bool hasCustom = assets != null && assets.ultExplosionSprite != null && assets.ultExplosionSprite.texture != null
                             && assets.ultExplosionSprite.rect.width > 1f && assets.ultExplosionSprite.rect.height > 1f;
            Sprite sp = hasCustom ? assets.ultExplosionSprite : RuntimeSpriteFactory.Ring;
            Color tint = hasCustom ? Color.white : color;
            vfx.Init(sp, tint, 0.42f, Vector3.one * 0.8f, Vector3.one * (radius * 2.0f), null, 17);
        }

        public static void SpawnBeam(Vector3 pos, float angleDeg, float length, float width, Color color)
        {
            var go = new GameObject("VFX_Beam");
            go.transform.position = pos + Quaternion.Euler(0, 0, angleDeg) * (Vector3.right * (length * 0.5f));
            go.transform.rotation = Quaternion.Euler(0, 0, angleDeg);
            var vfx = go.AddComponent<VisualEffectBehaviour>();
            vfx.Init(RuntimeSpriteFactory.Square, color, 0.25f, new Vector3(length, width, 1f), new Vector3(length, width * 0.1f, 1f), null, 16);
        }

        public static void SpawnHitSpark(Vector3 pos, Color color, AssetRegistry assets)
        {
            if (assets != null && assets.customHitVfxPrefab != null)
            {
                var inst = Instantiate(assets.customHitVfxPrefab, pos, Quaternion.identity);
                Destroy(inst, 0.6f);
                return;
            }
            var go = new GameObject("VFX_Hit");
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            var vfx = go.AddComponent<VisualEffectBehaviour>();
            bool hasCustom = assets != null && assets.hitSparkSprite != null && assets.hitSparkSprite.texture != null
                             && assets.hitSparkSprite.rect.width > 1f && assets.hitSparkSprite.rect.height > 1f;
            Sprite sp = hasCustom ? assets.hitSparkSprite : RuntimeSpriteFactory.SoftCircle;
            Color tint = hasCustom ? Color.white : color;
            vfx.Init(sp, tint, 0.18f, Vector3.one * 0.35f, Vector3.one * 1.05f, null, 18);
        }
    }

    public class FloatingTextBehaviour : MonoBehaviour
    {
        private TextMesh _tm;
        private float _life = 0.65f;
        private float _maxLife = 0.65f;
        private Vector3 _velocity;
        private Color _baseColor;

        public static void Spawn(Vector3 worldPos, string text, Color color, float scale = 0.11f)
        {
            var go = new GameObject("FloatText");
            go.transform.position = worldPos + new Vector3(Random.Range(-0.25f, 0.25f), 0.35f, 0f);
            var ft = go.AddComponent<FloatingTextBehaviour>();
            ft._tm = go.AddComponent<TextMesh>();
            ft._tm.text = text;
            ft._tm.fontSize = 42;
            ft._tm.characterSize = scale;
            ft._tm.anchor = TextAnchor.MiddleCenter;
            ft._tm.alignment = TextAlignment.Center;
            ft._tm.fontStyle = FontStyle.Bold;
            ft._tm.color = color;
            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null) mr.sortingOrder = 30;
            ft._baseColor = color;
            ft._velocity = new Vector3(0f, 1.45f, 0f);
        }

        private void Update()
        {
            transform.position += _velocity * Time.deltaTime;
            _life -= Time.deltaTime;
            if (_life <= 0f) { Destroy(gameObject); return; }
            Color c = _baseColor;
            c.a = Mathf.Clamp01(_life / _maxLife);
            _tm.color = c;
        }
    }
}
