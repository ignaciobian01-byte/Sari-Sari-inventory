IF DB_ID(N'SariSariStore') IS NULL
    CREATE DATABASE SariSariStore;
GO

USE SariSariStore;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
CREATE TABLE dbo.Products (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Name          NVARCHAR(100) NOT NULL,
    Price         DECIMAL(10,2) NOT NULL,
    StockQuantity INT NOT NULL,
    Unit          NVARCHAR(30)  NOT NULL,
    ReorderLevel  INT NOT NULL
);
GO