-- TURSA - Sunum icin DEMO verileri
-- Buradaki kisiler, kartlar ve suruslar kurgusaldir; gercek kisi veya islem degildir.
-- Dosya tekrar tekrar calistirilabilir: ikinci calistirmada hicbir kayit iki kez eklenmez.
-- Hicbir kaydi silmez veya degistirmez, sadece eksik demo kayitlarini ekler.
-- Tarihler calistirildigi gune gore hesaplanir; sunum gunu calistirilirsa ana sayfa ve "bu ay" dolu gorunur.
-- Demo giris bilgileri: yonetici "demo" / 1234, kullanici 05990000001 / 1234

SET NAMES utf8mb4 COLLATE utf8mb4_tr_0900_ai_ci;
USE tursa_db;

-- 1. Demo yonetici ve kullanicilar (sifre: 1234)
INSERT IGNORE INTO yoneticiler (kullanici_adi, sifre, ad_soyad) VALUES
('demo', 'PBKDF2$100000$AAECAwQFBgcICQoLDA0ODw==$hp5sg1DFvrCsw5n7qsO2DSIEM4lrJqZHc00NjxWG4fo=', 'Demo Yönetici');

INSERT IGNORE INTO kullanicilar (ad, soyad, telefon, sifre, personel_notu) VALUES
('Deniz',  'Arslan',  '05990000001', 'PBKDF2$100000$AAECAwQFBgcICQoLDA0ODw==$hp5sg1DFvrCsw5n7qsO2DSIEM4lrJqZHc00NjxWG4fo=', 'Demo verisi - kurgusal kişi'),
('Mert',   'Koç',     '05990000002', 'PBKDF2$100000$AAECAwQFBgcICQoLDA0ODw==$hp5sg1DFvrCsw5n7qsO2DSIEM4lrJqZHc00NjxWG4fo=', 'Demo verisi - kurgusal kişi'),
('Selin',  'Aydın',   '05990000003', 'PBKDF2$100000$AAECAwQFBgcICQoLDA0ODw==$hp5sg1DFvrCsw5n7qsO2DSIEM4lrJqZHc00NjxWG4fo=', 'Demo verisi - kurgusal kişi'),
('Kerem',  'Yıldız',  '05990000004', 'PBKDF2$100000$AAECAwQFBgcICQoLDA0ODw==$hp5sg1DFvrCsw5n7qsO2DSIEM4lrJqZHc00NjxWG4fo=', 'Demo verisi - kurgusal kişi'),
('Elif',   'Öztürk',  '05990000005', 'PBKDF2$100000$AAECAwQFBgcICQoLDA0ODw==$hp5sg1DFvrCsw5n7qsO2DSIEM4lrJqZHc00NjxWG4fo=', 'Demo verisi - kurgusal kişi'),
('Baran',  'Şimşek',  '05990000006', 'PBKDF2$100000$AAECAwQFBgcICQoLDA0ODw==$hp5sg1DFvrCsw5n7qsO2DSIEM4lrJqZHc00NjxWG4fo=', 'Demo verisi - kurgusal kişi'),
('Nisan',  'Kurt',    '05990000007', 'PBKDF2$100000$AAECAwQFBgcICQoLDA0ODw==$hp5sg1DFvrCsw5n7qsO2DSIEM4lrJqZHc00NjxWG4fo=', 'Demo verisi - kurgusal kişi'),
('Ozan',   'Çelebi',  '05990000008', NULL, 'Demo verisi - kurgusal kişi, ilk girişte şifre belirleyecek');

-- 2. Pistler (mevcut pistler varsa degistirilmez)
INSERT IGNORE INTO pistler (pist_adi, uzunluk_m, minimum_katilimci, kapasite, tur_ucreti, durum) VALUES
('Kuzey Pisti', 820, 1, 8, 40.00, 'ACIK'),
('Güney Pisti', 640, 2, 6, 35.00, 'ACIK'),
('Orman Pisti', 1000, 1, 10, 45.00, 'ACIK');

-- 3. Demo kartlari (12 numarali kartin bakim araligi kisa, "Bakim zamani" uyarisi gosterir)
INSERT IGNORE INTO kartlar (kart_no, durum, bakim_araligi_tur) VALUES
('07', 'KULLANILABILIR', 300),
('08', 'KULLANILABILIR', 300),
('09', 'KULLANILABILIR', 300),
('10', 'KULLANILABILIR', 300),
('11', 'KULLANILABILIR', 300),
('12', 'KULLANILABILIR', 25);

INSERT IGNORE INTO isletme_ayarlari (ayar_id, isletme_adi, telefon, adres, harita_baglantisi) VALUES
(1, 'TURSA Go-Kart (Demo)', '02240000000', 'Demo adres', 'https://www.google.com/maps');

-- 4. Demo suruslari daha once eklendiyse sonraki adimlar hicbir sey eklemez
SET @demo_yonetici = (SELECT yonetici_id FROM yoneticiler WHERE kullanici_adi = 'demo');
SET @demo_var = (SELECT COUNT(*) FROM suruslar WHERE yonetici_id = @demo_yonetici);
SET @bu_ay = DATE_FORMAT(CURDATE(), '%Y-%m-01');

-- Surus 1: Kuzey, bugun, 10 tur, 4 kisi
INSERT INTO suruslar (pist_id, yonetici_id, tur_sayisi, tur_ucreti, baslangic_zamani, bitis_zamani, durum)
SELECT pist_id, @demo_yonetici, 10, tur_ucreti, NOW() - INTERVAL 150 MINUTE, NOW() - INTERVAL 140 MINUTE, 'TAMAMLANDI'
FROM pistler WHERE pist_adi = 'Kuzey Pisti' AND @demo_var = 0;
SET @s = LAST_INSERT_ID();
INSERT INTO katilimcilar (surus_id, kullanici_id, kart_id, odeme_alindi)
SELECT @s, u.kullanici_id, k.kart_id, 1
FROM (SELECT '05990000001' tel, '07' kart UNION ALL SELECT '05990000002', '08' UNION ALL SELECT '05990000003', '09' UNION ALL SELECT '05990000004', '10') e
JOIN kullanicilar u ON u.telefon = e.tel JOIN kartlar k ON k.kart_no = e.kart
WHERE @demo_var = 0;

-- Surus 2: Guney, bugun, 8 tur, 3 kisi
INSERT INTO suruslar (pist_id, yonetici_id, tur_sayisi, tur_ucreti, baslangic_zamani, bitis_zamani, durum)
SELECT pist_id, @demo_yonetici, 8, tur_ucreti, NOW() - INTERVAL 90 MINUTE, NOW() - INTERVAL 83 MINUTE, 'TAMAMLANDI'
FROM pistler WHERE pist_adi = 'Güney Pisti' AND @demo_var = 0;
SET @s = LAST_INSERT_ID();
INSERT INTO katilimcilar (surus_id, kullanici_id, kart_id, odeme_alindi)
SELECT @s, u.kullanici_id, k.kart_id, 1
FROM (SELECT '05990000005' tel, '11' kart UNION ALL SELECT '05990000006', '12' UNION ALL SELECT '05990000001', '07') e
JOIN kullanicilar u ON u.telefon = e.tel JOIN kartlar k ON k.kart_no = e.kart
WHERE @demo_var = 0;

-- Surus 3: Orman, bu ay, 12 tur, 4 kisi
INSERT INTO suruslar (pist_id, yonetici_id, tur_sayisi, tur_ucreti, baslangic_zamani, bitis_zamani, durum)
SELECT pist_id, @demo_yonetici, 12, tur_ucreti,
       GREATEST(@bu_ay, CURDATE() - INTERVAL 1 DAY) + INTERVAL 15 HOUR,
       GREATEST(@bu_ay, CURDATE() - INTERVAL 1 DAY) + INTERVAL 15 HOUR + INTERVAL 12 MINUTE, 'TAMAMLANDI'
FROM pistler WHERE pist_adi = 'Orman Pisti' AND @demo_var = 0;
SET @s = LAST_INSERT_ID();
INSERT INTO katilimcilar (surus_id, kullanici_id, kart_id, odeme_alindi)
SELECT @s, u.kullanici_id, k.kart_id, 1
FROM (SELECT '05990000002' tel, '08' kart UNION ALL SELECT '05990000003', '09' UNION ALL SELECT '05990000007', '10' UNION ALL SELECT '05990000008', '11') e
JOIN kullanicilar u ON u.telefon = e.tel JOIN kartlar k ON k.kart_no = e.kart
WHERE @demo_var = 0;

-- Surus 4: Kuzey, bu ay, 6 tur, 3 kisi
INSERT INTO suruslar (pist_id, yonetici_id, tur_sayisi, tur_ucreti, baslangic_zamani, bitis_zamani, durum)
SELECT pist_id, @demo_yonetici, 6, tur_ucreti,
       GREATEST(@bu_ay, CURDATE() - INTERVAL 2 DAY) + INTERVAL 12 HOUR,
       GREATEST(@bu_ay, CURDATE() - INTERVAL 2 DAY) + INTERVAL 12 HOUR + INTERVAL 6 MINUTE, 'TAMAMLANDI'
FROM pistler WHERE pist_adi = 'Kuzey Pisti' AND @demo_var = 0;
SET @s = LAST_INSERT_ID();
INSERT INTO katilimcilar (surus_id, kullanici_id, kart_id, odeme_alindi)
SELECT @s, u.kullanici_id, k.kart_id, 1
FROM (SELECT '05990000004' tel, '07' kart UNION ALL SELECT '05990000005', '08' UNION ALL SELECT '05990000006', '09') e
JOIN kullanicilar u ON u.telefon = e.tel JOIN kartlar k ON k.kart_no = e.kart
WHERE @demo_var = 0;

-- Surus 5: Guney, bu ay, 15 tur, 4 kisi
INSERT INTO suruslar (pist_id, yonetici_id, tur_sayisi, tur_ucreti, baslangic_zamani, bitis_zamani, durum)
SELECT pist_id, @demo_yonetici, 15, tur_ucreti,
       GREATEST(@bu_ay, CURDATE() - INTERVAL 3 DAY) + INTERVAL 18 HOUR,
       GREATEST(@bu_ay, CURDATE() - INTERVAL 3 DAY) + INTERVAL 18 HOUR + INTERVAL 11 MINUTE, 'TAMAMLANDI'
FROM pistler WHERE pist_adi = 'Güney Pisti' AND @demo_var = 0;
SET @s = LAST_INSERT_ID();
INSERT INTO katilimcilar (surus_id, kullanici_id, kart_id, odeme_alindi)
SELECT @s, u.kullanici_id, k.kart_id, 1
FROM (SELECT '05990000007' tel, '12' kart UNION ALL SELECT '05990000008', '07' UNION ALL SELECT '05990000001', '08' UNION ALL SELECT '05990000002', '09') e
JOIN kullanicilar u ON u.telefon = e.tel JOIN kartlar k ON k.kart_no = e.kart
WHERE @demo_var = 0;

-- Surus 6: Orman, bugun, iptal edilmis (tur kaydi yok, siralamaya girmez)
INSERT INTO suruslar (pist_id, yonetici_id, tur_sayisi, tur_ucreti, baslangic_zamani, bitis_zamani, durum)
SELECT pist_id, @demo_yonetici, 5, tur_ucreti, NOW() - INTERVAL 60 MINUTE, NOW() - INTERVAL 58 MINUTE, 'IPTAL'
FROM pistler WHERE pist_adi = 'Orman Pisti' AND @demo_var = 0;
SET @s = LAST_INSERT_ID();
INSERT INTO katilimcilar (surus_id, kullanici_id, kart_id, odeme_alindi)
SELECT @s, u.kullanici_id, k.kart_id, 1
FROM (SELECT '05990000003' tel, '10' kart UNION ALL SELECT '05990000004', '11') e
JOIN kullanicilar u ON u.telefon = e.tel JOIN kartlar k ON k.kart_no = e.kart
WHERE @demo_var = 0;

-- Surus 7: Kuzey, gecen ay, 10 tur, 5 kisi
INSERT INTO suruslar (pist_id, yonetici_id, tur_sayisi, tur_ucreti, baslangic_zamani, bitis_zamani, durum)
SELECT pist_id, @demo_yonetici, 10, tur_ucreti, @bu_ay - INTERVAL 5 DAY + INTERVAL 14 HOUR, @bu_ay - INTERVAL 5 DAY + INTERVAL 14 HOUR + INTERVAL 10 MINUTE, 'TAMAMLANDI'
FROM pistler WHERE pist_adi = 'Kuzey Pisti' AND @demo_var = 0;
SET @s = LAST_INSERT_ID();
INSERT INTO katilimcilar (surus_id, kullanici_id, kart_id, odeme_alindi)
SELECT @s, u.kullanici_id, k.kart_id, 1
FROM (SELECT '05990000001' tel, '07' kart UNION ALL SELECT '05990000002', '08' UNION ALL SELECT '05990000003', '09' UNION ALL SELECT '05990000004', '10' UNION ALL SELECT '05990000005', '11') e
JOIN kullanicilar u ON u.telefon = e.tel JOIN kartlar k ON k.kart_no = e.kart
WHERE @demo_var = 0;

-- Surus 8: Guney, gecen ay, 7 tur, 3 kisi
INSERT INTO suruslar (pist_id, yonetici_id, tur_sayisi, tur_ucreti, baslangic_zamani, bitis_zamani, durum)
SELECT pist_id, @demo_yonetici, 7, tur_ucreti, @bu_ay - INTERVAL 12 DAY + INTERVAL 16 HOUR, @bu_ay - INTERVAL 12 DAY + INTERVAL 16 HOUR + INTERVAL 6 MINUTE, 'TAMAMLANDI'
FROM pistler WHERE pist_adi = 'Güney Pisti' AND @demo_var = 0;
SET @s = LAST_INSERT_ID();
INSERT INTO katilimcilar (surus_id, kullanici_id, kart_id, odeme_alindi)
SELECT @s, u.kullanici_id, k.kart_id, 1
FROM (SELECT '05990000003' tel, '12' kart UNION ALL SELECT '05990000006', '07' UNION ALL SELECT '05990000008', '08') e
JOIN kullanicilar u ON u.telefon = e.tel JOIN kartlar k ON k.kart_no = e.kart
WHERE @demo_var = 0;

-- Surus 9: Orman, gecen ay, 9 tur, 3 kisi
INSERT INTO suruslar (pist_id, yonetici_id, tur_sayisi, tur_ucreti, baslangic_zamani, bitis_zamani, durum)
SELECT pist_id, @demo_yonetici, 9, tur_ucreti, @bu_ay - INTERVAL 20 DAY + INTERVAL 11 HOUR, @bu_ay - INTERVAL 20 DAY + INTERVAL 11 HOUR + INTERVAL 9 MINUTE, 'TAMAMLANDI'
FROM pistler WHERE pist_adi = 'Orman Pisti' AND @demo_var = 0;
SET @s = LAST_INSERT_ID();
INSERT INTO katilimcilar (surus_id, kullanici_id, kart_id, odeme_alindi)
SELECT @s, u.kullanici_id, k.kart_id, 1
FROM (SELECT '05990000002' tel, '09' kart UNION ALL SELECT '05990000004', '10' UNION ALL SELECT '05990000007', '11') e
JOIN kullanicilar u ON u.telefon = e.tel JOIN kartlar k ON k.kart_no = e.kart
WHERE @demo_var = 0;

-- 5. Tur sureleri: tamamlanan her demo surusunde her katilimci hedef tur sayisi kadar tur atar.
-- Sure pist uzunluguna ve suruculere gore degisir; ilk tur kalkis nedeniyle biraz daha yavastir.
INSERT IGNORE INTO turlar (katilimci_id, tur_no, sure_ms)
SELECT ka.katilimci_id, n.n,
       p.uzunluk_m * 48
       + CAST(RIGHT(u.telefon, 1) AS UNSIGNED) * 650
       + ((n.n * 7919 + ka.katilimci_id * 104729) % 2500)
       + IF(n.n = 1, 3000, 0)
FROM katilimcilar ka
JOIN suruslar s ON s.surus_id = ka.surus_id
JOIN pistler p ON p.pist_id = s.pist_id
JOIN kullanicilar u ON u.kullanici_id = ka.kullanici_id
JOIN (SELECT 1 n UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5
      UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10
      UNION ALL SELECT 11 UNION ALL SELECT 12 UNION ALL SELECT 13 UNION ALL SELECT 14 UNION ALL SELECT 15) n
  ON n.n <= s.tur_sayisi
WHERE s.yonetici_id = @demo_yonetici AND s.durum = 'TAMAMLANDI';

-- 6. Bakim kayitlari: toplam_tur, bakim tarihine kadar kartin attigi tur sayisindan hesaplanir
INSERT INTO bakimlar (kart_id, bakim_tarihi, aciklama, yapilan_islem, toplam_tur)
SELECT k.kart_id, b.tarih, b.aciklama, b.islem,
       (SELECT COUNT(*) FROM turlar t
        JOIN katilimcilar ka ON ka.katilimci_id = t.katilimci_id
        JOIN suruslar s ON s.surus_id = ka.surus_id
        WHERE ka.kart_id = k.kart_id AND s.baslangic_zamani < b.tarih)
FROM (SELECT '09' kart, @bu_ay - INTERVAL 8 DAY + INTERVAL 10 HOUR tarih, 'Demo: Ön lastikler aşınmış' aciklama, 'Ön lastikler değiştirildi' islem
      UNION ALL SELECT '07', CURDATE() - INTERVAL 1 DAY + INTERVAL 9 HOUR, 'Demo: Fren pedalı sert', 'Fren balataları kontrol edildi'
      UNION ALL SELECT '11', @bu_ay - INTERVAL 2 DAY + INTERVAL 9 HOUR, 'Demo: Zincirden ses geliyor', 'Zincir gerginliği ayarlandı') b
JOIN kartlar k ON k.kart_no = b.kart
WHERE NOT EXISTS (SELECT 1 FROM bakimlar x WHERE x.kart_id = k.kart_id AND x.aciklama = b.aciklama);
