# YMH219-SpeechApp

Windows Forms ile yapılmış, ses ve metin arasında dönüşüm yapan bir uygulama. İki bölümden oluşuyor:

- **Metni Seslendir (Text-to-Speech):** Kutuya yazılan metin sesli okunuyor. Okuma başlatılabiliyor, duraklatılıp devam ettirilebiliyor, durdurulabiliyor.
- **Konuşmayı Metne Çevir (Speech-to-Text):** Mikrofondan alınan konuşma metne çevrilip saatiyle birlikte metin alanına yazılıyor.

Her iki bölümde de o an hangi işlemin yapıldığı durum etiketinde gösteriliyor.

YMH219 Nesne Tabanlı Programlama dersi ödevi olarak hazırlandı.

## Kullanılan Teknolojiler

- C#
- .NET 8 (Windows Forms)
- Visual Studio 2022
- System.Speech (NuGet paketi, sürüm 8.0.0)
  - `SpeechSynthesizer` ile metin okuma
  - `SpeechRecognitionEngine` ve `DictationGrammar` ile konuşma tanıma

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/cernline/YMH219-SpeechApp.git
   ```
2. `SpeechApp.sln` dosyasını Visual Studio ile açın. System.Speech paketi ilk derlemede otomatik indirilir.
3. F5 ile çalıştırın.

Komut satırından çalıştırmak için (.NET 8 SDK gerekli):
```
cd YMH219-SpeechApp
dotnet run --project SpeechApp
```

Konuşma tanıma için bilgisayarda bir mikrofon ve Windows'ta yüklü bir konuşma tanıma dili olması gerekiyor. Mikrofon izni Windows Ayarlar > Gizlilik ve güvenlik > Mikrofon bölümünden açılabilir.

## Özellikler

- Başlat butonu ile metin sesli okunuyor, boş metinde uyarı veriliyor
- Duraklat butonu okumayı duraklatıyor, aynı buton Devam Et olarak okumayı sürdürüyor
- Durdur butonu okumayı bitiriyor, Temizle butonu okumayı durdurup metni siliyor
- Okuma durumu (Hazır, Okunuyor, Duraklatıldı) renkli etiketle gösteriliyor, butonlar duruma göre açılıp kapanıyor
- Bilgisayarda yüklü sesler arasından ses seçilebiliyor, okuma hızı -10 ile 10 arasında ayarlanabiliyor
- Dinlemeyi Başlat ile mikrofondan konuşma dinleniyor, tanınan her cümle `[saat] metin` biçiminde yazılıyor
- Dinlemeyi Durdur ile dinleme bitiriliyor, Temizle ile tanınan metinler siliniyor
- Konuşma tanıma dili yüklü değilse, mikrofona erişilemiyorsa ya da dinleme bir hatayla biterse kullanıcıya hata mesajı gösteriliyor
- Türkçe konuşma tanıyıcı yüklüyse o, değilse bilgisayarda yüklü ilk tanıyıcı kullanılıyor
- Form kapanırken okuma ve dinleme durduruluyor, kullanılan nesneler serbest bırakılıyor

Kullanılan sınıflar:

| Sınıf | Görevi |
|---|---|
| `SpeechSynthesizer` | Metni varsayılan ses çıkışından okuyor; `SpeakAsync`, `Pause`, `Resume`, `SpeakAsyncCancelAll` kullanıldı |
| `SpeechRecognitionEngine` | Mikrofondan gelen sesi dikte dilbilgisiyle metne çeviriyor; `RecognizeAsync` ve `RecognizeAsyncCancel` kullanıldı |
| `Form1` | İki bölümün butonları, durum etiketleri, ses seçimi ve hız ayarı; okuma ve tanıma olaylarını dinliyor |

## Ekran Görüntüleri

Metin okunurken:

![Okunuyor](screenshots/okunuyor.png)

Okuma duraklatıldığında, ses seçimi ve hız ayarıyla:

![Duraklatıldı](screenshots/duraklatildi.png)

Konuşma tanıma dili yüklü olmayan bilgisayarda Dinlemeyi Başlat'a basıldığında:

![Konuşma tanıma hatası](screenshots/dinleme_hatasi.png)

## Bilinen Sınırlamalar

- Okuma, bilgisayarda yüklü seslerle yapılıyor. Türkçe ses yüklü değilse Türkçe metin İngilizce sesle okunuyor ve telaffuz bozuk oluyor.
- System.Speech'in kullandığı Windows konuşma tanıma altyapısında Türkçe tanıyıcı bulunmayabiliyor. Bu durumda yüklü başka bir dil (örneğin İngilizce) kullanılıyor, Türkçe konuşma doğru tanınmıyor.
- Geliştirmenin yapıldığı bilgisayarda yüklü konuşma tanıma dili olmadığı için konuşma tanıma bölümü burada hata mesajıyla denenebildi.
- Konuşma tanıma dikte modunda çalışıyor, gürültülü ortamda ya da hızlı konuşmada yanlış kelimeler çıkabiliyor.
- Ses seçimi okuma sırasında kapalı, okuma bitince değiştirilebiliyor.
- Okunan ya da tanınan metin dosyaya kaydedilmiyor.

## Geliştirici

Ceren Çam – 250541073
