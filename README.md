# İYTE Kütüphanesi: Anomali Oyunu

İYTE kütüphanesinin üst katında geçen, *The Exit 8* tarzı birinci şahıs anomali bulma oyunu. Oyuncu aynı koridoru tekrar tekrar geçer ve her turda bir şeyin değişip değişmediğine karar verir.

Bu bir deneme / öğrenme projesidir. Amaç düşük gereksinimli, yapması kolay bir prototiptir.

> Durum: Repo iskeleti hazır, gri kutu prototipi sırada. Tüm tasarım için [Docs/GDD.md](Docs/GDD.md).

## Kurulum

| Gereksinim | Sürüm |
| --- | --- |
| Unity | **TODO: güncel LTS sürümü belirlenip buraya yazılacak** (herkes aynısını kurmalı) |
| Render pipeline | URP |
| Git LFS | Gerekli (`git lfs install`) |

```bash
git lfs install
git clone <repo-url>
```

Unity Hub'dan klasörü "Add project from disk" ile aç.

### Unity proje ayarları (projeyi ilk oluşturan kişi ayarlar)

- Edit > Project Settings > Editor > **Asset Serialization: Force Text**
- Edit > Project Settings > Editor > **Version Control Mode: Visible Meta Files**
- Input: yeni **Input System** paketi

## Repo ve branch yapısı

- `main`: oynanabilir sürüm
- `develop`: günlük geliştirme
- `feature/<isim>`: her iş için ayrı branch, `develop`'a PR ile birleşir

`.meta` dosyalarını **mutlaka** commit'le. Büyük dosyalar (model, doku, ses) Git LFS ile gider; küçük doku ve `.ogg` ses kullan.

## Klasör yapısı

```
Assets/_Project
  Art/        Models, Textures, Materials
  Audio/
  Prefabs/    Anomalies, Environment
  Scenes/
  Scripts/    Core, Player, Anomalies
  ScriptableObjects/
Docs/         GDD, referanslar
```

## Katkı kuralları (asset)

- Asset Store'dan indirilen asset repoya konmaz.
- Sadece CC0 / CC BY kaynaklar (Kenney, Poly Haven, ambientCG, Freesound CC0...). CC-NC ve CC-ND alınmaz.
- Her üçüncü taraf asset [CREDITS.md](CREDITS.md)'ye eklenir.
- Kütüphane fotoğraf kullanılmadan, elle modellenir. Kütüphanedeki tablolar taranmaz (telif).
- Okul adı/logosu kullanılacaksa public yapmadan önce okula sorulur.

## Lisans

- Kod: [MIT](LICENSE)
- Kendi yaptığımız model, doku, ses: CC BY 4.0
- Üçüncü taraf asset'ler: kendi lisansları, bkz. [CREDITS.md](CREDITS.md)
