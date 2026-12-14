-- Member 3: transactional outbox for order-received emails. Apply after 01-05.
-- No historical orders are queued. Safe to rerun; does not reset email state.
USE [CloneEbayDB];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF COL_LENGTH(N'dbo.OrderItem', N'purchaseType') IS NULL
        THROW 51000, 'Run database scripts 01-05 before script 06.', 1;
    IF OBJECT_ID(N'dbo.OrderEmailOutbox', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.OrderEmailOutbox (
            orderId INT NOT NULL CONSTRAINT PK_OrderEmailOutbox PRIMARY KEY
                REFERENCES dbo.OrderTable(id) ON DELETE CASCADE,
            recipient NVARCHAR(254) NOT NULL,
            payload NVARCHAR(MAX) NOT NULL,
            status NVARCHAR(20) NOT NULL,
            createdAt DATETIME NOT NULL,
            claimedAt DATETIME NULL,
            completedAt DATETIME NULL,
            failureReason NVARCHAR(200) NULL,
            CONSTRAINT CK_OrderEmailOutbox_status CHECK (status IN (N'Queued', N'Sending', N'Sent', N'Failed', N'Skipped'))
        );
        CREATE INDEX IX_OrderEmailOutbox_queue ON dbo.OrderEmailOutbox(status, orderId);
    END;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
