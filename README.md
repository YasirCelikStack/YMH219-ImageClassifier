# YMH219-ImageClassifier — ML.NET ile Görüntü Sınıflandırma

Bir resmin hangi kategoriye ait olduğunu tahmin eden Windows Forms uygulaması.
Model **ML.NET** ile **kodla** eğitilir (transfer learning, MobileNetV2); ardından eğitilen model
uygulama içinden çağrılarak tahmin alınır. Veri seti **9 kategori** içerir:

- **5 çiçek:** Papatya, Karahindiba, Gül, Ayçiçeği, Lale
- **4 hayvan:** Siyam kedisi, Tekir kedi, Kaplan, Zebra

> Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi

## Ekran Görüntüleri

| Tahmin | Eğitim |
|---|---|
| ![Tahmin ekranı](screenshots/tahmin.png) | ![Eğitim ekranı](screenshots/egitim.png) |

![Toplu tahmin](screenshots/toplu.png)

## Kullanılan Teknolojiler / NuGet Paketleri

| Teknoloji | Görevi |
|---|---|
| C# / .NET 10, Windows Forms | Uygulama ve arayüz |
| `Microsoft.ML` 4.0.2 | ML.NET çekirdeği (MLContext, veri işleme, değerlendirme) |
| `Microsoft.ML.ImageAnalytics` 4.0.2 | Resim dosyalarını bayt olarak okuma (`LoadRawImageBytes`) |
| `Microsoft.ML.Vision` 4.0.2 | Görüntü sınıflandırma eğiticisi (`ImageClassificationTrainer`) |
| `SciSharp.TensorFlow.Redist` 2.3.1 | ML.NET Vision'ın kullandığı TensorFlow (CPU, Windows x64) |

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/YasirCelikStack/YMH219-ImageClassifier.git
   ```
2. `YMH219-ImageClassifier.slnx` dosyasını **Visual Studio** ile açın.
   NuGet paketleri ilk derlemede otomatik indirilir.
3. **F5** ile çalıştırın. (Proje x64 derlenir; TensorFlow yalnızca 64 bit çalışır.)
4. İlk açılışta model yoktur; uygulama **Eğitim** sekmesini açar.
   **Modeli Eğit** düğmesine basın. Eğitim bilgisayara göre 1-5 dakika sürer.
   - İlk eğitimde önceden eğitilmiş MobileNetV2 ağı internetten indirilir.
5. Eğitim bitince **Tahmin** sekmesinde **Resim Seç...** ya da **Rastgele Test Resmi** ile deneyin.

Eğitilen model `bin\...\Model\model.zip` olarak kaydedilir; uygulama sonraki açılışlarda
modeli otomatik yükler (tekrar eğitmeye gerek yoktur).

## Uygulamanın Temel Özellikleri

**Tahmin**
- Resim seçme (dosya diyaloğu) veya PictureBox'a **sürükle-bırak**
- Seçilen resim PictureBox'ta gösterilir (dosya kilitlenmez)
- Tahmin edilen kategori ve **güven skoru (olasılık)**
- **Tüm sınıfların olasılıkları** çubuk grafikle
- Model kararsızsa uyarı (güven düşük ya da ilk iki sınıf birbirine çok yakın)

**Eğitim (kodla)**
- Veri seti klasörünü seçme; her alt klasör bir kategori
- Epoch ve batch boyutu ayarı
- Canlı ilerleme çubuğu ve eğitim günlüğü
- Eğitim sonunda test doğruluğu, sınıf başına kesinlik/duyarlılık ve **karışıklık matrisi**

**Toplu tahmin (isteğe bağlı geliştirmeler)**
- Bir klasördeki tüm resimleri tahmin etme (alt klasörler dahil)
- Alt klasör adı bilinen bir etiketse doğru/yanlış işaretleme ve toplam doğruluk
- Sonuçları **CSV dosyasına kaydetme** (Excel'de Türkçe karakterlerle açılır)
- Satıra çift tıklayınca resmi Tahmin sekmesinde açma

**Hata yönetimi**
- Model dosyası yok/bozuk → anlaşılır mesaj, eğitime yönlendirme
- Dosya yok, boş, çok büyük, desteklenmeyen uzantı → uyarı
- Uzantısı `.jpg` olup içeriği resim olmayan dosya → dosya imzası (ilk baytlar) kontrolü
- Veri setinde 2'den az kategori ya da az resimli kategori → uyarı
- TensorFlow yüklenemezse veya MobileNetV2 indirilemezse → çözüm önerili mesaj
- Eğitim sürerken pencere kapatılırsa onay sorulur

## Veri Seti ve Eğitim Ortamı

| Bilgi | Değer |
|---|---|
| Çiçek resimleri | TensorFlow *flower photos* setinin küçük alt kümesi (ML.NET örnek deposundaki `flower_photos_small_set`) |
| Hayvan resimleri | [Pexels](https://www.pexels.com)'ten indirildi (Pexels lisansı: ücretsiz kullanım) |
| Kategori sayısı | 9 — daisy, dandelion, roses, sunflowers, tulips, siamese cat, tabby cat, tiger, zebra |
| Eğitim klasörü (`Dataset/`) | Çiçeklerde kategori başına 35, hayvanlarda kategori başına _ resim, toplam **_** (uygulama bunun %80'i ile eğitir, %20'si ile test eder) |
| Ayrı test klasörü (`TestImages/`) | Her kategoriden 5 resim, toplam **45** — modelin eğitimde **hiç görmediği** resimler |
| Model | MobileNetV2 üzerine transfer learning (`ImageClassificationTrainer`), 224×224 giriş |
| Varsayılan ayarlar | 50 epoch (erken durdurma açık), batch 10, öğrenme oranı 0.01, seed 1 |
| Eğitim donanımı | CPU (GPU gerekmez) |

> Eğitim donanımım ve sonuçlarım: **CPU: Intel Core i7 (14. nesil)**, eğitim süresi: **_ sn**,
> test doğruluğu: **%_**, TestImages toplu tahmin doğruluğu: **_/45**.

Çiçek resimleri Creative Commons Attribution (CC BY 2.0) lisanslıdır; fotoğrafçıların listesi
`ImageClassifier/Dataset/LICENSE.txt` dosyasındadır. Hayvan resimleri Pexels lisansıyla kullanılmıştır;
dosya adlarında fotoğrafçının adı yer alır.

### Kendi veri setinizle eğitmek
Şu düzende bir klasör hazırlayıp **Eğitim → Klasör Seç...** ile seçin:
```
VeriSetim/
  kedi/    resim1.jpg, resim2.jpg, ...
  kopek/   resim1.jpg, ...
```
Her kategoride en az 5 resim olmalıdır (iyi sonuç için 30+ önerilir).

## Proje Yapısı ve Nesne Tabanlı Tasarım

```
ImageClassifier/
├── Data/
│   ├── ImageData.cs            Eğitim satırı: resim yolu + etiket
│   ├── ModelInput.cs           Tahmin girdisi: resmin baytları
│   └── ModelOutput.cs          Tahmin çıktısı: PredictedLabel + Score[]
├── ML/
│   ├── DatasetLoader.cs        Klasörü tarar → DatasetInfo (record); kuralları denetler
│   ├── ModelTrainer.cs         ML.NET eğitim hattı, değerlendirme, kaydetme
│   ├── ImageClassifierService.cs  Modeli yükler, tekli/toplu tahmin (IDisposable)
│   ├── ImageFileValidator.cs   Uzantı, boyut ve dosya imzası kontrolü
│   ├── ModelInfo.cs            model-info.json (etiket sırası, doğruluk, tarih)
│   ├── ModelPaths.cs           Model dosyalarının yolları
│   ├── PredictionResult.cs     ClassScore, PredictionResult, BatchItem (record)
│   ├── TrainingTypes.cs        TrainingSettings, TrainingProgress, TrainingReport
│   └── LabelNames.cs           İngilizce etiket (klasör adı) → Türkçe ad
├── Services/
│   └── PredictionCsvExporter.cs  Toplu sonuçları CSV'ye yazar
├── UI/
│   ├── ScoreBarsView.cs        Olasılık çubuklarını çizen özel kontrol (Control'den türetilmiş)
│   └── ImageLoader.cs          Resmi dosyayı kilitlemeden yükler
├── Form1.cs                    Sadece arayüz mantığı
├── Dataset/                    Eğitim resimleri (kategori = klasör adı)
└── TestImages/                 Eğitimde kullanılmayan deneme resimleri
```

- **Sorumlulukların ayrılması:** Form sadece arayüzle ilgilenir; eğitim `ModelTrainer`'da,
  tahmin `ImageClassifierService`'te, dosya kontrolü `ImageFileValidator`'da.
- **Özel hata sınıfları:** `InvalidImageException`, `DatasetException`, `ModelLoadException`,
  `TrainingException` — her hata türü arayüzde ayrı ve anlaşılır biçimde ele alınır.
- **Kalıtım:** `ScoreBarsView : Control` (`OnPaint` ezilerek çizim), hata sınıfları `: Exception`.
- **Değişmez veri tipleri:** sonuçlar ve ayarlar `record` olarak tanımlı.
- **Arka plan işleri:** eğitim ve tahmin `Task.Run` + `async/await` ile çalışır, arayüz donmaz;
  ilerleme `IProgress<T>` ile arayüze güvenle iletilir.
- **İş parçacığı güvenliği:** `PredictionEngine` güvenli olmadığı için `lock` ile korunur.

### Eğitim hattı (ModelTrainer)
1. `LoadFromEnumerable` → resim listesi `IDataView` olur, `ShuffleRows` ile karıştırılır.
2. `MapValueToKey` → metin etiketler sayısal anahtara çevrilir (alfabetik sıra).
3. `LoadRawImageBytes` → her resim dosyası bayt dizisi olarak okunur.
4. `TrainTestSplit` → %80 eğitim, %20 test.
5. `ImageClassification` (MobileNetV2) → önce her resmin özellikleri (bottleneck) çıkarılır,
   sonra sadece son katman bizim kategorilerimiz için eğitilir.
6. `Evaluate` → test setinde doğruluk, log-loss, karışıklık matrisi.
7. `MapKeyToValue` → tahmin edilen anahtar tekrar metne çevrilir; model `model.zip` olarak kaydedilir.

## Bilinen Sınırlamalar / Geliştirme Notları

- Sadece **64 bit Windows**'ta çalışır (TensorFlow kütüphanesi nedeniyle). ARM işlemcili Windows desteklenmez.
- İlk eğitim için internet gerekir (MobileNetV2 ağı indirilir).
- Model yalnızca eğitildiği kategorileri bilir: araba resmi verilirse bile 9 kategoriden birini seçer
  (kapalı küme sınıflandırma).
  Bu durumda güven skoru genelde düşüktür ve uygulama "kararsız" uyarısı gösterir.
- Veri seti küçük olduğu için benzer görünen türler (ör. karahindiba–ayçiçeği, siyam–tekir kedi) bazen karışabilir.
- Eğitim sırasında iptal düğmesi yoktur; eğitim bitene kadar diğer düğmeler kapalıdır.
- Geliştirme fikirleri: GPU ile eğitim, veri artırma (döndürme/çevirme), kamera ile canlı tahmin.

## Öğrenci

- **Ad Soyad:** Muhammet Yasir Çelik
- **Öğrenci No:** 250542010
- **Ders:** Nesne Tabanlı Programlama (YMH 219) — Fırat Üniversitesi, Yazılım Mühendisliği
