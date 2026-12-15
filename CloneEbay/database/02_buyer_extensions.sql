/* =====================================================================
   02_buyer_extensions.sql   (run AFTER 01_CloneEbayDB.sql, safe to run many times)

   The original schema has no place for some BUYER requirements, so this script ADDS
   (it never drops or changes existing columns):

   User          emailConfirmed, emailConfirmToken, emailTokenExpiry  -> e-mail confirmation (Member 1)
                 isLocked                                              -> locked accounts cannot log in
                 createdAt                                             -> "member since"
   Product       isActive (hidden products are not listed), createdAt  -> product list (Member 2)
   Coupon        usedCount                                             -> enforce maxUsage (Member 5)
   OrderTable    discountAmount, couponCode                            -> order total with coupon (Member 3)
   Payment       transactionId                                         -> payment logging (Member 4)
   NEW TABLES    CartItem (server cart, Member 3), Notification (Member 5)
   Indexes for the product list / detail pages (target: < 1 second)
   ===================================================================== */
USE CloneEbayDB;
GO

/* ---------- User ---------- */
DECLARE @firstRun BIT = CASE WHEN COL_LENGTH(N'dbo.[User]', N'emailConfirmed') IS NULL THEN 1 ELSE 0 END;

IF COL_LENGTH(N'dbo.[User]', N'emailConfirmed') IS NULL
    ALTER TABLE dbo.[User] ADD [emailConfirmed] BIT NOT NULL CONSTRAINT DF_User_emailConfirmed DEFAULT 0;
IF COL_LENGTH(N'dbo.[User]', N'emailConfirmToken') IS NULL
    ALTER TABLE dbo.[User] ADD [emailConfirmToken] NVARCHAR(100) NULL;
IF COL_LENGTH(N'dbo.[User]', N'emailTokenExpiry') IS NULL
    ALTER TABLE dbo.[User] ADD [emailTokenExpiry] DATETIME NULL;
IF COL_LENGTH(N'dbo.[User]', N'isLocked') IS NULL
    ALTER TABLE dbo.[User] ADD [isLocked] BIT NOT NULL CONSTRAINT DF_User_isLocked DEFAULT 0;
IF COL_LENGTH(N'dbo.[User]', N'createdAt') IS NULL
    ALTER TABLE dbo.[User] ADD [createdAt] DATETIME NULL CONSTRAINT DF_User_createdAt DEFAULT GETDATE();

-- accounts that existed before e-mail confirmation was introduced are treated as confirmed
IF @firstRun = 1
    EXEC(N'UPDATE dbo.[User] SET [emailConfirmed] = 1');
GO

/* ---------- Product ---------- */
IF COL_LENGTH(N'dbo.[Product]', N'isActive') IS NULL
    ALTER TABLE dbo.[Product] ADD [isActive] BIT NOT NULL CONSTRAINT DF_Product_isActive DEFAULT 1;
IF COL_LENGTH(N'dbo.[Product]', N'createdAt') IS NULL
    ALTER TABLE dbo.[Product] ADD [createdAt] DATETIME NULL CONSTRAINT DF_Product_createdAt DEFAULT GETDATE();
GO

/* ---------- Coupon / OrderTable / Payment ---------- */
IF COL_LENGTH(N'dbo.[Coupon]', N'usedCount') IS NULL
    ALTER TABLE dbo.[Coupon] ADD [usedCount] INT NOT NULL CONSTRAINT DF_Coupon_usedCount DEFAULT 0;

IF COL_LENGTH(N'dbo.[OrderTable]', N'discountAmount') IS NULL
    ALTER TABLE dbo.[OrderTable] ADD [discountAmount] DECIMAL(10,2) NULL;
IF COL_LENGTH(N'dbo.[OrderTable]', N'couponCode') IS NULL
    ALTER TABLE dbo.[OrderTable] ADD [couponCode] NVARCHAR(50) NULL;

IF COL_LENGTH(N'dbo.[Payment]', N'transactionId') IS NULL
    ALTER TABLE dbo.[Payment] ADD [transactionId] NVARCHAR(100) NULL;

GO

/* ---------- new tables ---------- */
IF OBJECT_ID(N'dbo.[CartItem]', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[CartItem] (
        [id]        INT IDENTITY(1,1) PRIMARY KEY,
        [userId]    INT NOT NULL FOREIGN KEY REFERENCES dbo.[User](id),
        [productId] INT NOT NULL FOREIGN KEY REFERENCES dbo.[Product](id),
        [quantity]  INT NOT NULL CONSTRAINT DF_CartItem_quantity DEFAULT 1,
        [addedAt]   DATETIME NOT NULL CONSTRAINT DF_CartItem_addedAt DEFAULT GETDATE(),
        CONSTRAINT UQ_CartItem_User_Product UNIQUE ([userId], [productId])
    );
END
GO

IF OBJECT_ID(N'dbo.[Notification]', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Notification] (
        [id]        INT IDENTITY(1,1) PRIMARY KEY,
        [userId]    INT NOT NULL FOREIGN KEY REFERENCES dbo.[User](id),
        [type]      NVARCHAR(30)  NOT NULL,   -- Order | Promotion | Feedback | System
        [title]     NVARCHAR(200) NOT NULL,
        [content]   NVARCHAR(MAX) NULL,
        [isRead]    BIT NOT NULL CONSTRAINT DF_Notification_isRead DEFAULT 0,
        [createdAt] DATETIME NOT NULL CONSTRAINT DF_Notification_createdAt DEFAULT GETDATE()
    );
END
GO

/* ---------- indexes ---------- */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Product_Category_Active' AND object_id = OBJECT_ID(N'dbo.[Product]'))
    CREATE INDEX IX_Product_Category_Active ON dbo.[Product]([categoryId], [isActive]) INCLUDE ([price], [sellerId]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Review_Product' AND object_id = OBJECT_ID(N'dbo.[Review]'))
    CREATE INDEX IX_Review_Product ON dbo.[Review]([productId]) INCLUDE ([rating], [createdAt]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Inventory_Product' AND object_id = OBJECT_ID(N'dbo.[Inventory]'))
    CREATE INDEX IX_Inventory_Product ON dbo.[Inventory]([productId]) INCLUDE ([quantity]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Store_Seller' AND object_id = OBJECT_ID(N'dbo.[Store]'))
    CREATE INDEX IX_Store_Seller ON dbo.[Store]([sellerId]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Order_Buyer' AND object_id = OBJECT_ID(N'dbo.[OrderTable]'))
    CREATE INDEX IX_Order_Buyer ON dbo.[OrderTable]([buyerId], [orderDate]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Notification_User' AND object_id = OBJECT_ID(N'dbo.[Notification]'))
    CREATE INDEX IX_Notification_User ON dbo.[Notification]([userId], [isRead], [createdAt]);
GO

PRINT 'Buyer extensions applied.';
GO
