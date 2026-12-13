-- Run once (safe to rerun) AFTER scripts 01-03, against the existing database.
-- Additive only; do not drop or recreate CloneEbayDB.
USE [CloneEbayDB];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH(N'dbo.Address', N'street2') IS NULL
    ALTER TABLE dbo.[Address] ADD [street2] NVARCHAR(100) NULL;
IF COL_LENGTH(N'dbo.Address', N'postalCode') IS NULL
    ALTER TABLE dbo.[Address] ADD [postalCode] NVARCHAR(20) NULL;
IF COL_LENGTH(N'dbo.OrderTable', N'guestEmail') IS NULL
    ALTER TABLE dbo.[OrderTable] ADD [guestEmail] NVARCHAR(254) NULL;
IF COL_LENGTH(N'dbo.OrderTable', N'checkoutRequestId') IS NULL
    ALTER TABLE dbo.[OrderTable] ADD [checkoutRequestId] UNIQUEIDENTIFIER NULL;
-- Dynamic SQL allows newly added columns to be referenced in the same batch.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Order_CheckoutRequest' AND object_id = OBJECT_ID(N'dbo.OrderTable'))
    EXEC(N'CREATE UNIQUE INDEX UX_Order_CheckoutRequest ON dbo.[OrderTable]([checkoutRequestId]) WHERE [checkoutRequestId] IS NOT NULL');
COMMIT TRANSACTION;
GO
