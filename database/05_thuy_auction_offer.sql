/* Member 3 extension: auction / optional Buy It Now / Best Offer.
   Apply to CloneEbayDB after database/01 through 04.
   Additive, transactional, safe to rerun; never reset an existing demo.
   New auction times, bids, offers and results are UTC.
   Existing Bid.amount is reused as private maximum bid for NEW flows only.
   Phase 1: schema + fixtures, no buyer bidding/offer code yet. */
USE [CloneEbayDB];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF COL_LENGTH(N'dbo.OrderTable', N'checkoutRequestId') IS NULL
       OR COL_LENGTH(N'dbo.Address', N'postalCode') IS NULL
       OR OBJECT_ID(N'dbo.Bid', N'U') IS NULL
        THROW 51000, 'Run database scripts 01-04 before script 05.', 1;

    IF COL_LENGTH(N'dbo.Product', N'buyItNowPrice') IS NULL
        ALTER TABLE dbo.[Product] ADD [buyItNowPrice] DECIMAL(10,2) NULL;
    IF COL_LENGTH(N'dbo.Product', N'reservePrice') IS NULL
        ALTER TABLE dbo.[Product] ADD [reservePrice] DECIMAL(10,2) NULL;
    IF COL_LENGTH(N'dbo.Product', N'bestOfferEnabled') IS NULL
        ALTER TABLE dbo.[Product] ADD [bestOfferEnabled] BIT NOT NULL CONSTRAINT DF_Product_bestOfferEnabled DEFAULT (0);
    IF COL_LENGTH(N'dbo.Product', N'autoAcceptPrice') IS NULL
        ALTER TABLE dbo.[Product] ADD [autoAcceptPrice] DECIMAL(10,2) NULL;
    IF COL_LENGTH(N'dbo.Product', N'autoDeclinePrice') IS NULL
        ALTER TABLE dbo.[Product] ADD [autoDeclinePrice] DECIMAL(10,2) NULL;
    IF COL_LENGTH(N'dbo.Bid', N'requestId') IS NULL
        ALTER TABLE dbo.[Bid] ADD [requestId] UNIQUEIDENTIFIER NULL;
    IF COL_LENGTH(N'dbo.OrderItem', N'purchaseType') IS NULL
        ALTER TABLE dbo.[OrderItem] ADD [purchaseType] NVARCHAR(20) NOT NULL CONSTRAINT DF_OrderItem_purchaseType DEFAULT (N'FixedPrice');

    -- One immutable result per auction listing. A listing is never reused after closure.
    IF OBJECT_ID(N'dbo.AuctionResult', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.[AuctionResult] (
            [productId] INT NOT NULL CONSTRAINT PK_AuctionResult PRIMARY KEY REFERENCES dbo.[Product]([id]),
            [winnerId] INT NULL REFERENCES dbo.[User]([id]),
            [finalPrice] DECIMAL(10,2) NULL,
            [outcome] NVARCHAR(20) NOT NULL,
            [closedAt] DATETIME NOT NULL CONSTRAINT DF_AuctionResult_closedAt DEFAULT (GETUTCDATE()),
            [orderItemId] INT NULL REFERENCES dbo.[OrderItem]([id]),
            CONSTRAINT CK_AuctionResult_outcome CHECK (
                ([outcome] = N'Won' AND [winnerId] IS NOT NULL AND [finalPrice] IS NOT NULL AND [finalPrice] > 0)
                OR ([outcome] = N'NoSale' AND [winnerId] IS NULL AND [finalPrice] IS NULL AND [orderItemId] IS NULL)
                OR ([outcome] = N'BuyItNow' AND [finalPrice] IS NOT NULL AND [finalPrice] > 0 AND [orderItemId] IS NOT NULL)
            )
        );
    END;

    -- One offer buys one unit in the demo. Accepted offers hold a unit logically
    -- until consumed/expired; future services must enforce that rule atomically.
    IF OBJECT_ID(N'dbo.Offer', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.[Offer] (
            [id] INT IDENTITY(1,1) CONSTRAINT PK_Offer PRIMARY KEY,
            [productId] INT NOT NULL REFERENCES dbo.[Product]([id]),
            [buyerId] INT NOT NULL REFERENCES dbo.[User]([id]),
            [amount] DECIMAL(10,2) NOT NULL,
            [status] NVARCHAR(20) NOT NULL CONSTRAINT DF_Offer_status DEFAULT (N'Pending'),
            [createdAt] DATETIME NOT NULL CONSTRAINT DF_Offer_createdAt DEFAULT (GETUTCDATE()),
            [expiresAt] DATETIME NOT NULL,
            [acceptedPrice] DECIMAL(10,2) NULL,
            [requestId] UNIQUEIDENTIFIER NOT NULL,
            [orderItemId] INT NULL REFERENCES dbo.[OrderItem]([id]),
            CONSTRAINT UQ_Offer_requestId UNIQUE ([requestId]),
            CONSTRAINT CK_Offer_amount CHECK ([amount] > 0),
            CONSTRAINT CK_Offer_status CHECK ([status] IN (N'Pending', N'Accepted', N'Declined', N'Expired', N'Withdrawn')),
            CONSTRAINT CK_Offer_expiry CHECK ([expiresAt] > [createdAt]),
            CONSTRAINT CK_Offer_accepted CHECK (
                ([status] = N'Accepted' AND [acceptedPrice] IS NOT NULL AND [acceptedPrice] = [amount])
                OR ([status] <> N'Accepted' AND [orderItemId] IS NULL AND ([acceptedPrice] IS NULL OR ([status] = N'Expired' AND [acceptedPrice] = [amount])))
            )
        );
    END;

    -- Dynamic SQL is required when referring to columns added earlier in the batch.
    EXEC sys.sp_executesql N'
        IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N''CK_Product_purchaseOptions'' AND parent_object_id = OBJECT_ID(N''dbo.Product''))
            ALTER TABLE dbo.[Product] WITH CHECK ADD CONSTRAINT CK_Product_purchaseOptions CHECK (
                ([buyItNowPrice] IS NULL OR (ISNULL([isAuction],0)=1 AND [price] IS NOT NULL AND [price]>0 AND [buyItNowPrice]>[price]))
                AND ([reservePrice] IS NULL OR (ISNULL([isAuction],0)=1 AND [price] IS NOT NULL AND [price]>0 AND [reservePrice]>=[price] AND ([buyItNowPrice] IS NULL OR [buyItNowPrice]>=[reservePrice])))
                AND ([bestOfferEnabled]=0 OR (ISNULL([isAuction],0)=0 AND [price] IS NOT NULL AND [price]>0))
                AND ([autoAcceptPrice] IS NULL OR ([bestOfferEnabled]=1 AND [autoAcceptPrice]>0 AND [autoAcceptPrice]<=[price]))
                AND ([autoDeclinePrice] IS NULL OR ([bestOfferEnabled]=1 AND [autoDeclinePrice]>0 AND [autoDeclinePrice]<=[price]))
                AND ([autoAcceptPrice] IS NULL OR [autoDeclinePrice] IS NULL OR [autoDeclinePrice]<=[autoAcceptPrice])
            );
        IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N''CK_OrderItem_purchaseType'' AND parent_object_id = OBJECT_ID(N''dbo.OrderItem''))
            ALTER TABLE dbo.[OrderItem] WITH CHECK ADD CONSTRAINT CK_OrderItem_purchaseType CHECK ([purchaseType] IN (N''FixedPrice'', N''AuctionBuyItNow'', N''AuctionWon'', N''BestOffer''));
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N''UX_Bid_requestId'' AND object_id = OBJECT_ID(N''dbo.Bid''))
            CREATE UNIQUE INDEX UX_Bid_requestId ON dbo.[Bid]([requestId]) WHERE [requestId] IS NOT NULL;
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N''IX_Bid_Product_Bidder'' AND object_id = OBJECT_ID(N''dbo.Bid''))
            CREATE INDEX IX_Bid_Product_Bidder ON dbo.[Bid]([productId],[bidderId],[amount] DESC,[bidTime],[id]);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N''IX_Bid_Bidder'' AND object_id = OBJECT_ID(N''dbo.Bid''))
            CREATE INDEX IX_Bid_Bidder ON dbo.[Bid]([bidderId],[productId]);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N''UX_AuctionResult_OrderItem'' AND object_id = OBJECT_ID(N''dbo.AuctionResult''))
            CREATE UNIQUE INDEX UX_AuctionResult_OrderItem ON dbo.[AuctionResult]([orderItemId]) WHERE [orderItemId] IS NOT NULL;
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N''UX_Offer_OrderItem'' AND object_id = OBJECT_ID(N''dbo.Offer''))
            CREATE UNIQUE INDEX UX_Offer_OrderItem ON dbo.[Offer]([orderItemId]) WHERE [orderItemId] IS NOT NULL;
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N''IX_Offer_Product_Status'' AND object_id = OBJECT_ID(N''dbo.Offer''))
            CREATE INDEX IX_Offer_Product_Status ON dbo.[Offer]([productId],[status],[expiresAt]);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N''IX_Offer_Buyer'' AND object_id = OBJECT_ID(N''dbo.Offer''))
            CREATE INDEX IX_Offer_Buyer ON dbo.[Offer]([buyerId],[createdAt]);
    ';

    -- Seed only new titles. Do not reopen old auctions or replenish sold listings.
    DECLARE @sellerId INT = (SELECT id FROM dbo.[User] WHERE email = N'seller@cloneebay.local' AND role = N'Seller');
    DECLARE @categoryId INT = (SELECT MIN(id) FROM dbo.[Category] WHERE name = N'Electronics');
    IF @sellerId IS NULL OR @categoryId IS NULL
        THROW 51001, 'Missing seed Seller or Electronics category. Run script 03 first.', 1;
    EXEC sys.sp_executesql N'
        DECLARE @inserted TABLE (id INT, isAuction BIT);
        INSERT INTO dbo.[Product]([title],[description],[price],[images],[categoryId],[sellerId],[isAuction],[auctionEndTime],[isActive],[createdAt],[buyItNowPrice],[reservePrice],[bestOfferEnabled],[autoAcceptPrice],[autoDeclinePrice])
        OUTPUT inserted.id, inserted.isAuction INTO @inserted
        SELECT v.title, v.descr, v.price, N''https://picsum.photos/seed/''+v.seed+N''/800/600'', @categoryId, @sellerId,
               v.isAuction, CASE WHEN v.isAuction=1 THEN DATEADD(DAY, 1, GETUTCDATE()) ELSE NULL END,
               1, GETUTCDATE(), v.buyNow, v.reserve, v.bestOffer, v.acceptPrice, v.declinePrice
        FROM (VALUES
            (N''[DEMO05] Wireless Headphones - Fixed Price'', N''Fixed-price checkout via cart or Buy It Now.'', 299.00, N''demo05-fixed'', 0, NULL, NULL, 0, NULL, NULL),
            (N''[DEMO05] Vintage Film Camera - Auction'', N''Auction only, single unit, no reserve.'', 75.00, N''demo05-auction'', 1, NULL, NULL, 0, NULL, NULL),
            (N''[DEMO05] Seiko Watch - Auction or Buy It Now'', N''One unit; instant purchase option before first valid bid.'', 100.00, N''demo05-hybrid-a'', 1, 180.00, NULL, 0, NULL, NULL),
            (N''[DEMO05] Collectible Watch - Auction or Buy It Now'', N''Second hybrid listing for testing the other branch.'', 100.00, N''demo05-hybrid-b'', 1, 180.00, NULL, 0, NULL, NULL),
            (N''[DEMO05] MacBook Pro - Best Offer'', N''Fixed price with seller-configured automatic offer thresholds.'', 1500.00, N''demo05-offer'', 0, NULL, NULL, 1, 1300.00, 1200.00)
        ) v(title,descr,price,seed,isAuction,buyNow,reserve,bestOffer,acceptPrice,declinePrice)
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[Product] p WITH (UPDLOCK,HOLDLOCK) WHERE p.title=v.title);
        INSERT INTO dbo.[Inventory]([productId],[quantity],[lastUpdated])
        SELECT id, CASE WHEN isAuction=1 THEN 1 ELSE 5 END, GETUTCDATE() FROM @inserted;
    ', N'@sellerId INT, @categoryId INT', @sellerId=@sellerId, @categoryId=@categoryId;

    COMMIT TRANSACTION;
    PRINT 'Script 05 applied. Existing orders, stock and listings have not been reset.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
-- Verification: no Bid, Offer or Order is created by this script.
SELECT p.id, p.title, p.price, p.isAuction, p.auctionEndTime AS auctionEndUtc,
       p.buyItNowPrice, p.reservePrice, p.bestOfferEnabled, p.autoAcceptPrice, p.autoDeclinePrice,
       COALESCE((SELECT SUM(i.quantity) FROM dbo.[Inventory] i WHERE i.productId=p.id),0) AS stock
FROM dbo.[Product] p WHERE p.title LIKE N'[[]DEMO05]%' ORDER BY p.id;
GO
