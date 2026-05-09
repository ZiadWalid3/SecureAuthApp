-- =====================================================================
-- SecureAuthApp - Initial Database Setup
-- Run this in SQL Server Management Studio or Azure Data Studio
-- =====================================================================

-- Create Database (skip if already exists)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SecureAuthDb')
BEGIN
    CREATE DATABASE SecureAuthDb;
END
GO

USE SecureAuthDb;
GO

-- ── Users table ────────────────────────────────────────────────────────
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id                  INT IDENTITY(1,1) PRIMARY KEY,
        Name                NVARCHAR(200)  NOT NULL,
        Email               NVARCHAR(256)  NOT NULL,
        PasswordHash        NVARCHAR(64)   NOT NULL,   -- MD5 hex = 32 chars, room to grow
        FailedLoginAttempts INT            NOT NULL DEFAULT 0,
        LockoutEnd          DATETIME2      NULL,
        CreatedAt           DATETIME2      NOT NULL DEFAULT GETUTCDATE()
    );

    -- Unique email index
    CREATE UNIQUE INDEX UX_Users_Email ON dbo.Users(Email);
END
GO

-- ── EncryptedTexts table ───────────────────────────────────────────────
IF OBJECT_ID('dbo.EncryptedTexts', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EncryptedTexts (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        UserId          INT             NOT NULL,
        OriginalLabel   NVARCHAR(300)   NOT NULL,
        CipherText      NVARCHAR(MAX)   NOT NULL,
        EncryptionKey   NVARCHAR(500)   NOT NULL,
        IV              NVARCHAR(100)   NOT NULL,
        CreatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT FK_EncryptedTexts_Users
            FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
            ON DELETE CASCADE
    );
END
GO

PRINT 'Database setup complete!';
GO
