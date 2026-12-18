using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimeArena.Core
{
    /// <summary>
    /// Tüm özel dokuların, karakter/düşman sprite'larının, VFX efektlerinin ve seslerin
    /// tek merkezden bağlandığı ScriptableObject.
    /// Unity üst menüsünden "Anime Arena > Asset Registry Oluştur" diyerek oluşturabilirsin.
    /// Boş bırakılan alanlarda oyun otomatik HD prosedürel yedek kullanır.
    /// </summary>
    [CreateAssetMenu(fileName = "AnimeArenaAssets", menuName = "Anime Arena/Asset Registry")]
    public class AssetRegistry : ScriptableObject
    {
        [Serializable] public struct HeroSpriteEntry { public HeroId id; public Sprite sprite; }
        [Serializable] public struct EnemySpriteEntry { public EnemyId id; public Sprite sprite; }
        [Serializable] public struct SkillIconEntry { public SkillId id; public Sprite icon; }

        [Header("1. Arena Dokuları (assets/Textures)")]
        public Texture2D groundTileTexture;
        public float groundTileScale = 4f;

        [Header("2. Karakter Sprite'ları (assets/Characters)")]
        public List<HeroSpriteEntry> heroSprites = new List<HeroSpriteEntry>();

        [Header("3. Düşman & Boss Sprite'ları (assets/Enemies)")]
        public List<EnemySpriteEntry> enemySprites = new List<EnemySpriteEntry>();

        [Header("4. Yetenek Kart İkonları (assets/Skills)")]
        public List<SkillIconEntry> skillIcons = new List<SkillIconEntry>();

        [Header("5. VFX Efektleri (assets/VFX) - Prefab veya Sprite")]
        public Sprite slashVfxSprite;
        public Sprite hollowPurpleSprite;
        public Sprite ultExplosionSprite;
        public Sprite hitSparkSprite;
        public GameObject customUltVfxPrefab;
        public GameObject customHitVfxPrefab;

        [Header("6. Sesler & Müzik (assets/Audio)")]
        public AudioClip battleBgm;
        public AudioClip sfxHit;
        public AudioClip sfxSlash;
        public AudioClip sfxDash;
        public AudioClip sfxUlt;
        public AudioClip sfxTimeStop;
        public AudioClip sfxLevelUp;
        public AudioClip sfxHurt;

        public Sprite GetHeroSprite(HeroId id)
        {
            foreach (var e in heroSprites)
                if (e.id == id && e.sprite != null) return e.sprite;
            return null;
        }

        public Sprite GetEnemySprite(EnemyId id)
        {
            foreach (var e in enemySprites)
                if (e.id == id && e.sprite != null) return e.sprite;
            return null;
        }

        public Sprite GetSkillIcon(SkillId id)
        {
            foreach (var e in skillIcons)
                if (e.id == id && e.icon != null) return e.icon;
            return null;
        }
    }
}
