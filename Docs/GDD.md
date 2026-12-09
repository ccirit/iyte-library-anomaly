# İYTE Kütüphanesi: Anomali Oyunu (GDD v0.2)

İYTE kütüphanesinin üst katında geçen, *The Exit 8* tarzı bir anomali bulma oyunu. Oyuncu aynı koridoru tekrar tekrar geçer ve her turda bir şeyin değişip değişmediğine karar verir. Bu bir deneme / öğrenme projesidir. Amaç, düşük gereksinimli ve yapması kolay bir prototip çıkarmaktır.

> Durum: Fikir seçildi, teknik kararlar verildi. "Açık kararlar" bölümü ekip tartışması bekliyor.

---

## 1. Oyun özeti

- **Tür:** Birinci şahıs (FPS bakış), sadece yürüme, anomali bulma.
- **Platform:** PC.
- **Motor:** Unity (güncel LTS sürümü), URP.
- **Karakter ve animasyon:** Yok. Sadece kamera ve hareket.
- **Hedef:** Prototip. Belirli bir teslim tarihi yok, boş zamanlarda ilerlenecek.

## 2. Nasıl oynanır

1. Oyuncu tuvalet koridorundan ana koridora çıkar.
2. Ana koridorda ilerleyip ortamı inceler. Her turda ya **tek bir anomali** vardır ya da hiç yoktur.
3. Oyuncu kararını yürüyerek verir:
   - **Anomali var → başa dön:** Başlangıçtaki tuvalet koridoruna girer.
   - **Anomali yok → ilerle:** Koridorun sonundaki ara koridora girer (sağda veya solda, tura göre).
4. Doğru karar sayacı +1 artırır. Yanlış karar sayacı sıfırlar ve oyuncu baştan başlar.
5. Hedef sayıya ulaşınca oyun biter ve oyuncunun **bitirme süresi** gösterilir.

**Kural:** Oyuncu bir karar koridoruna biraz ilerlediğinde (trigger'a girdiğinde) kararını vermiş sayılır. Geri dönüş yoktur.

**Hedef sayı:** Tek bir ayarlanabilir değişkendir. Test için 2, final için 8 kullanılacak.

**Anomali olmama olasılığı:** Başlangıçta **%50**. Sonradan oyun testine göre azaltılabilir. Bu da Inspector'dan değiştirilebilir bir değişkendir.

## 3. Döngü ve teknik yaklaşım

Koridor sürekli yeniden oluşturulmaz. *The Exit 8*'de olduğu gibi **tek bir koridor** vardır. Oyuncu karar koridoruna girdiğinde ışınlanır ve bu sırada bir sonraki turun anomalisi hazırlanır (açılır/kapanır). Böylece performans çok hafif kalır: sahne yükleme yok, tek mekan var.

- Her anomali bir **prefab / ScriptableObject** olarak tanımlanır. Yeni anomali eklemek için sahneye dokunmak gerekmez, bu da iş bölümünü kolaylaştırır.
- Aynı anda **en fazla 1** anomali aktif olur.
- Aynı anomalinin üst üste gelmemesi için basit bir kural eklenir.
- İki karar koridoru da birer **trigger** olarak çalışır ve doğru/yanlış kararı hesaplar.

## 4. Mekan

- Sadece **üst kattaki ana koridor** modellenir.
- Tuvalet koridoru, oyuncunun başlangıç noktası ve "anomali var" kararının koridoru olarak kullanılır.
- Koridorun sonunda, "anomali yok" kararı için bir ara koridor bulunur.
- Kütüphane **fotoğraf kullanılmadan, elle modellenir**. Tekrar eden parçalar (duvar, tavan, raf, masa) modül/kit mantığıyla yapılır ki iş bölünebilsin.

## 5. Anomali türleri

Üç tür anomali olacak. Hepsi basit aç/kapa mantığıyla yapılabilir:

| Tür | Örnekler |
| --- | --- |
| **Görsel (obje)** | Bir tablonun farklı olması, masa düzenlerinin farklı olması |
| **Işık** | Işıkların flickerlanması |
| **Ses** | Araba çekin anonsu, çorba dağıtımı anonsu, rastgele çalan alarm |

Anomali listesi GDD'nin canlı bir parçasıdır. Ekip tartışılıp genişletilecek ve düzenlenecek.

**Tablolar notu:** Kütüphanedeki tablolar tek bir sanatçıya ait olduğu için taranıp kullanılmayacak (telif). Bunun yerine kamu malı eserler, CC0 görseller veya kendi çizdiğimiz resimler kullanılacak.

## 6. Arayüz ve akış

- **Ana menü:** Başlat ve Ayarlar. (Oyun direkt koridorda da başlatılabilir, tartışılacak.)
- **Esc menüsü:** Devam et / yeniden başlat. Yeniden başlatınca sayaç sıfırlanır.
- **Ayarlar:** Sadece ses seviyesi (AudioMixer ile tek slider). Başka ayar gerekirse eklenir.
- **Süre sayacı:** Oyun boyunca süre tutulur, bitişte ekranda gösterilir.
- **Bitiş ekranı:** Bitirme süresi ve yeniden oyna seçeneği.

## 7. Atmosfer ve görsel yön

- **Ton:** Sessiz, huzursuz edici. Ani korku (jumpscare) yerine gerilim.
- **Işık:** Loş floresan ışığı (flicker anomalisiyle uyumlu).
- **Stil:** Düşük gereksinim ve kolay üretim için **low-poly** öneriliyor. Gerçekçi stil iş yükünü çok artırır. *(Açık karar, bkz. bölüm 11.)*
- **Referanslar:** *The Exit 8* ve kütüphanenin gerçek fotoğrafları (sadece referans, oyuna girmeyecek).

## 8. Teknik kararlar

| Konu | Karar |
| --- | --- |
| Motor | Unity, güncel **LTS** sürümü. Herkes aynı sürümü kuracak, sürüm README'de yazılacak. |
| Render pipeline | **URP** (hafif, düşük gereksinim, post-processing destekli) |
| Girdi sistemi | **Yeni Input System** |
| Oyuncu kontrolü | Basit, kendi yazdığımız first-person controller (CharacterController). Asset Store paketi kullanılmayacak. |
| Ses | AudioMixer, tek ses seviyesi slider'ı |
| Unity proje ayarları | Asset Serialization: **Force Text**, Version Control: **Visible Meta Files** |

## 9. Repo ve lisans

- **Barındırma:** GitHub, **public** repo. Proje açık kaynak olacak.
- **Büyük dosyalar:** **Git LFS** kullanılacak (model, doku, ses). GitHub Free/Pro planlarında aylık 10 GiB bant genişliği ve 10 GiB depolama ücretsiz. Dosyaları küçük tutacağız (küçük dokular, `.ogg` ses).
- **Proje kurulumu:** Unity projesini bir kişi açıp repoya yükler. Diğerleri sonra clone eder. Ekip arkadaşları repoya "Collaborator" olarak eklenir.
- **Branch yapısı:** `main` (oynanabilir sürüm) + `develop` + feature branch'ler.

### Lisanslar

| İçerik | Lisans |
| --- | --- |
| Kod | **MIT** |
| Kendi yaptığımız model, doku, ses | **CC BY 4.0** |
| Üçüncü taraf asset'ler | Kendi lisanslarında kalır, `CREDITS.md`'de listelenir |

### Asset kuralları (public repo olduğu için önemli)

- Unity Asset Store'dan indirilen asset'ler **repoya konmaz** (lisans ihlali olur).
- Sadece **CC0 veya CC BY** gibi açık lisanslı kaynaklar kullanılır (ör. Kenney, Poly Haven, ambientCG, Freesound CC0).
- **CC-NC ve CC-ND** lisanslı içerikler alınmaz.
- Kullanılan her üçüncü taraf asset `CREDITS.md`'ye yazılır.
- Okul adı / logosu kullanılacaksa public yapmadan önce okula sorulur.

### Önerilen klasör yapısı

```
/Assets/_Project
  /Art        (Models, Textures, Materials)
  /Audio
  /Prefabs    (Anomalies, Environment)
  /Scenes
  /Scripts    (Core, Player, Anomalies)
  /ScriptableObjects
/Docs         (GDD, referanslar)
README.md, LICENSE, CREDITS.md, .gitignore, .gitattributes
```

## 10. Kapsam ve roller

| Alan | Not |
| --- | --- |
| Hedef | Oynanabilir prototip, tarih yok |
| Roller | Programlama, 3D modelleme/ortam, ses, anomali/level tasarımı. Herkes ilgisini çeken işi alır, deneyimsiziz. |
| Takvim | Boş zamanlarda ilerlenir |

**Önerilen sıra:**
1. Gri kutularla koridor + oyuncu hareketi
2. Döngü ve karar koridorları (trigger, ışınlanma, sayaç)
3. Anomali sistemi (ScriptableObject) + 3-5 deneme anomalisi
4. Menü, süre sayacı, ses ayarı
5. Gerçek kütüphane modellemesi ve cila
6. Anomali listesini genişletme ve oyun testi

## 11. Açık kararlar

- [ ] Görsel stil: low-poly mi, PS1 tarzı mı?
- [ ] Ana menü olacak mı, yoksa oyun direkt koridorda mı başlayacak?
- [ ] Rol dağılımı (kim ne yapacak?)
- [ ] Anomali listesinin ilk sürümü (kaç anomali, hangileri?)
- [ ] Aynı anomalinin tekrar gelme kuralı
- [ ] Okul adı/logosu kullanımı için izin gerekip gerekmediği
- [ ] Oyun adı

## 12. Riskler

- *The Exit 8*'e fazla benzeme riski var. Farkı kütüphane teması ve okula özel anomalilerde kuracağız.
- Tüm 3D iş yükü tek kişiye binmemeli. Modül/kit sistemi ile bölüşülecek.
- Anomali sayısı ve zorluk dengesi oyun testi (playtest) ile belirlenecek.
- Unity sürüm uyuşmazlığı ve `.meta` dosyalarının repoya girmemesi, ekip çalışmasında en sık sorun çıkaran konular.

## 13. Sonraki adım

Repo iskeleti kurulacak (`.gitignore`, `.gitattributes`, README, LICENSE, CREDITS, klasör yapısı), ardından gri kutu prototipine geçilecek.
