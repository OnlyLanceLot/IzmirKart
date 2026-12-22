-- SSMS'te hedef SQL Server'a bağlandıktan sonra bu dosyayı çalıştırın.
IF DB_ID(N'izmirkartDb') IS NULL
    EXEC(N'CREATE DATABASE [izmirkartDb]');
GO
USE [izmirkartDb];
GO
IF OBJECT_ID(N'dbo.kayitTbl', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.kayitTbl
    (
        id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        adSoyad nvarchar(20) NULL,
        sifre nvarchar(20) NULL,
        kullaniciTipi nvarchar(20) NULL,
        bakiye int NULL
    );
END;
GO
