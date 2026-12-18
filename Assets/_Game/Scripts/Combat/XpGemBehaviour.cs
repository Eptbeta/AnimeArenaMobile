using UnityEngine;
using AnimeArena.Core;

namespace AnimeArena.Combat
{
    public class XpGemBehaviour : MonoBehaviour
    {
        private float _xpValue;
        private SpriteRenderer _sr;
        private float _bobSeed;

        public static XpGemBehaviour Spawn(Vector3 pos, float xp, Color color)
        {
            var go = new GameObject("XpGem");
            go.transform.position = pos;
            var gem = go.AddComponent<XpGemBehaviour>();
            gem._xpValue = xp;
            gem._bobSeed = Random.Range(0f, 6.28f);
            gem._sr = go.AddComponent<SpriteRenderer>();
            gem._sr.sprite = RuntimeSpriteFactory.Diamond;
            gem._sr.color = color;
            gem._sr.sortingOrder = 5;
            go.transform.localScale = Vector3.one * (xp >= 24f ? 0.34f : 0.25f);
            return gem;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing || gm.Player == null) return;

            Vector3 pPos = gm.Player.transform.position;
            Vector3 diff = pPos - transform.position;
            float dist = diff.magnitude;
            float magnetRange = gm.Player.GetMagnetRadius();

            if (dist < magnetRange)
            {
                float speed = 9.5f + (magnetRange - dist) * 1.4f;
                transform.position += diff.normalized * (speed * Time.deltaTime);
            }
            else
            {
                transform.position += new Vector3(0f, Mathf.Sin(Time.time * 5f + _bobSeed) * 0.12f * Time.deltaTime, 0f);
            }

            if (dist < 0.55f)
            {
                gm.AddXp(_xpValue);
                Destroy(gameObject);
            }
        }
    }
}
