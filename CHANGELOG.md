# Changelog

Bu dosya **AnimeArenaMobile** projesinde yapılan tüm önemli değişiklikleri kayıt altına alır.

Biçim [Keep a Changelog](https://keepachangelog.com/tr/1.1.0/) standardını temel alır ve proje [Semantic Versioning](https://semver.org/) sürümlemesini kullanır.

---

## [Unreleased]

- Henüz yayınlanmamış değişiklik yok.

---

## [3.1.1] - 2026-12-18

### Değiştirilen Dosyalar
- `Assets/_Game/Scripts/Core/GameManager.cs`
- `Assets/_Game/Scripts/Player/PlayerController.cs`
- `Assets/_Game/Art/**/*.png.meta` (16 adet sprite `.meta` dosyasında Unity tarafından üretilen `spriteID` alanları)

### Temizlik & Düzeltmeler
- Unity Play Mode doğrulaması sonrası `GameManager.cs` ve `PlayerController.cs` içindeki geçici `[AnimeArena][Ground]` ve `[AnimeArena][Spawn]` `Debug.Log` satırları ile geçici sayaç/yardımcı metot kaldırıldı.
- Unity 6 yeniden içe aktarma sırasında oluşan tekil sprite `spriteID` alanları kaydedildi.

---

## [3.1.0] - 2026-12-18

### Değiştirilen Dosyalar
- `Assets/_Game/Art/**/*.png.meta` (17 adet piksel sanat import ayarı)
- `Assets/_Game/Resources/AnimeArenaAssets.asset`
- `Assets/_Game/Scripts/Core/GameManager.cs`
- `Assets/_Game/Scripts/Core/GameData.cs`
- `Assets/_Game/Scripts/Player/PlayerController.cs`
- `Assets/_Game/Scripts/Combat/EnemyController.cs`
- `Assets/_Game/Scripts/Combat/ProjectileBehaviour.cs`
- `Assets/_Game/Scripts/Combat/VisualEffectBehaviour.cs`
- `Assets/_Game/Scripts/UI/UIManager.cs`

### Düzeltilenler & Eklenenler
- **Görünmezlik & Çoklu Dilimleme Düzeltmesi (`*.png.meta`, `AnimeArenaAssets.asset`)**:
  - `Characters/`, `Enemies/`, `Skills/` ve `VFX/` altındaki tüm 16 piksel sanat PNG dosyasının import ayarları `Sprite (2D and UI)`, `Single` modu (`spriteMode: 1`), `Point` filtreleme, `Compression: None` ve oyun içi hedef boyutlara kalibre edilmiş `spritePixelsToUnits` değerleriyle (mevcut GUID'ler korunarak) güncellendi.
  - `Textures/Kadim Japon taş avlusu döşemesi.png.meta` `Default` doku, `Wrap Mode: Repeat`, `Point` filtreleme ve `Compression: None` olarak ayarlandı.
  - `AnimeArenaAssets.asset` tüm sprite referansları `Single` (`fileID: 21300000`) ve zemin dokusu `Texture2D` (`fileID: 2800000`) olacak şekilde bağlandı; ters bağlanmış `ultExplosionSprite` ve `hitSparkSprite` alanları düzeltildi.
- **URP 2D Zemin Düzeltmesi (`GameManager.cs`)**: `SetupInfiniteGround()` içindeki Built-in `Unlit/Texture` 3D Quad kaldırılıp URP 2D uyumlu, `SpriteDrawMode.Tiled` ve `sortingOrder = -100` kullanan `SpriteRenderer` sonsuz zemin sistemine geçirildi.
- **Özel VFX Renk Tonu & Güvenli Yedekler (`VisualEffectBehaviour.cs`, `ProjectileBehaviour.cs`, `PlayerController.cs`, `EnemyController.cs`)**: Özel VFX/mermi sprite'ları atandığında `Color.white` tonu kullanıldı (beceri renk tonu yalnızca prosedürel yedeklerde korunur); geçersiz/boş sprite durumlarında prosedürel yedek ve geçici spawn `Debug.Log` çıktıları eklendi.
- **Kahraman İsimleri (`GameData.cs`)**: `HeroId` enum değerleri (`Sorcerer`, `Swordsman`, `Windblade`) korunarak görünen isimler `Gojo`, `Guts` ve `Luffy` olarak güncellendi.
- **Seviye Atlama Kart İkonları (`UIManager.cs`)**: `UpgradeChoice.Icon` dolu olduğunda seviye atlama kartlarında oran korunarak (`preserveAspect = true`) görüntülenmesi eklendi.

---

## [3.0.0] - 2026-12-18

### Genel Bakış
- **Unity 6 (`6000.7.1f1`)** ve **URP 2D** altyapısı üzerinde, harici UI paketi (TextMeshPro vb.) gerektirmeden yerleşik uGUI ve prosedürel yedek varlıklarla çalışan 9:16 dikey portre mobil arena hayatta kalma oyunu temel sürümü.
- Tüm oyun kodu `Assets/_Game/Scripts` altında modüler (`Core`, `Player`, `Combat`, `UI`, `Setup`, `Editor`) yapıda konumlandırıldı.

### Eklenenler

#### Kurulum & Editör Araçları (`Setup`, `Editor`)
- **`AnimeArenaBootstrapper`**: Boş sahnede bile 60 FPS portre kamera (9:16, 1080x1920), `EventSystem`, `MobileCanvas`, `AudioManager`, `UIManager`, `FloatingJoystick`, `GameManager` ve `AssetRegistry` sistemlerini otomatik kurar.
- **`AnimeArenaMenu`**: Unity üst menüsüne `Anime Arena > 1. Asset Registry Olustur` ve `Anime Arena > 2. Sahneyi Otomatik Kur` kısayollarını ekler.

#### Çekirdek Sistemler & Veri (`Core`)
- **`GameManager`**: `Title`, `Playing`, `LevelUp`, `Paused`, `GameOver` akışı; sonsuz kayan zemin, yumuşak kamera takibi ve kamera sarsıntısı; dinamik düşman dalgaları ve zamanlı boss doğurma (75. sn'de ilk boss, ardından 85 sn aralıkla); XP/seviye atlama, 2 haklı kart yenileme (Reroll), kombo sayacı ve `PlayerPrefs` ile en iyi süre/leş/oto-mod kaydı.
- **`GameData` (`GameDatabase`)**:
  - **3 Kahraman**: *Lanet Büyücüsü* (`Sorcerer`), *Kara Kılıçlı* (`Swordsman`), *Rüzgar Kılıççısı* (`Windblade`).
  - **10 Aktif Yetenek**: `HollowPurple`, `Dragonslayer`, `TornadoSlash`, `KameBeam`, `ChainsawRush`, `ShadowShuriken`, `GoldenWorld`, `AtField`, `BlackMoon`, `FlameBreath`.
  - **5 Yetenek Evrimi (Sinerji)**: *Sonsuz Boşluk %200*, *Kanlı Berserk*, *Kral Haki Fırtınası*, *Ultra İçgüdü Işını*, *Rasen-Shuriken*.
  - **6 Pasif Güçlendirme**: *Lanet Çekirdeği*, *Shunpo Çizmesi*, *Alan Yüzüğü*, *Odak Parşömeni*, *Dev Zırhı*, *Ruh Tılsımı*.
  - **6 Düşman Türü**: *Lanet Ruhu*, *Gölge Ninjası*, *Kızıl Oni*, *Ruh Okçusu* (menzilli) ve 2 Boss (*LANETLER KRALI*, *GÖLGE TİTANI*).
- **`AssetRegistry`**: Özel zemin dokusu, karakter/düşman sprite'ları, yetenek ikonları, VFX prefab/sprite'ları ve ses/müzik klipleri için merkezi `ScriptableObject` (`Assets/_Game/Resources/AnimeArenaAssets.asset`).
- **`RuntimeSpriteFactory`**: Özel görsel atanmadığında pikselsiz, anti-aliased prosedürel sprite, halka, elmas, kesik yayı ve zemin dokusu üretimi; yerleşik font (`LegacyRuntime.ttf` / OS yedek) çözümü.
- **`AudioManager`**: Özel `AudioClip` oynatma ve harici ses dosyası olmadığında prosedürel sentez SFX (`Hit`, `Slash`, `Dash`, `Ult`, `TimeStop`, `LevelUp`, `Hurt`, `Xp`) ile BGM yönetimi.

#### Oyuncu & Yetenek Motoru (`Player`)
- **`PlayerController`**: `FloatingJoystick` ve klavye girişi, zırh/hasar hesaplaması, dokunulmazlık penceresi, ayak altı ulti enerji halkası, **Tam Oto Ulti** (pasif + leş dolumu ile %100'de anında tetiklenme) ve **Tam Oto Atılım (Shunpo)** sistemi.
- **`SkillSystem`**: 10 aktif yeteneğin bekleme süresi tabanlı otomatik kullanımı, dönen yörünge bıçakları (`TornadoSlash`), enerji bariyeri (`AtField`), zaman durdurma (`GoldenWorld`) ve pasif sinerjili evrim mekanikleri.

#### Savaş, Mermi & Efektler (`Combat`)
- **`EnemyController`**: Yakın dövüş ve mesafe koruyan menzilli yapay zekâ, boss çoklu mermi paterni, zaman durdurma desteği, geri tepme, kritik vuruş ve zemin gölgesi.
- **`ProjectileBehaviour`**: Delici (`pierce`), seken (`bounce`), düşman çeken kara delik (`VoidHole`), alan patlamalı `RasenShuriken` ve düşman mermileri (`EnemyShot`).
- **`VisualEffectBehaviour` & `FloatingTextBehaviour`**: Kesik yayları, enerji ışınları, patlama halkaları, vuruş kıvılcımları ve uçuşan hasar/durum metinleri.
- **`XpGemBehaviour`**: Oyuncunun mıknatıs menziline girdiğinde çekilen XP elmasları.

#### Mobil Arayüz (`UI`)
- **`FloatingJoystick`**: Dokunulan konumda açılan dinamik başparmak joystick'i (dokunmatik + fare destekli).
- **`UIManager`**: Çalışma zamanında yerleşik uGUI ile kurulan 9:16 dikey portre arayüzü — Ana Menü (kahraman seçimi, rekorlar, oto/ses anahtarları), Oyun İçi HUD (XP, HP, süre, leş, kombo, OTO/Duraklat, Ulti/Atıl göstergeleri), Evrim öncelikli Seviye Atlama ekranı, Duraklatma ve Oyun Sonu ekranları.

#### Proje Altyapısı
- Unity 6 için kök `.gitignore` dosyası ve proje değişiklik günlüğü (`CHANGELOG.md`) eklendi.
