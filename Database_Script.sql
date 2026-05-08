-- =============================================
-- HARCAMA TAKİP SİSTEMİ - VERİTABANI SCRIPT
-- SQL Server 2022
-- =============================================

-- Veritabanı oluşturma
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'HarcamaTakipDB')
BEGIN
    CREATE DATABASE HarcamaTakipDB;
END
GO

USE HarcamaTakipDB;
GO

-- Kategoriler tablosu
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Kategoriler]') AND type in (N'U'))
BEGIN
    CREATE TABLE Kategoriler (
        KategoriID INT PRIMARY KEY IDENTITY(1,1),
        KategoriAdi NVARCHAR(100) NOT NULL,
        Aciklama NVARCHAR(250) NULL
    );
END
GO

-- Harcamalar tablosu
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Harcamalar]') AND type in (N'U'))
BEGIN
    CREATE TABLE Harcamalar (
        HarcamaID INT PRIMARY KEY IDENTITY(1,1),
        HarcamaAdi NVARCHAR(200) NOT NULL,
        Tutar DECIMAL(18,2) NOT NULL,
        Tarih DATETIME NOT NULL DEFAULT GETDATE(),
        KategoriID INT NULL,
        Aciklama NVARCHAR(500) NULL,
        OdemeYontemi NVARCHAR(50) NULL,
        OlusturmaTarihi DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (KategoriID) REFERENCES Kategoriler(KategoriID)
    );
END
GO

-- Ön tanımlı kategoriler
IF NOT EXISTS (SELECT * FROM Kategoriler)
BEGIN
    INSERT INTO Kategoriler (KategoriAdi, Aciklama) VALUES
    ('Gıda', 'Yiyecek ve içecek harcamaları'),
    ('Ulaşım', 'Yol, benzin, toplu taşıma'),
    ('Sağlık', 'İlaç, doktor, hastane'),
    ('Eğitim', 'Kitap, kurs, eğitim materyalleri'),
    ('Eğlence', 'Sinema, konser, oyun'),
    ('Fatura', 'Elektrik, su, doğalgaz, internet'),
    ('Alışveriş', 'Giyim, teknoloji, ev eşyaları'),
    ('Kira', 'Ev veya işyeri kirası'),
    ('Sigorta', 'Sağlık, araç, ev sigortası'),
    ('Diğer', 'Diğer harcamalar');
END
GO
