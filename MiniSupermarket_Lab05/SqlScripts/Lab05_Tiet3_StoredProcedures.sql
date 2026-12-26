-- =========================================================================
-- Buoi 5 - Tiet 3: Cac Stored Procedure Bao cao Doanh thu & Top San pham
-- Tuong thich schema thuc te cua NguyenXuanThanhOrganicFarmDb:
--   Orders (OrderId, OrderDate, TotalAmount, UserId -> Users.Username)
--   OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, SubTotal)
-- =========================================================================
USE NguyenXuanThanhOrganicFarmDb;
GO

-- 1. Stored Procedure chinh: Thong ke doanh thu theo tung nhan vien / thu ngan
IF OBJECT_ID('sp_GetRevenueByCashier', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetRevenueByCashier;
GO

CREATE PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.Username AS CashierUsername,
        COUNT(o.OrderId) AS TotalOrders,
        ISNULL(SUM(o.TotalAmount), 0) AS TotalRevenue,
        ISNULL(SUM(CAST(FLOOR(o.TotalAmount / 10000.0) AS INT)), 0) AS TotalPointsAwarded
    FROM Orders o
    INNER JOIN Users u ON o.UserId = u.UserId
    GROUP BY u.Username
    ORDER BY TotalRevenue DESC;
END
GO

-- 2. Bai tap 3.1: Thong ke doanh thu theo khoang ngay (co tham so)
IF OBJECT_ID('sp_GetRevenueByDateRange', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetRevenueByDateRange;
GO

CREATE PROCEDURE sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.Username AS CashierUsername,
        COUNT(o.OrderId) AS TotalOrders,
        ISNULL(SUM(o.TotalAmount), 0) AS TotalRevenue,
        ISNULL(SUM(CAST(FLOOR(o.TotalAmount / 10000.0) AS INT)), 0) AS TotalPointsAwarded
    FROM Orders o
    INNER JOIN Users u ON o.UserId = u.UserId
    WHERE o.OrderDate >= @FromDate AND o.OrderDate <= @ToDate
    GROUP BY u.Username
    ORDER BY TotalRevenue DESC;
END
GO

-- 3. Bai tap 3.2: Top 5 san pham ban chay nhat
IF OBJECT_ID('sp_GetTop5SellingProducts', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetTop5SellingProducts;
GO

CREATE PROCEDURE sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 5
        p.ProductId,
        p.Barcode,
        p.ProductName,
        ISNULL(SUM(od.Quantity), 0) AS TotalQuantitySold,
        ISNULL(SUM(od.SubTotal), 0) AS TotalRevenue
    FROM OrderDetails od
    INNER JOIN Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
END
GO

-- =========================================================================
-- Cac lenh kiem thu truc tiep tren SSMS:
-- =========================================================================
-- EXEC sp_GetRevenueByCashier;
-- EXEC sp_GetRevenueByDateRange @FromDate = '2026-12-01', @ToDate = '2026-12-31 23:59:59';
-- EXEC sp_GetTop5SellingProducts;
