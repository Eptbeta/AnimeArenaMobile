# AnimeArenaMobile

**AnimeArenaMobile**, **Unity 6 (`6000.7.1f1`)** ve **URP 2D** ile geliştirilen, **9:16 dikey portre** mobil anime arena hayatta kalma oyunudur. Harici UI paketi (TextMeshPro, Cinemachine vb.) gerektirmeden yerleşik uGUI ve prosedürel görsel/ses yedekleriyle çalışır.

---

## Mevcut Sürüm: v3.0.0

### Öne Çıkan Özellikler
- **Tek Bileşenli Otomatik Kurulum (`AnimeArenaBootstrapper`)**: Boş bir sahnede bile 60 FPS portre kamera (1080×1920), `EventSystem`, `MobileCanvas`, `AudioManager`, `UIManager`, `FloatingJoystick`, `GameManager` ve `AssetRegistry` bileşenlerini otomatik olarak oluşturur.
- **Tam Oto Yetenek, Ulti & Atılım Akışı**:
  - **10 Aktif Yetenek + 5 Sinerji Evrimi**: Tüm yetenekler bekleme süresi dolduğunda otomatik ateşlenir (`SkillSystem`).
  - **Tam Oto Ulti**: Pasif dolum + düşman öldürme ile %100'e ulaştığında anında tetiklenir (`PlayerController`).
  - **Tam Oto Atılım (Shunpo)**: Bekleme süresi dolduğunda otomatik kaçar/atılır; HUD üzerinden tek dokunuşla **Tam Oto / Manuel** mod değiştirilebilir.
- **Mobil Dokunmatik Kontroller (`FloatingJoystick`)**: Ekranda parmağın dokunduğu konumda açılan dinamik başparmak joystick'i (dokunmatik + masaüstü fare/klavye destekli).
- **3 Oynanabilir Kahraman**: *Lanet Büyücüsü* (`Sorcerer`), *Kara Kılıçlı* (`Swordsman`), *Rüzgar Kılıççısı* (`Windblade`).
- **6 Pasif Güçlendirme & Kart Yenileme (Reroll)**: Seviye atladığında evrim öncelikli 3 kart seçimi ve koşu başına 2 kart yenileme hakkı.
- **Dalga & Boss Sistemi**: Zamanla artan düşman dalgaları (`CurseSlime`, `ShadowNinja`, `CrimsonOni`, `SoulArcher`) ve periyodik Boss karşılaşmaları (*LANETLER KRALI*, *GÖLGE TİTANI*).
- **Merkezi `AssetRegistry` + Prosedürel Yedek**: Özel sanat/ses varlıkları atanmadığında `RuntimeSpriteFactory` ve `AudioManager` prosedürel HD sprite ve sentez ses efektleriyle oyunu eksiksiz çalıştırır.

---

## Proje Yapısı

```text
Assets/
└── _Game/
    ├── Art/
    │   ├── Audio/        # bgm_battle.mp3, sfx_*.wav
    │   ├── Characters/   # hero_*.png (256-512px şeffaf PNG, sağa bakan)
    │   ├── Enemies/      # enemy_*.png, boss_*.png
    │   ├── Skills/       # 128x128 yetenek kart ikonları
    │   ├── Textures/     # ground_tile.png (512x512 seamless, Repeat)
    │   └── VFX/          # vfx_*.png veya Particle System prefabları
    ├── Resources/
    │   └── AnimeArenaAssets.asset   # AssetRegistry ScriptableObject
    └── Scripts/
        ├── Core/         # GameManager, GameData, AssetRegistry, AudioManager, RuntimeSpriteFactory
        ├── Player/       # PlayerController, SkillSystem
        ├── Combat/       # EnemyController, ProjectileBehaviour, VisualEffectBehaviour, XpGemBehaviour
        ├── UI/           # UIManager, FloatingJoystick
        ├── Setup/        # AnimeArenaBootstrapper
        └── Editor/       # AnimeArenaMenu
```

---

## Hızlı Başlangıç (Unity 6)

1. Projeyi **Unity 6 (`6000.7.1f1`)** ile açın.
2. Üst menüden **`Anime Arena > 1. Asset Registry Olustur`** (mevcut değilse) ve **`Anime Arena > 2. Sahneyi Otomatik Kur`** adımlarını çalıştırın.
3. Game penceresini **9:16 Portrait (1080×1920)** olarak ayarlayın ve **Play**'e basın.
4. Özel görsel veya ses eklemek için dosyaları `Assets/_Game/Art/` altındaki ilgili klasörlere yerleştirip `Assets/_Game/Resources/AnimeArenaAssets.asset` üzerinden Inspector ile bağlayın.

---

## Değişiklik Günlüğü

Tüm sürüm notları ve kod değişiklikleri için [CHANGELOG.md](CHANGELOG.md) dosyasına bakın.
