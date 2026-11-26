# YMH219 - OpenCV ile Yüz Algılama ve Tanıma

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.
OpenCvSharp kütüphanesi ile kameradan veya resim dosyasından alınan görüntüde yüzleri algılayan ve
kullanıcının oluşturduğu küçük yerel örnek küme üzerinde temel yüz tanıma yapan bir Windows Forms uygulamasıdır.

> **Kapsam:** Uygulama yalnızca ders kapsamında, yerel ve gönüllü örneklerle (veya öğrencinin kendi yüzüyle) kullanılmak içindir.
> İzinsiz kimlik takibi, gizli görüntü toplama veya uzaktan izleme amacıyla kullanılmamalıdır.
> Örnek yüz görüntüleri depoya yüklenmez (`.gitignore`).

## Kullanılan Teknolojiler

- C# / .NET 10 (net10.0-windows), Windows Forms
- NuGet:
  - **OpenCvSharp4.Windows** (OpenCV + Windows native kütüphaneleri, face modülü dahil)
  - **OpenCvSharp4.Extensions** (`Mat` → `Bitmap` dönüşümü)
- Yüz algılama: Haar Cascade (`Models/haarcascade_frontalface_default.xml`)
- Yüz tanıma: LBPH (`LBPHFaceRecognizer`)

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/yusufdursn0/YMH219-FaceRecognition.git`
2. `YMH219-FaceRecognition.sln` dosyasını Visual Studio ile açın (NuGet paketleri otomatik geri yüklenir).
3. `F5` ile çalıştırın.

Komut satırından: `dotnet run --project FaceRecognition`

### Kullanım adımları

1. **Kamera Başlat** ile kamerayı açın (veya **Görüntü Seç** ile bir resim seçin).
2. Yüz algılanınca etrafına dikdörtgen çizilir.
3. **Etiket** kutusuna isim yazıp **Yüzü Örnek Ekle**'ye basın (farklı açılardan 5-10 örnek önerilir).
4. En az **iki farklı etiket** için örnek ekleyin (ör. kendi yüzünüz için iki farklı durum: `Yusuf_gozluklu`, `Yusuf_gozluksuz`).
5. **Modeli Eğit**'e basın. Artık algılanan yüzlerin üzerinde tahmin edilen etiket ve güven skoru görünür.

## Temel Özellikler

- Kamera görüntüsü veya seçilen resim PictureBox'ta gösterilir.
- Algılanan her yüz dikdörtgen ile işaretlenir; **aynı karede birden fazla yüz** desteklenir.
- Tahmin edilen etiket ve **güven skoru** hem görüntü üzerinde hem de sonuç listesinde gösterilir.
  Eşik değerinin üzerindeki eşleşmeler "Bilinmiyor" olarak gösterilir.
- **Kamera Başlat / Durdur** ve **Görüntü Seç** işlevleri.
- Örnek ekleme ve eğitim ekranı; etiket başına örnek sayısı listelenir.
- İsteğe bağlı: algılanan yüzleri `DetectedFaces` klasörüne kaydetme.
- Kamera açılamazsa, model dosyası bulunamazsa veya eğitim için yeterli veri yoksa kullanıcıya hata mesajı gösterilir.

## Sınıf Yapısı

| Sınıf | Görevi |
|-------|--------|
| `CameraManager` | VideoCapture ile kamerayı açma/kapama ve kare okuma |
| `FaceDetector` | Haar Cascade modelini yükleme ve yüz konumlarını bulma |
| `FaceRecognizerService` | Örnek kaydetme, LBPH modelini eğitme, tahmin ve güven skoru |
| `PredictionResult` | Tahmin sonucu (etiket, güven, mesafe) |
| `MainForm` | Arayüz, timer ile kare işleme, çizim |

### Klasörler (çalışma zamanında exe yanında oluşur)

```
Dataset/<etiket>/*.png   -> eğitim örnekleri (100x100 gri)
DetectedFaces/*.png      -> isteğe bağlı kaydedilen yüzler
Models/                  -> haarcascade modeli
```

## Ekran Görüntüleri

**Ana ekran (model yüklendi)**

![Ana ekran](screenshots/ana-ekran.png)

**Yeterli örnek olmadan eğitim denendiğinde hata kontrolü**

![Eğitim hatası](screenshots/egitim-hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Haar Cascade yalnızca öne bakan yüzlerde iyi çalışır; yan profil ve kötü ışıkta algılama zayıflar.
- LBPH basit bir yöntemdir; az örnekle doğruluk sınırlıdır. Güven skoru LBPH mesafesinden yaklaşık olarak hesaplanır.
- Kamera görüntüsü UI thread'deki Timer ile işlendiği için yavaş bilgisayarlarda kare hızı düşebilir.

## Öğrenci

- **Ad Soyad:** Yusuf Dursun
- **Öğrenci No:** _________
