# YMH219 - Flappy Bird Benzeri Oyun

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Windows Forms ile yaptığım Flappy Bird benzeri basit bir oyun. Oyunda pencerenin adı "Flappy Grumpy".

Kuş BOŞLUK tuşuyla zıplıyor, yer çekimiyle aşağı düşüyor. Borulara ya da zemine çarpınca oyun bitiyor. Her geçilen boru 1 puan.

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms (PictureBox, Label, Button, Timer)
- Harici NuGet paketi kullanılmadı.

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/GurAyDemiroz/YMH219-FlappyBird.git
   ```
2. `YMH219-FlappyBird.csproj` dosyasını Visual Studio ile açın (.NET 10 SDK gerekli).
3. F5 ile çalıştırın. Komut satırından çalıştırmak için proje klasöründe `dotnet run` yazmanız yeterli.

`Resimler` klasöründeki görseller derlenirken çıktı klasörüne kendiliğinden kopyalanıyor (csproj'da ayarlı).

## Nasıl Oynanır

- **BOŞLUK**: oyunu başlatır / kuşu zıplatır
- **Yeni Oyun** butonu: oyunu baştan başlatır

## Özellikler

- Timer ile oyun döngüsü (20 ms)
- Yer çekimi ve zıplama
- İki boru çifti sağdan sola hareket ediyor, ekrandan çıkan boru sağa dönüp rastgele yükseklikte yeniden konumlanıyor
- Borulara ve zemine çarpma kontrolü, Game Over ekranı
- Skor; her 5 puanda oyun hızı 1 artıyor
- En yüksek skor `enyuksekskor.txt` dosyasında saklanıyor, oyun kapanıp açılınca da kalıyor
- Kuşta 4 karelik kanat çırpma animasyonu, kayan zemin
- Resim dosyaları bulunamazsa uyarı veriyor ve oyun renkli kutularla açılıyor

## Sınıflar

| Sınıf | Görevi |
|---|---|
| `Kus` | Kuşun PictureBox'ı, düşme hızı, yer çekimi, zıplama ve animasyon |
| `Engel` | Üst ve alt boru, hareket, yeniden konumlanma, çarpışma kontrolü |
| `Oyun` | Skor, hız, en yüksek skor ve oyunun durumu (`OyunDurumu`: Bekliyor, Oynaniyor, Bitti) |
| `Form1` | Arayüz, Timer olayı ve klavye olayı |

## Ekran Görüntüleri

Başlangıç ekranı:

![Başlangıç](ekran-goruntuleri/baslangic.png)

Oyun sırasında:

![Oyun](ekran-goruntuleri/oyun.png)

Oyun bitince:

![Game Over](ekran-goruntuleri/oyun-bitti.png)

Windows 11'de çalışırken:

![Windows](ekran-goruntuleri/windows.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Windows Forms'ta saydam kontroller arkalarındaki diğer kontrolleri değil yalnızca formun arka planını gösteriyor. Bu yüzden kuşun etrafında boru üstünde arka plan rengi görünüyordu; kuşun PictureBox'ını resmin şekline göre kırparak (`Region`) çözdüm.
- Çarpışma kontrolü dikdörtgenlerle yapılıyor. Kuş resminin kenarlarında boşluk olduğu için kuşun kutusunu biraz küçülttüm.
- Ses efekti yok.
- Windows Forms kullandığı için sadece Windows'ta çalışıyor.

## Görseller

- Kuş: [Grumpy Flappy Bird Sprite Sheets](https://opengameart.org/node/47328) - Bevouliin (OpenGameArt, CC0)
- Arka plan, borular ve zemin: [Flappy Bird Assets](https://megacrash.itch.io/flappy-bird-assets) - MegaCrash (itch.io, CC0)

Görsellerin hepsi CC0 lisanslı, boyutlarını oyuna göre ayarladım.

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
