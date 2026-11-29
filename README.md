# YMH219 - Speech-to-Text / Text-to-Speech Uygulaması

Metni sesli okuyan ve mikrofondan alınan Türkçe konuşmayı metne çeviren Windows Forms uygulamasıdır. Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler / NuGet Paketleri
- C# / .NET 10, Windows Forms
- **System.Speech**: Metni sese çevirme
- **Vosk**: İnternet gerektirmeyen konuşma tanıma
- **NAudio**: Mikrofondan ses alma
- **vosk-model-small-tr-0.3**: Türkçe konuşma tanıma modeli

> Windows'un eski konuşma tanıma motoru Türkçeyi desteklemediği ve yeni Windows 11 sürümlerinde kaldırıldığı için konuşma tanımada Vosk kullanılmıştır.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın:
   `git clone https://github.com/KULLANICI_ADIN/YMH219-SpeechApp.git`
2. `SpeechApp.slnx` dosyasını Visual Studio ile açın. NuGet paketleri otomatik yüklenir.
3. Türkçe model `SpeechApp/model` klasöründedir. Eksikse https://alphacephei.com/vosk/models adresinden `vosk-model-small-tr-0.3` indirilip `model` adıyla bu konuma çıkarılmalıdır.
4. **F5** ile çalıştırın.
5. Mikrofon için: Ayarlar > Gizlilik ve güvenlik > Mikrofon > masaüstü uygulamalarına izin verin.

## Özellikler
**Metni Sese Çevir**
- Yazılan metni sesli okuma
- Oku, Duraklat / Devam Et, Durdur ve Temizle işlevleri

**Sesi Metne Çevir**
- Mikrofondan Türkçe konuşmayı internet olmadan metne çevirme
- Tanınan cümlelerin saat bilgisiyle gösterilmesi
- Dinlemeyi Başlat, Dinlemeyi Durdur ve Temizle işlevleri

**Genel**
- Renkli durum göstergesi (Hazır / Okunuyor / Duraklatıldı / Dinleniyor)
- Mikrofon, ses çıkışı veya model bulunamadığında hata mesajı

## Sınıf Yapısı
| Sınıf | Görevi |
|-------|--------|
| `TextToSpeechService` | Metni okuma, duraklatma, devam ettirme ve durdurma |
| `SpeechToTextService` | Mikrofondan ses alma (NAudio), metne çevirme (Vosk), `TextRecognized` olayı |
| `Form1` | Arayüz, buton olayları ve durum göstergesi |

## Ekran Görüntüleri
![Metin Okuma](screenshots/okuma.png)
![Konuşma Tanıma](screenshots/dinleme.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Bilgisayarda Türkçe ses yüklü değilse metin farklı dildeki bir sesle okunur.
- Küçük model kullanıldığı için gürültülü ortamda tanıma hataları olabilir.
- Ses seçimi, hız ayarı ve dosyaya kaydetme henüz eklenmemiştir.
- Vosk kütüphanesi 64-bit Windows içindir.

## Öğrenci
- **Ad Soyad:** Mehmet Boztepe
- **Öğrenci No:** 240541084