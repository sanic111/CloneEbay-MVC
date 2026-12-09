/* =====================================================================
   03_seed_data.sql   (run AFTER 02_buyer_extensions.sql, safe to run many times)

   Test accounts (passwords are stored as BCrypt hashes, never as plain text):
     Buyer   buyer@cloneebay.local    / Buyer@123     (use this one to test the site)
     Buyer   buyer2@cloneebay.local   / Buyer@123
   seller@ / seller2@cloneebay.local (password Seller@123) are only the OWNERS of the sample products
   (Product.sellerId needs a user). This site has no seller / admin screens.
   Product images use https://picsum.photos (needs internet); the site falls back to a placeholder.
   ===================================================================== */
USE CloneEbayDB;
GO
SET NOCOUNT ON;

/* ---------- users ---------- */
INSERT INTO [User]([username],[email],[password],[role],[avatarURL],[emailConfirmed],[isLocked],[createdAt])
SELECT v.username, v.email, v.pwd, v.role, NULL, 1, 0, GETDATE()
FROM (VALUES
    (N'Tech Seller',  N'seller@cloneebay.local',  N'$2b$11$vNy.SnL2BFr9b4HUvccHpOBXONi34vgKaG2Mo6V94tC6JeDJz1MFi', N'Seller'),
    (N'Home Seller',  N'seller2@cloneebay.local', N'$2b$11$vNy.SnL2BFr9b4HUvccHpOBXONi34vgKaG2Mo6V94tC6JeDJz1MFi', N'Seller'),
    (N'Test Buyer',   N'buyer@cloneebay.local',   N'$2b$11$2dOxdrVycPNqc5hYAv0tCuCt1hIJrcePjgJGqSNf9.MJmCYtjNLiW',  N'Buyer'),
    (N'Second Buyer', N'buyer2@cloneebay.local',  N'$2b$11$2dOxdrVycPNqc5hYAv0tCuCt1hIJrcePjgJGqSNf9.MJmCYtjNLiW',  N'Buyer')
) AS v(username, email, pwd, role)
WHERE NOT EXISTS (SELECT 1 FROM [User] u WHERE u.email = v.email);

/* ---------- stores (shown on the product page) ---------- */
INSERT INTO [Store]([sellerId],[storeName],[description],[bannerImageURL])
SELECT u.id, v.storeName, v.descr, NULL
FROM (VALUES
    (N'seller@cloneebay.local',  N'TechWorld',  N'Gadgets, audio and computers at fair prices.'),
    (N'seller2@cloneebay.local', N'HomeAndMore', N'Everything for your home, sport and hobbies.')
) AS v(email, storeName, descr)
JOIN [User] u ON u.email = v.email
WHERE NOT EXISTS (SELECT 1 FROM [Store] s WHERE s.sellerId = u.id);

/* ---------- categories ---------- */
INSERT INTO [Category]([name])
SELECT v.name
FROM (VALUES (N'Electronics'), (N'Fashion'), (N'Home & Garden'), (N'Sports'), (N'Toys'), (N'Books')) AS v(name)
WHERE NOT EXISTS (SELECT 1 FROM [Category] c WHERE c.name = v.name);

/* ---------- products (images separated by ';') ---------- */
INSERT INTO [Product]([title],[description],[price],[images],[categoryId],[sellerId],[isAuction],[auctionEndTime],[isActive],[createdAt])
SELECT v.title, v.descr, v.price,
       N'https://picsum.photos/seed/' + v.seed + N'a/800/600;https://picsum.photos/seed/' + v.seed + N'b/800/600',
       c.id, u.id, v.isAuction,
       CASE WHEN v.isAuction = 1 THEN DATEADD(DAY, 3, GETDATE()) ELSE NULL END,
       1, DATEADD(MINUTE, -v.age, GETDATE())
FROM (VALUES
 (N'Wireless Noise-Cancelling Headphones', N'Over-ear Bluetooth headphones with active noise cancelling and 30 hours of battery life.', 129.99, N'Electronics', N'seller@cloneebay.local', N'p01', 0, 10),
 (N'Mechanical Keyboard 75%',              N'Hot-swappable switches, RGB backlight, aluminium case.',                                     89.50, N'Electronics', N'seller@cloneebay.local', N'p02', 0, 20),
 (N'27-inch 4K Monitor',                   N'IPS panel, 60 Hz, USB-C with 65 W power delivery.',                                         319.00, N'Electronics', N'seller@cloneebay.local', N'p03', 0, 30),
 (N'Vintage Film Camera (auction)',        N'Fully working 35mm film camera from the 1980s. Sold as seen.',                               75.00, N'Electronics', N'seller@cloneebay.local', N'p04', 1, 40),
 (N'Portable Bluetooth Speaker',           N'Waterproof (IPX7) speaker with 12 hours of playtime.',                                       39.99, N'Electronics', N'seller@cloneebay.local', N'p05', 0, 50),
 (N'Classic Denim Jacket',                 N'Unisex denim jacket, 100% cotton, regular fit.',                                             59.90, N'Fashion',     N'seller2@cloneebay.local', N'p06', 0, 60),
 (N'Leather Crossbody Bag',                N'Genuine leather bag with adjustable strap and two compartments.',                            84.00, N'Fashion',     N'seller2@cloneebay.local', N'p07', 0, 70),
 (N'Running Sneakers',                     N'Lightweight breathable sneakers for daily running.',                                         72.25, N'Sports',      N'seller2@cloneebay.local', N'p08', 0, 80),
 (N'Yoga Mat 6mm',                         N'Non-slip eco-friendly yoga mat with carry strap.',                                           22.00, N'Sports',      N'seller2@cloneebay.local', N'p09', 0, 90),
 (N'Ceramic Plant Pot Set',                N'Set of 3 minimalist ceramic pots with drainage plates.',                                     27.50, N'Home & Garden', N'seller2@cloneebay.local', N'p10', 0, 100),
 (N'LED Desk Lamp',                        N'Dimmable desk lamp with 3 colour temperatures and USB charging port.',                       34.99, N'Home & Garden', N'seller2@cloneebay.local', N'p11', 0, 110),
 (N'Building Blocks 1000 pcs',             N'Creative bricks compatible with major brands. Ages 6+.',                                     29.99, N'Toys',        N'seller2@cloneebay.local', N'p12', 0, 120),
 (N'Clean Code (paperback)',               N'A handbook of agile software craftsmanship.',                                                31.00, N'Books',       N'seller@cloneebay.local', N'p13', 0, 130),
 (N'Domain-Driven Design (paperback)',     N'Tackling complexity in the heart of software.',                                              45.00, N'Books',       N'seller@cloneebay.local', N'p14', 0, 140)
) AS v(title, descr, price, cat, seller, seed, isAuction, age)
JOIN [Category] c ON c.name = v.cat
JOIN [User] u ON u.email = v.seller
WHERE NOT EXISTS (SELECT 1 FROM [Product] p WHERE p.title = v.title);

/* ---------- inventory (the camera is out of stock on purpose) ---------- */
INSERT INTO [Inventory]([productId],[quantity],[lastUpdated])
SELECT p.id, CASE WHEN p.title LIKE N'%Camera%' THEN 0 ELSE 3 + (p.id * 7) % 45 END, GETDATE()
FROM [Product] p
WHERE NOT EXISTS (SELECT 1 FROM [Inventory] i WHERE i.productId = p.id);

/* ---------- reviews (some products stay without reviews) ---------- */
INSERT INTO [Review]([productId],[reviewerId],[rating],[comment],[createdAt])
SELECT p.id, b.id, 3 + (p.id % 3), N'Good value for the price. Arrived on time and as described.', DATEADD(DAY, -(p.id % 20), GETDATE())
FROM [Product] p
CROSS JOIN [User] b
WHERE b.email = N'buyer@cloneebay.local' AND p.id % 5 <> 0
  AND NOT EXISTS (SELECT 1 FROM [Review] r WHERE r.productId = p.id AND r.reviewerId = b.id);

INSERT INTO [Review]([productId],[reviewerId],[rating],[comment],[createdAt])
SELECT p.id, b.id, 4 + (p.id % 2), N'Very satisfied, would buy again!' + CHAR(13) + CHAR(10) + N'Seller answered my questions quickly.', DATEADD(DAY, -(p.id % 10), GETDATE())
FROM [Product] p
CROSS JOIN [User] b
WHERE b.email = N'buyer2@cloneebay.local' AND p.id % 2 = 0
  AND NOT EXISTS (SELECT 1 FROM [Review] r WHERE r.productId = p.id AND r.reviewerId = b.id);

/* ---------- addresses of the test buyer (for Member 3) ---------- */
INSERT INTO [Address]([userId],[fullName],[phone],[street],[city],[state],[country],[isDefault])
SELECT u.id, v.fullName, v.phone, v.street, v.city, v.state, v.country, v.isDefault
FROM (VALUES
    (N'Test Buyer', N'0901234567', N'12 Tran Hung Dao', N'Hanoi',     N'Hoan Kiem', N'Vietnam', 1),
    (N'Test Buyer', N'0907654321', N'45 Nguyen Hue',    N'Ho Chi Minh', N'District 1', N'Vietnam', 0)
) AS v(fullName, phone, street, city, state, country, isDefault)
JOIN [User] u ON u.email = N'buyer@cloneebay.local'
WHERE NOT EXISTS (SELECT 1 FROM [Address] a WHERE a.userId = u.id AND a.street = v.street);

/* ---------- coupons (for Member 5) ---------- */
INSERT INTO [Coupon]([code],[discountPercent],[startDate],[endDate],[maxUsage],[productId],[usedCount])
SELECT v.code, v.pct, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 60, GETDATE()), v.maxUsage, NULL, 0
FROM (VALUES (N'WELCOME10', 10.00, 100), (N'SUMMER20', 20.00, 50)) AS v(code, pct, maxUsage)
WHERE NOT EXISTS (SELECT 1 FROM [Coupon] c WHERE c.code = v.code);

PRINT 'Seed data loaded.';
GO
