/* Product detail page + Advanced search (eBay clone).
   Apply to CloneEbayDB after database/01 through 06.
   Additive, transactional, safe to rerun. Never drops or resets data.
   Adds listing attributes (condition, brand, list price, shipping / returns, location, variants...),
   seller profile figures on Store, and demo values for the existing sample products.
   All demo figures (sold / watchers / feedback / ratings) are seed data, not live statistics. */
USE [CloneEbayDB];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF COL_LENGTH(N'dbo.Product', N'buyItNowPrice') IS NULL OR OBJECT_ID(N'dbo.Offer', N'U') IS NULL
        THROW 51000, 'Run database scripts 01-06 before script 07.', 1;

    /* ---------------- Product ---------------- */
    IF COL_LENGTH(N'dbo.Product', N'itemCondition') IS NULL ALTER TABLE dbo.[Product] ADD [itemCondition] NVARCHAR(30) NULL;
    IF COL_LENGTH(N'dbo.Product', N'subtitle') IS NULL ALTER TABLE dbo.[Product] ADD [subtitle] NVARCHAR(200) NULL;
    IF COL_LENGTH(N'dbo.Product', N'brand') IS NULL ALTER TABLE dbo.[Product] ADD [brand] NVARCHAR(100) NULL;
    IF COL_LENGTH(N'dbo.Product', N'listPrice') IS NULL ALTER TABLE dbo.[Product] ADD [listPrice] DECIMAL(10,2) NULL;
    IF COL_LENGTH(N'dbo.Product', N'itemSpecifics') IS NULL ALTER TABLE dbo.[Product] ADD [itemSpecifics] NVARCHAR(MAX) NULL;   -- JSON object {"Name":"Value"}
    IF COL_LENGTH(N'dbo.Product', N'variants') IS NULL ALTER TABLE dbo.[Product] ADD [variants] NVARCHAR(MAX) NULL;               -- JSON object {"Size":["S","M"]}
    IF COL_LENGTH(N'dbo.Product', N'itemLocation') IS NULL ALTER TABLE dbo.[Product] ADD [itemLocation] NVARCHAR(150) NULL;      -- display text
    IF COL_LENGTH(N'dbo.Product', N'itemCountry') IS NULL ALTER TABLE dbo.[Product] ADD [itemCountry] NVARCHAR(2) NULL;          -- ISO code
    IF COL_LENGTH(N'dbo.Product', N'shipsTo') IS NULL ALTER TABLE dbo.[Product] ADD [shipsTo] NVARCHAR(200) NOT NULL CONSTRAINT DF_Product_shipsTo DEFAULT (N'Worldwide'); -- Worldwide or CSV of ISO codes
    IF COL_LENGTH(N'dbo.Product', N'shippingCost') IS NULL ALTER TABLE dbo.[Product] ADD [shippingCost] DECIMAL(10,2) NULL;
    IF COL_LENGTH(N'dbo.Product', N'freeShipping') IS NULL ALTER TABLE dbo.[Product] ADD [freeShipping] BIT NOT NULL CONSTRAINT DF_Product_freeShipping DEFAULT (0);
    IF COL_LENGTH(N'dbo.Product', N'localPickup') IS NULL ALTER TABLE dbo.[Product] ADD [localPickup] BIT NOT NULL CONSTRAINT DF_Product_localPickup DEFAULT (0);
    IF COL_LENGTH(N'dbo.Product', N'returnsAccepted') IS NULL ALTER TABLE dbo.[Product] ADD [returnsAccepted] BIT NOT NULL CONSTRAINT DF_Product_returnsAccepted DEFAULT (0);
    IF COL_LENGTH(N'dbo.Product', N'freeReturns') IS NULL ALTER TABLE dbo.[Product] ADD [freeReturns] BIT NOT NULL CONSTRAINT DF_Product_freeReturns DEFAULT (0);
    IF COL_LENGTH(N'dbo.Product', N'returnDays') IS NULL ALTER TABLE dbo.[Product] ADD [returnDays] INT NULL;
    IF COL_LENGTH(N'dbo.Product', N'authorizedSeller') IS NULL ALTER TABLE dbo.[Product] ADD [authorizedSeller] BIT NOT NULL CONSTRAINT DF_Product_authorizedSeller DEFAULT (0);
    IF COL_LENGTH(N'dbo.Product', N'listedAsLot') IS NULL ALTER TABLE dbo.[Product] ADD [listedAsLot] BIT NOT NULL CONSTRAINT DF_Product_listedAsLot DEFAULT (0);
    IF COL_LENGTH(N'dbo.Product', N'benefitsCharity') IS NULL ALTER TABLE dbo.[Product] ADD [benefitsCharity] BIT NOT NULL CONSTRAINT DF_Product_benefitsCharity DEFAULT (0);
    IF COL_LENGTH(N'dbo.Product', N'authenticityGuarantee') IS NULL ALTER TABLE dbo.[Product] ADD [authenticityGuarantee] BIT NOT NULL CONSTRAINT DF_Product_authenticityGuarantee DEFAULT (0);
    IF COL_LENGTH(N'dbo.Product', N'soldCount') IS NULL ALTER TABLE dbo.[Product] ADD [soldCount] INT NOT NULL CONSTRAINT DF_Product_soldCount DEFAULT (0);
    IF COL_LENGTH(N'dbo.Product', N'watchCount') IS NULL ALTER TABLE dbo.[Product] ADD [watchCount] INT NOT NULL CONSTRAINT DF_Product_watchCount DEFAULT (0);

    /* ---------------- Store (seller profile figures) ---------------- */
    IF COL_LENGTH(N'dbo.Store', N'positiveRate') IS NULL ALTER TABLE dbo.[Store] ADD [positiveRate] DECIMAL(5,2) NULL;
    IF COL_LENGTH(N'dbo.Store', N'feedbackCount') IS NULL ALTER TABLE dbo.[Store] ADD [feedbackCount] INT NULL;
    IF COL_LENGTH(N'dbo.Store', N'itemsSold') IS NULL ALTER TABLE dbo.[Store] ADD [itemsSold] INT NULL;
    IF COL_LENGTH(N'dbo.Store', N'shipCostRating') IS NULL ALTER TABLE dbo.[Store] ADD [shipCostRating] DECIMAL(3,1) NULL;
    IF COL_LENGTH(N'dbo.Store', N'shipSpeedRating') IS NULL ALTER TABLE dbo.[Store] ADD [shipSpeedRating] DECIMAL(3,1) NULL;
    IF COL_LENGTH(N'dbo.Store', N'commRating') IS NULL ALTER TABLE dbo.[Store] ADD [commRating] DECIMAL(3,1) NULL;
    IF COL_LENGTH(N'dbo.Store', N'respondsWithinHours') IS NULL ALTER TABLE dbo.[Store] ADD [respondsWithinHours] INT NULL;

    /* ---------------- indexes used by Advanced search ---------------- */
    EXEC sys.sp_executesql N'
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N''IX_Product_Seller_Active'' AND object_id = OBJECT_ID(N''dbo.Product''))
            CREATE INDEX IX_Product_Seller_Active ON dbo.[Product]([sellerId], [isActive]);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N''IX_OrderItem_Product'' AND object_id = OBJECT_ID(N''dbo.OrderItem''))
            CREATE INDEX IX_OrderItem_Product ON dbo.[OrderItem]([productId]) INCLUDE ([quantity]);
    ';

    /* ---------------- demo values for the sample products (only rows not enriched yet) ---------------- */
    EXEC sys.sp_executesql N'
        UPDATE p SET
            itemCondition = CASE WHEN p.title LIKE N''%Camera%'' THEN N''Used'' WHEN p.id % 5 = 0 THEN N''New with box'' ELSE N''New'' END,
            brand = CASE
                WHEN p.title LIKE N''%Headphones%'' THEN N''SoundMax''  WHEN p.title LIKE N''%Keyboard%'' THEN N''KeyCraft''
                WHEN p.title LIKE N''%Monitor%'' THEN N''ViewPro''       WHEN p.title LIKE N''%Camera%'' THEN N''Pentax''
                WHEN p.title LIKE N''%Speaker%'' THEN N''WaveBox''       WHEN p.title LIKE N''%Denim%'' THEN N''Urban Denim''
                WHEN p.title LIKE N''%Bag%'' THEN N''Casa Leather''      WHEN p.title LIKE N''%Sneakers%'' THEN N''Stride''
                WHEN p.title LIKE N''%Yoga%'' THEN N''ZenFit''           WHEN p.title LIKE N''%Plant%'' THEN N''Terra Home''
                WHEN p.title LIKE N''%Lamp%'' THEN N''Lumio''            WHEN p.title LIKE N''%Blocks%'' THEN N''BrickWorld''
                ELSE N''Unbranded'' END,
            listPrice = CASE WHEN p.id % 3 = 0 AND p.price IS NOT NULL AND p.isAuction = 0 THEN ROUND(p.price * 1.25, 2) ELSE NULL END,
            itemLocation = CASE p.id % 3 WHEN 0 THEN N''Los Angeles, California, United States'' WHEN 1 THEN N''Houston, Texas, United States'' ELSE N''Hanoi, Vietnam'' END,
            itemCountry  = CASE p.id % 3 WHEN 2 THEN N''VN'' ELSE N''US'' END,
            shipsTo = CASE WHEN p.id % 4 = 3 THEN N''US,CA'' ELSE N''Worldwide'' END,
            freeShipping = CASE WHEN p.id % 2 = 1 THEN 1 ELSE 0 END,
            shippingCost = CASE WHEN p.id % 2 = 1 THEN 0 ELSE CAST(4.99 + (p.id % 5) AS DECIMAL(10,2)) END,
            localPickup = CASE WHEN p.id % 6 = 0 THEN 1 ELSE 0 END,
            returnsAccepted = 1,
            freeReturns = CASE WHEN p.id % 2 = 1 THEN 1 ELSE 0 END,
            returnDays = 30,
            authorizedSeller = CASE WHEN p.id % 4 = 1 THEN 1 ELSE 0 END,
            listedAsLot = CASE WHEN p.title LIKE N''%pcs%'' OR p.title LIKE N''%Set%'' THEN 1 ELSE 0 END,
            benefitsCharity = CASE WHEN p.id % 7 = 0 THEN 1 ELSE 0 END,
            authenticityGuarantee = CASE WHEN p.title LIKE N''%Bag%'' OR p.title LIKE N''%Sneakers%'' OR p.title LIKE N''%Watch%'' THEN 1 ELSE 0 END,
            soldCount = (p.id * 53) % 900,
            watchCount = (p.id * 17) % 240,
            itemSpecifics = CASE c.name
                WHEN N''Electronics'' THEN N''{"Connectivity":"Wireless","Color":"Black","Country of Origin":"China","Warranty":"1 Year"}''
                WHEN N''Fashion'' THEN N''{"Department":"Unisex Adults","Material":"Cotton","Pattern":"Solid","Country of Origin":"China"}''
                WHEN N''Sports'' THEN N''{"Department":"Unisex Adults","Activity":"Fitness & Training","Country of Origin":"China"}''
                WHEN N''Books'' THEN N''{"Language":"English","Format":"Paperback","Type":"Textbook"}''
                ELSE N''{"Country of Origin":"China","Features":"Durable","Type":"Standard"}'' END,
            variants = CASE
                WHEN p.title LIKE N''%Denim Jacket%'' THEN N''{"Size":["S","M","L","XL"],"Color":["Blue","Black"]}''
                WHEN p.title LIKE N''%Sneakers%'' THEN N''{"US Shoe Size":["7","8","9","10","11"],"Color":["White","Black"]}''
                ELSE NULL END
        FROM dbo.[Product] p
        LEFT JOIN dbo.[Category] c ON c.id = p.categoryId
        WHERE p.itemCondition IS NULL;

        UPDATE s SET
            positiveRate = ISNULL(s.positiveRate, 98.7), feedbackCount = ISNULL(s.feedbackCount, 12450), itemsSold = ISNULL(s.itemsSold, 48200),
            shipCostRating = ISNULL(s.shipCostRating, 4.9), shipSpeedRating = ISNULL(s.shipSpeedRating, 4.9),
            commRating = ISNULL(s.commRating, 5.0), respondsWithinHours = ISNULL(s.respondsWithinHours, 24)
        FROM dbo.[Store] s;
    ';

    /* ---------------- demo seller + listing that mirrors the eBay reference page ---------------- */
    DECLARE @hash NVARCHAR(255) = (SELECT TOP 1 [password] FROM dbo.[User] WHERE email = N'seller@cloneebay.local');
    IF @hash IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.[User] WHERE email = N'crocs@cloneebay.local')
        INSERT INTO dbo.[User]([username],[email],[password],[role],[avatarURL],[emailConfirmed],[isLocked],[createdAt])
        VALUES (N'Crocs', N'crocs@cloneebay.local', @hash, N'Seller', NULL, 1, 0, '2011-07-15');

    EXEC sys.sp_executesql N'
        DECLARE @sellerId INT = (SELECT id FROM dbo.[User] WHERE email = N''crocs@cloneebay.local'');
        DECLARE @catId INT = (SELECT MIN(id) FROM dbo.[Category] WHERE name = N''Fashion'');
        IF @sellerId IS NOT NULL AND @catId IS NOT NULL
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.[Store] WHERE sellerId = @sellerId)
                INSERT INTO dbo.[Store]([sellerId],[storeName],[description],[bannerImageURL],[positiveRate],[feedbackCount],[itemsSold],[shipCostRating],[shipSpeedRating],[commRating],[respondsWithinHours])
                VALUES (@sellerId, N''Crocs'', N''Welcome to the official Crocs store. Shop bestselling clogs, sandals, slides, work shoes, and Jibbitz charms. Find Classic Clogs, Baya, Echo, Brooklyn, Crush, Hiker, and Crocs at Work styles in every size and color.'', NULL, 99.80, 352212, 1700000, 5.0, 5.0, 5.0, 24);

            IF NOT EXISTS (SELECT 1 FROM dbo.[Product] WHERE title = N''Crocs Adult Classic Fleece Lined Clogs'')
            BEGIN
                DECLARE @ins TABLE (id INT);
                INSERT INTO dbo.[Product]([title],[description],[price],[images],[categoryId],[sellerId],[isAuction],[auctionEndTime],[isActive],[createdAt],
                    [bestOfferEnabled],[itemCondition],[subtitle],[brand],[listPrice],[itemSpecifics],[variants],[itemLocation],[itemCountry],[shipsTo],
                    [shippingCost],[freeShipping],[localPickup],[returnsAccepted],[freeReturns],[returnDays],[authorizedSeller],[listedAsLot],[benefitsCharity],[authenticityGuarantee],[soldCount],[watchCount])
                OUTPUT inserted.id INTO @ins
                VALUES (N''Crocs Adult Classic Fleece Lined Clogs'',
                    N''Classic Clog with a warm, fuzzy fleece lining. Lightweight, water-friendly and easy to clean. Slip-on design with pivoting heel straps.'' + CHAR(13) + CHAR(10) +
                    N''Please note: sizes are listed as men''''s sizes. Order one size up from your women''''s size.'',
                    30.00,
                    N''https://picsum.photos/seed/crocs-a/900/700;https://picsum.photos/seed/crocs-b/900/700;https://picsum.photos/seed/crocs-c/900/700;https://picsum.photos/seed/crocs-d/900/700;https://picsum.photos/seed/crocs-e/900/700'',
                    @catId, @sellerId, 0, NULL, 1, GETUTCDATE(),
                    0, N''New with box'', N''Official Crocs Store - Free Returns'', N''Crocs'', 59.99,
                    N''{"Department":"Unisex Adults","Style":"Unisex Clog","Upper Material":"EVA (Ethylene Vinyl Acetate)","Pattern":"Solid","Lining Material":"Polyester","Insole Material":"Polyester","Outsole Material":"EVA (Ethylene Vinyl Acetate)","Closure":"Slip On","Shoe Width":"Medium","Occasion":"Casual","Theme":"Fuzzy","Toe Shape":"Round Toe","Country of Origin":"China"}'',
                    N''{"US Shoe Size":["M 4 / W 6","M 5 / W 7","M 6 / W 8","M 7 / W 9","M 8 / W 10","M 9 / W 11","M 10 / W 12","M 11 / W 13"],"Color":["Black","Grey","Navy","Red"]}'',
                    N''Vandalia, Ohio, United States'', N''US'', N''US'',
                    0, 1, 0, 1, 1, 30, 1, 0, 0, 0, 792, 228);
                INSERT INTO dbo.[Inventory]([productId],[quantity],[lastUpdated]) SELECT id, 500, GETUTCDATE() FROM @ins;
            END;
        END;
    ';

    /* a coupon like the one shown on the reference page (shown in the product page "coupon" box) */
    IF NOT EXISTS (SELECT 1 FROM dbo.[Coupon] WHERE code = N'SHOPGIFTS20')
        INSERT INTO dbo.[Coupon]([code],[discountPercent],[startDate],[endDate],[maxUsage],[productId],[usedCount])
        VALUES (N'SHOPGIFTS20', 20.00, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 30, GETDATE()), 500, NULL, 0);

    COMMIT TRANSACTION;
    PRINT 'Script 07 applied. Existing orders, stock and listings have not been reset.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
-- Verification
SELECT p.id, p.title, p.itemCondition, p.brand, p.price, p.listPrice, p.itemCountry, p.shipsTo, p.freeShipping, p.soldCount, p.watchCount
FROM dbo.[Product] p ORDER BY p.id;
GO
