/*
 Reference-only SQL schema.
 The API creates its tables automatically with EF Core EnsureCreated during local learning runs.
 Database: FullApiDatabaseDb
*/

CREATE DATABASE FullApiDatabaseDb;
GO
USE FullApiDatabaseDb;
GO

CREATE TABLE Utenti (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(60) NOT NULL UNIQUE,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    Ruolo NVARCHAR(40) NOT NULL DEFAULT 'Utente',
    CreatedUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE Fatture (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Stato NVARCHAR(30) NOT NULL,
    DataEmissione DATE NOT NULL,
    DataScadenza DATE NOT NULL,
    Servizio NVARCHAR(160) NOT NULL,
    PrezzoUnitario DECIMAL(18,2) NOT NULL,
    Quantita INT NOT NULL,
    NomeCliente NVARCHAR(120) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    Telefono NVARCHAR(30) NOT NULL,
    CreatedUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
