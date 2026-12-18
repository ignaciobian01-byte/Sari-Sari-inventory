USE SariSariStore;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
INSERT INTO dbo.Products (Name, Price, StockQuantity, Unit, ReorderLevel) VALUES
    (N'Lucky Me Pancit Canton', 15.00, 20, N'pack',   5),
    (N'Kopiko Brown',            8.00, 50, N'sachet', 10),
    (N'Safeguard',              35.00, 12, N'pcs',     4),
    (N'Coke Mismo',             20.00, 24, N'bote',    6);
GO