using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimeArena.Core
{
    public enum HeroId { Sorcerer, Swordsman, Windblade }

    public enum SkillId
    {
        HollowPurple,
        Dragonslayer,
        TornadoSlash,
        KameBeam,
        ChainsawRush,
        ShadowShuriken,
        GoldenWorld,
        AtField,
        BlackMoon,
        FlameBreath
    }

    public enum PassiveId
    {
        CursedCore,
        HasteBoots,
        DomainRing,
        FocusScroll,
        TitanArmor,
        MagnetCharm
    }

    public enum EnemyId
    {
        CurseSlime,
        ShadowNinja,
        CrimsonOni,
        SoulArcher,
        BossKing,
        BossTitan
    }

    [Serializable]
    public class HeroDefinition
    {
        public HeroId id;
        public string displayName;
        public string tag;
        public string description;
        public string ultName;
        public SkillId starterSkill;
        public float maxHp;
        public float moveSpeed;
        public float baseArmor;
        public Color primaryColor;
        public Color accentColor;
    }

    [Serializable]
    public class SkillDefinition
    {
        public SkillId id;
        public string displayName;
        public string description;
        public int maxLevel = 5;
        public float cooldown;
        public float baseDamage;
        public Color color;
        public bool hasEvolution;
        public PassiveId evoPassive;
        public string evoName;
        public string evoDescription;
    }

    [Serializable]
    public class PassiveDefinition
    {
        public PassiveId id;
        public string displayName;
        public string description;
        public int maxLevel = 5;
        public float bonusPerLevel;
        public Color color;
    }

    [Serializable]
    public class EnemyDefinition
    {
        public EnemyId id;
        public string displayName;
        public float maxHp;
        public float moveSpeed;
        public float contactDamage;
        public float radius;
        public float xpValue;
        public bool isRanged;
        public bool isBoss;
        public Color color;
    }

    public static class GameDatabase
    {
        public static readonly List<HeroDefinition> Heroes = new List<HeroDefinition>
        {
            new HeroDefinition
            {
                id = HeroId.Sorcerer,
                displayName = "Lanet Büyücüsü",
                tag = "DENGE / PATLAMA",
                description = "Boşluk Moru ile başlar. Uzaktan delici enerji hasarı verir.",
                ultName = "ALAN GENİŞLETME",
                starterSkill = SkillId.HollowPurple,
                maxHp = 115f,
                moveSpeed = 5.2f,
                baseArmor = 0f,
                primaryColor = new Color(0.66f, 0.33f, 0.97f),
                accentColor = new Color(0.13f, 0.83f, 0.93f)
            },
            new HeroDefinition
            {
                id = HeroId.Swordsman,
                displayName = "Kara Kılıçlı",
                tag = "TANK / YAKIN",
                description = "Ejder Katili ile başlar. Geniş kesikler ve +%15 doğal zırh.",
                ultName = "BERSERK ÖFKESİ",
                starterSkill = SkillId.Dragonslayer,
                maxHp = 150f,
                moveSpeed = 4.7f,
                baseArmor = 0.15f,
                primaryColor = new Color(0.96f, 0.25f, 0.37f),
                accentColor = new Color(0.98f, 0.75f, 0.14f)
            },
            new HeroDefinition
            {
                id = HeroId.Windblade,
                displayName = "Rüzgar Kılıççısı",
                tag = "HIZ / ÇEVİKLİK",
                description = "Üç Kılıç: Kasırga ile başlar. Çevresini kesintisiz biçer.",
                ultName = "ŞEYTAN KESİĞİ",
                starterSkill = SkillId.TornadoSlash,
                maxHp = 105f,
                moveSpeed = 5.8f,
                baseArmor = 0f,
                primaryColor = new Color(0.06f, 0.73f, 0.51f),
                accentColor = new Color(0.43f, 0.91f, 0.72f)
            }
        };

        public static readonly Dictionary<SkillId, SkillDefinition> Skills = new Dictionary<SkillId, SkillDefinition>
        {
            { SkillId.HollowPurple, new SkillDefinition {
                id = SkillId.HollowPurple, displayName = "Boşluk Moru",
                description = "Düşmanları delen dev kara-mor enerji küresi fırlatır.",
                cooldown = 1.45f, baseDamage = 36f, color = new Color(0.66f, 0.33f, 0.97f),
                hasEvolution = true, evoPassive = PassiveId.CursedCore,
                evoName = "Sonsuz Boşluk %200", evoDescription = "Düşmanları içine çeken dev mor kara delik!"
            }},
            { SkillId.Dragonslayer, new SkillDefinition {
                id = SkillId.Dragonslayer, displayName = "Ejder Katili",
                description = "Geniş ağır hilal kesiğiyle yakındaki sürüleri biçer.",
                cooldown = 1.2f, baseDamage = 42f, color = new Color(0.98f, 0.44f, 0.52f),
                hasEvolution = true, evoPassive = PassiveId.TitanArmor,
                evoName = "Kanlı Berserk", evoDescription = "360 derece kızıl kesik dalgası + can çalma!"
            }},
            { SkillId.TornadoSlash, new SkillDefinition {
                id = SkillId.TornadoSlash, displayName = "Üç Kılıç: Kasırga",
                description = "Çevrende dönen rüzgar bıçakları koruma çemberi kurar.",
                cooldown = 0.25f, baseDamage = 19f, color = new Color(0.20f, 0.83f, 0.60f),
                hasEvolution = true, evoPassive = PassiveId.HasteBoots,
                evoName = "Kral Haki Fırtınası", evoDescription = "4 adet yüksek hızlı yıldırım kasırga bıçağı!"
            }},
            { SkillId.KameBeam, new SkillDefinition {
                id = SkillId.KameBeam, displayName = "Kame Dalga",
                description = "En yakın hedefe yüksek güçlü mavi plazma ışını ateşler.",
                cooldown = 2.15f, baseDamage = 54f, color = new Color(0.22f, 0.74f, 0.97f),
                hasEvolution = true, evoPassive = PassiveId.FocusScroll,
                evoName = "Ultra İçgüdü Işını", evoDescription = "Çift yönlü kalın enerji huzmesi!"
            }},
            { SkillId.ChainsawRush, new SkillDefinition {
                id = SkillId.ChainsawRush, displayName = "Testere İblisi",
                description = "Etrafta sıçrayıp kesen yüksek devirli testere diskleri.",
                cooldown = 1.75f, baseDamage = 30f, color = new Color(0.98f, 0.45f, 0.09f)
            }},
            { SkillId.ShadowShuriken, new SkillDefinition {
                id = SkillId.ShadowShuriken, displayName = "Gölge Shuriken",
                description = "Düşmandan düşmana seken çoklu hızlı shurikenler.",
                cooldown = 1.0f, baseDamage = 25f, color = new Color(0.38f, 0.65f, 0.98f),
                hasEvolution = true, evoPassive = PassiveId.DomainRing,
                evoName = "Rasen-Shuriken", evoDescription = "Her çarpışmada alan hasarı veren rüzgar girdabı!"
            }},
            { SkillId.GoldenWorld, new SkillDefinition {
                id = SkillId.GoldenWorld, displayName = "Altın Dünya",
                description = "Zamanı durdurup yakındaki düşmanlara kritik hasar vurur.",
                cooldown = 9.0f, baseDamage = 48f, color = new Color(0.98f, 0.75f, 0.14f)
            }},
            { SkillId.AtField, new SkillDefinition {
                id = SkillId.AtField, displayName = "AT-Alanı",
                description = "Seni saran enerji bariyeri yaklaşan düşmanları yakıp iter.",
                cooldown = 0.35f, baseDamage = 16f, color = new Color(0.96f, 0.62f, 0.04f)
            }},
            { SkillId.BlackMoon, new SkillDefinition {
                id = SkillId.BlackMoon, displayName = "Siyah Ay Kesiği",
                description = "Hedef yönüne dev koyu kırmızı delici enerji dalgası yollar.",
                cooldown = 1.55f, baseDamage = 40f, color = new Color(0.88f, 0.11f, 0.28f)
            }},
            { SkillId.FlameBreath, new SkillDefinition {
                id = SkillId.FlameBreath, displayName = "Ateş Nefesi",
                description = "Önündeki konide yakıcı alev dalgası püskürtür.",
                cooldown = 0.85f, baseDamage = 23f, color = new Color(0.98f, 0.57f, 0.24f)
            }}
        };

        public static readonly Dictionary<PassiveId, PassiveDefinition> Passives = new Dictionary<PassiveId, PassiveDefinition>
        {
            { PassiveId.CursedCore, new PassiveDefinition { id = PassiveId.CursedCore, displayName = "Lanet Çekirdeği", description = "Tüm saldırı hasarı +%16 artar.", bonusPerLevel = 0.16f, color = new Color(0.75f, 0.52f, 0.99f) }},
            { PassiveId.HasteBoots, new PassiveDefinition { id = PassiveId.HasteBoots, displayName = "Shunpo Çizmesi", description = "Hareket hızı +%12 ve oto atılım süresi kısalır.", bonusPerLevel = 0.12f, color = new Color(0.20f, 0.83f, 0.60f) }},
            { PassiveId.DomainRing, new PassiveDefinition { id = PassiveId.DomainRing, displayName = "Alan Yüzüğü", description = "Tüm saldırı boyutu ve menzili +%16 büyür.", bonusPerLevel = 0.16f, color = new Color(0.22f, 0.74f, 0.97f) }},
            { PassiveId.FocusScroll, new PassiveDefinition { id = PassiveId.FocusScroll, displayName = "Odak Parşömeni", description = "Saldırı bekleme süresi -%10 azalır.", bonusPerLevel = 0.10f, color = new Color(0.98f, 0.75f, 0.14f) }},
            { PassiveId.TitanArmor, new PassiveDefinition { id = PassiveId.TitanArmor, displayName = "Dev Zırhı", description = "+22 Maks Can ve alınan hasar -%8 azalır.", bonusPerLevel = 0.08f, color = new Color(0.96f, 0.25f, 0.37f) }},
            { PassiveId.MagnetCharm, new PassiveDefinition { id = PassiveId.MagnetCharm, displayName = "Ruh Tılsımı", description = "XP toplama menzili +%35 ve kazanılan XP +%14.", bonusPerLevel = 0.35f, color = new Color(0.51f, 0.55f, 0.97f) }}
        };

        public static readonly Dictionary<EnemyId, EnemyDefinition> Enemies = new Dictionary<EnemyId, EnemyDefinition>
        {
            { EnemyId.CurseSlime, new EnemyDefinition { id = EnemyId.CurseSlime, displayName = "Lanet Ruhu", maxHp = 28f, moveSpeed = 2.15f, contactDamage = 10f, radius = 0.42f, xpValue = 10f, color = new Color(0.66f, 0.33f, 0.97f) }},
            { EnemyId.ShadowNinja, new EnemyDefinition { id = EnemyId.ShadowNinja, displayName = "Gölge Ninjası", maxHp = 40f, moveSpeed = 3.0f, contactDamage = 12f, radius = 0.42f, xpValue = 16f, color = new Color(0.22f, 0.74f, 0.97f) }},
            { EnemyId.CrimsonOni, new EnemyDefinition { id = EnemyId.CrimsonOni, displayName = "Kızıl Oni", maxHp = 96f, moveSpeed = 1.75f, contactDamage = 18f, radius = 0.62f, xpValue = 28f, color = new Color(0.94f, 0.27f, 0.27f) }},
            { EnemyId.SoulArcher, new EnemyDefinition { id = EnemyId.SoulArcher, displayName = "Ruh Okçusu", maxHp = 52f, moveSpeed = 1.95f, contactDamage = 14f, radius = 0.45f, xpValue = 22f, isRanged = true, color = new Color(0.96f, 0.62f, 0.04f) }},
            { EnemyId.BossKing, new EnemyDefinition { id = EnemyId.BossKing, displayName = "LANETLER KRALI", maxHp = 1400f, moveSpeed = 2.05f, contactDamage = 26f, radius = 1.05f, xpValue = 180f, isBoss = true, color = new Color(0.98f, 0.44f, 0.52f) }},
            { EnemyId.BossTitan, new EnemyDefinition { id = EnemyId.BossTitan, displayName = "GÖLGE TİTANI", maxHp = 2100f, moveSpeed = 1.7f, contactDamage = 30f, radius = 1.2f, xpValue = 250f, isBoss = true, color = new Color(0.51f, 0.55f, 0.97f) }}
        };

        public static HeroDefinition GetHero(HeroId id)
        {
            foreach (var h in Heroes)
                if (h.id == id) return h;
            return Heroes[0];
        }
    }
}
