# Karting Yönetim Sistemi (TURSA)

[English](README.md)

Go-kart pisti yönetmek için Windows masaüstü uygulaması. C#, Windows Forms ve MySQL ile yazdım. Personel sürüş planlar, sürücülere kart verir, turları kaydeder ve kart bakımını takip eder. Sürücüler telefon numarasıyla girip kendi tur sürelerini görür.

![Giriş ekranı](docs/login.png)

![Yönetim ana sayfası](docs/dashboard.png)

![Devam eden sürüş, turlar simüle edilen kart sinyallerinden geliyor](docs/live-ride.png)

![Biten sürüşün sonucu](docs/ride-result.png)

(Görüntülerdeki isimler ve sayılar örnek veridir.)

## Neler yapıyor

Personel için:

- Sürüş hazırlama: pist ve tur sayısı seçilir, sürücülere kart atanır
- Sürüş sırasında turları elle ya da simüle edilen kart sinyalleriyle (`KartSinyal` projesi) kaydetme
- Geçmiş sürüşler, en iyi turlar ve aylık sürücü sıralaması
- Bakım gerektirecek kadar tur atan kart için uyarı
- Pist, kart, kullanıcı ve fiyat yönetimi
- Raporları PDF ya da CSV olarak dışa aktarma

Sürücüler için:

- Telefon numarasıyla giriş, ilk girişte şifre belirleme
- Kendi sürüşleri, tur süreleri ve hesabı

Şifreler tuzlanmış PBKDF2 özeti olarak saklanır.

## Çalıştırma

Windows, ".NET masaüstü geliştirme" iş yükü kurulu Visual Studio 2022 ve MySQL 8 gerekir.

1. Repoyu indir ve veritabanını oluştur:
   ```bash
   git clone https://github.com/tayronuk/karting-management-system.git
   cd karting-management-system
   mysql -u root -p < database/tursa_schema.sql
   ```
2. İncelemek için örnek veri istersen:
   ```bash
   mysql -u root -p < TURSA_demo_veriler.sql
   ```
   Sonra yönetici olarak `demo` / `1234`, sürücü olarak `05990000001` / `1234` ile girebilirsin.
3. MySQL şifreni ortam değişkenine yaz. Diğer bağlantı ayarları `TURSA/Veritabani.cs` içindedir.
   ```powershell
   setx TURSA_DB_PASSWORD "mysql-sifren"
   ```
4. `TURSA.sln` dosyasını Visual Studio'da aç ve F5'e bas.

## Veritabanı

Dokuz tablo vardır:

![Tablolar ve ilişkiler](docs/er-diagram.png)
