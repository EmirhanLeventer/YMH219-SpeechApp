# YMH219 — Speech-to-Text / Text-to-Speech Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. **Windows Forms** ile yapılmış, iki işlevi olan
bir konuşma uygulamasıdır:

- **Text-to-Speech (TTS):** Metin kutusuna yazılan yazıyı **Türkçe** olarak seslendirir.
- **Speech-to-Text (STT):** Mikrofondan alınan **Türkçe** konuşmayı yazıya çevirip metin alanına aktarır.

Konuşma tanıma **internet bağlantısı gerektirmez**; tamamen bilgisayarda çalışır.

## Kullanılan Teknolojiler ve NuGet Paketleri

- **C# / .NET 8** (`net8.0-windows10.0.19041.0`, Windows 10/11)
- **Windows Forms** (arayüz)
- **Windows.Media.SpeechSynthesis** (Windows'un yerleşik konuşma sentezleyicisi) + `MediaPlayer` ile seslendirme;
  Türkçe **Microsoft Tolga** sesi Windows ile birlikte gelir
- **[Vosk](https://alphacephei.com/vosk/)** (NuGet: `Vosk` 0.3.38): çevrimdışı konuşma tanıma, Türkçe model ile
- **[NAudio](https://github.com/naudio/NAudio)** (NuGet: `NAudio` 2.2.1): mikrofondan ses alma
- **System.Text.Json**: Vosk sonuçlarını (JSON) okuma

## Temel Özellikler

**Metni Seslendir (TTS)**
- **Seslendir**, **Duraklat / Devam Et**, **Durdur** ve **Temizle** butonları
- Kurulu sesler arasından **ses seçimi** (varsayılan: Microsoft Tolga - Türkçe)
- **Konuşma hızı** ayarı (0.5x – 2.0x)

**Konuşmayı Yazıya Çevir (STT)**
- **Dinlemeyi Başlat / Durdur**: mikrofondan konuşma alınır
- Konuşurken anlaşılan kısım **anlık** olarak gri yazıyla gösterilir
- Kesinleşen her cümle **metin alanına** eklenir
- **Zaman damgalı sonuç listesi**: `[21:24:08] merhaba bugün hava çok güzel`
- Tanınan metni ve sonuçları **.txt dosyasına kaydetme**

**Genel**
- Üstteki renkli etiket **aktif işlemi** gösterir: ● HAZIR / ● SESLENDİRİLİYOR... / ● SESLENDİRME DURAKLATILDI /
  ● DİNLENİYOR (mikrofon açık)
- **Hata yönetimi:** mikrofon yoksa veya açılamıyorsa, konuşma modeli yoksa veya bozuksa, bilgisayarda ses yoksa,
  kayıt sırasında mikrofon çıkarılırsa uygulama kapanmaz, **anlaşılır bir hata mesajı** gösterilir

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download) ve bir mikrofon.

### 1. Türkçe konuşma modelini indirin (yalnızca STT için, bir kez)

Model dosyaları büyük olduğu için (~35 MB) depoya eklenmemiştir.

1. [vosk-model-small-tr-0.3.zip](https://alphacephei.com/vosk/models/vosk-model-small-tr-0.3.zip) dosyasını indirin
   (tüm modeller: https://alphacephei.com/vosk/models).
2. Zip'in içindeki `vosk-model-small-tr-0.3` klasörünün **içindekileri** `SpeechApp/model/` klasörüne çıkarın.
   Sonuçta `SpeechApp/model/final.mdl` dosyası bulunmalıdır.

Model yoksa uygulama yine açılır; seslendirme çalışır, "Dinlemeyi Başlat"a basınca modelin bulunamadığı söylenir.

### 2. Çalıştırın

```bash
dotnet run --project SpeechApp
```

Visual Studio 2022 ile: `SpeechApp.sln` → **F5**. NuGet paketleri ilk derlemede otomatik indirilir.

## Ekran Görüntüleri

**Metni seslendirme**
![Seslendirme](screenshots/1_seslendirme.png)

**Konuşmayı yazıya çevirme: mikrofonla deneme, anlık metin ve zaman damgalı sonuçlar**
![Yazıya çevirme](screenshots/2_yaziya_cevirme.png)

**Boşta (● HAZIR): dinleme bittikten sonra tanınan metin ve sonuçlar**
![Hazır](screenshots/3_hazir.png)

## Proje Yapısı (Nesne Tabanlı Tasarım)

| Dosya | Sorumluluk |
|-------|------------|
| `TextToSpeechService.cs` | Metni sese çevirir ve çalar; seslendir, duraklat, devam, durdur; ses ve hız seçimi |
| `SpeechState.cs` | Seslendirme durumu: `Idle`, `Speaking`, `Paused` |
| `SpeechToTextService.cs` | Mikrofondan ses alır (NAudio), Vosk modeli ile yazıya çevirir; anlık ve kesin sonuçları olaylarla bildirir |
| `RecognitionResult.cs` | Tanınan bir cümle ve tanındığı zaman |
| `ResultFileWriter.cs` | Tanınan metni ve sonuçları `.txt` dosyasına yazar |
| `SpeechServiceException.cs` | Kullanıcıya gösterilecek anlaşılır hata (mikrofon, model, ses) |
| `MainForm.cs` | Arayüz: butonlar, durum etiketi, sonuç listesi, hata mesajları |

## Bilinen Sınırlamalar

- Yalnızca **Windows 10/11**'de çalışır.
- Konuşma tanıma için Türkçe model **ayrıca indirilmelidir** (yukarıdaki adımlar). Küçük model kullanıldığı için
  gürültülü ortamda veya hızlı konuşmada bazı kelimeler yanlış tanınabilir; noktalama işareti eklenmez.
- Windows **Ayarlar > Gizlilik > Mikrofon** bölümünde masaüstü uygulamalarının mikrofon erişimi kapalıysa
  mikrofon sessiz kayıt yapar ve hiçbir şey tanınmaz.
- Hız değişikliği bir sonraki **Seslendir**'de geçerli olur (çalan seslendirmeyi değiştirmez).
- Seçilebilen sesler bilgisayarda kurulu olanlarla sınırlıdır.

## Öğrenci

- **Ad Soyad:** Emirhan LEVENTER
- **Öğrenci No:** 250542004
