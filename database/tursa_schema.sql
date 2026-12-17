
/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `tursa_db` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_tr_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `tursa_db`;
DROP TABLE IF EXISTS `bakimlar`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `bakimlar` (
  `bakim_id` int NOT NULL AUTO_INCREMENT,
  `kart_id` int NOT NULL,
  `bakim_tarihi` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `aciklama` text COLLATE utf8mb4_tr_0900_ai_ci NOT NULL,
  `yapilan_islem` text COLLATE utf8mb4_tr_0900_ai_ci,
  `toplam_tur` int NOT NULL DEFAULT '0',
  PRIMARY KEY (`bakim_id`),
  KEY `fk_bakim_kart` (`kart_id`),
  CONSTRAINT `fk_bakim_kart` FOREIGN KEY (`kart_id`) REFERENCES `kartlar` (`kart_id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_tr_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
DROP TABLE IF EXISTS `isletme_ayarlari`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `isletme_ayarlari` (
  `ayar_id` int NOT NULL,
  `isletme_adi` varchar(150) COLLATE utf8mb4_tr_0900_ai_ci NOT NULL,
  `telefon` varchar(20) COLLATE utf8mb4_tr_0900_ai_ci DEFAULT NULL,
  `adres` varchar(500) COLLATE utf8mb4_tr_0900_ai_ci DEFAULT NULL,
  `harita_baglantisi` varchar(1000) COLLATE utf8mb4_tr_0900_ai_ci DEFAULT NULL,
  PRIMARY KEY (`ayar_id`),
  CONSTRAINT `chk_ayar_tek_kayit` CHECK ((`ayar_id` = 1))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_tr_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
DROP TABLE IF EXISTS `kartlar`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `kartlar` (
  `kart_id` int NOT NULL AUTO_INCREMENT,
  `kart_no` varchar(20) COLLATE utf8mb4_tr_0900_ai_ci NOT NULL,
  `durum` enum('KULLANILABILIR','BAKIMDA','ARIZALI') COLLATE utf8mb4_tr_0900_ai_ci NOT NULL DEFAULT 'KULLANILABILIR',
  `bakim_araligi_tur` int NOT NULL,
  `kayit_tarihi` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`kart_id`),
  UNIQUE KEY `uq_kart_no` (`kart_no`),
  CONSTRAINT `chk_kart_bakim_araligi` CHECK ((`bakim_araligi_tur` > 0))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_tr_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
DROP TABLE IF EXISTS `katilimcilar`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `katilimcilar` (
  `katilimci_id` int NOT NULL AUTO_INCREMENT,
  `surus_id` int NOT NULL,
  `kullanici_id` int NOT NULL,
  `kart_id` int NOT NULL,
  `odeme_alindi` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`katilimci_id`),
  UNIQUE KEY `uq_surus_kullanici` (`surus_id`,`kullanici_id`),
  UNIQUE KEY `uq_surus_kart` (`surus_id`,`kart_id`),
  KEY `fk_katilimci_kullanici` (`kullanici_id`),
  KEY `fk_katilimci_kart` (`kart_id`),
  CONSTRAINT `fk_katilimci_kart` FOREIGN KEY (`kart_id`) REFERENCES `kartlar` (`kart_id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_katilimci_kullanici` FOREIGN KEY (`kullanici_id`) REFERENCES `kullanicilar` (`kullanici_id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_katilimci_surus` FOREIGN KEY (`surus_id`) REFERENCES `suruslar` (`surus_id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_tr_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
DROP TABLE IF EXISTS `kullanicilar`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `kullanicilar` (
  `kullanici_id` int NOT NULL AUTO_INCREMENT,
  `ad` varchar(50) COLLATE utf8mb4_tr_0900_ai_ci NOT NULL,
  `soyad` varchar(50) COLLATE utf8mb4_tr_0900_ai_ci NOT NULL,
  `telefon` varchar(15) COLLATE utf8mb4_tr_0900_ai_ci NOT NULL,
  `sifre` varchar(255) COLLATE utf8mb4_tr_0900_ai_ci DEFAULT NULL,
  `fotograf_yolu` varchar(500) COLLATE utf8mb4_tr_0900_ai_ci DEFAULT NULL,
  `personel_notu` text COLLATE utf8mb4_tr_0900_ai_ci,
  `kayit_tarihi` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`kullanici_id`),
  UNIQUE KEY `uq_kullanici_telefon` (`telefon`),
  CONSTRAINT `chk_kullanici_telefon` CHECK (regexp_like(`telefon`,_utf8mb4'^[0-9]{10,15}$'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_tr_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
DROP TABLE IF EXISTS `pistler`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `pistler` (
  `pist_id` int NOT NULL AUTO_INCREMENT,
  `pist_adi` varchar(100) COLLATE utf8mb4_tr_0900_ai_ci NOT NULL,
  `uzunluk_m` int NOT NULL,
  `minimum_katilimci` int NOT NULL DEFAULT '1',
  `kapasite` int NOT NULL,
  `tur_ucreti` decimal(10,2) NOT NULL,
  `fotograf_yolu` varchar(255) COLLATE utf8mb4_tr_0900_ai_ci DEFAULT NULL,
  `durum` enum('ACIK','KAPALI') COLLATE utf8mb4_tr_0900_ai_ci NOT NULL DEFAULT 'ACIK',
  PRIMARY KEY (`pist_id`),
  UNIQUE KEY `uq_pist_adi` (`pist_adi`),
  CONSTRAINT `chk_pist_katilimci` CHECK (((`minimum_katilimci` >= 1) and (`minimum_katilimci` <= `kapasite`))),
  CONSTRAINT `chk_pist_ucret` CHECK ((`tur_ucreti` >= 0)),
  CONSTRAINT `chk_pist_uzunluk` CHECK ((`uzunluk_m` > 0))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_tr_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
DROP TABLE IF EXISTS `suruslar`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `suruslar` (
  `surus_id` int NOT NULL AUTO_INCREMENT,
  `pist_id` int NOT NULL,
  `yonetici_id` int NOT NULL,
  `tur_sayisi` int NOT NULL,
  `tur_ucreti` decimal(10,2) NOT NULL,
  `baslangic_zamani` datetime(3) NOT NULL,
  `bitis_zamani` datetime(3) DEFAULT NULL,
  `durum` enum('DEVAM','TAMAMLANDI','IPTAL') COLLATE utf8mb4_tr_0900_ai_ci NOT NULL DEFAULT 'DEVAM',
  PRIMARY KEY (`surus_id`),
  KEY `fk_surus_pist` (`pist_id`),
  KEY `fk_surus_yonetici` (`yonetici_id`),
  CONSTRAINT `fk_surus_pist` FOREIGN KEY (`pist_id`) REFERENCES `pistler` (`pist_id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_surus_yonetici` FOREIGN KEY (`yonetici_id`) REFERENCES `yoneticiler` (`yonetici_id`) ON DELETE RESTRICT,
  CONSTRAINT `chk_surus_tur_sayisi` CHECK ((`tur_sayisi` >= 5)),
  CONSTRAINT `chk_surus_ucret` CHECK ((`tur_ucreti` >= 0))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_tr_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
DROP TABLE IF EXISTS `turlar`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `turlar` (
  `tur_id` int NOT NULL AUTO_INCREMENT,
  `katilimci_id` int NOT NULL,
  `tur_no` int NOT NULL,
  `sure_ms` int NOT NULL,
  PRIMARY KEY (`tur_id`),
  UNIQUE KEY `uq_katilimci_tur` (`katilimci_id`,`tur_no`),
  CONSTRAINT `fk_tur_katilimci` FOREIGN KEY (`katilimci_id`) REFERENCES `katilimcilar` (`katilimci_id`) ON DELETE RESTRICT,
  CONSTRAINT `chk_tur_no` CHECK ((`tur_no` >= 1)),
  CONSTRAINT `chk_tur_sure` CHECK ((`sure_ms` > 0))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_tr_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
DROP TABLE IF EXISTS `yoneticiler`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `yoneticiler` (
  `yonetici_id` int NOT NULL AUTO_INCREMENT,
  `kullanici_adi` varchar(50) COLLATE utf8mb4_tr_0900_ai_ci NOT NULL,
  `sifre` varchar(255) COLLATE utf8mb4_tr_0900_ai_ci NOT NULL,
  `ad_soyad` varchar(100) COLLATE utf8mb4_tr_0900_ai_ci NOT NULL,
  PRIMARY KEY (`yonetici_id`),
  UNIQUE KEY `uq_yonetici_kullanici_adi` (`kullanici_adi`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_tr_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

