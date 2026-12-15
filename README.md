# CloneEbay – Buyer (Nhóm 1) – ASP.NET Core MVC

Phần **Người mua (Buyer)** của website mua bán kiểu eBay. Dự án chỉ gồm chức năng của người mua; các vai trò khác (Seller, Admin…) là module của nhóm khác và **không có trong dự án này**.

Kiến trúc **3 lớp**, **Repository + Singleton (DAO / AppConfig)**, **EF Core + SQL Server**, .NET 8.

> **Trạng thái:** Thành viên 1 (Auth/Profile), Thành viên 2 (Product) và Thành viên 3 (Cart/Checkout/Address/PlaceOrder, Auction, Best Offer, Bids/Offers, Order Confirmation Email) đã có code. Các phần mở rộng của Thành viên 3 cần xác nhận build/test và E2E trên bản tích hợp cuối. Payment, Order History, Return, Review, Coupon và Notification còn chờ tích hợp theo [docs/TASKS.md](docs/TASKS.md). CI trên PR phải chạy xanh.

## 1. Chạy dự án

Yêu cầu: Visual Studio 2022 (hoặc `dotnet` CLI), **.NET 8 SDK**, SQL Server 2019+ và SSMS.

### 1.1. Khởi tạo / cập nhật database

- **Máy mới, chưa có DB `CloneEbayDB`:** mở SSMS và chạy lần lượt trong `database/`:
  1. `01_CloneEbayDB.sql` – tạo DB và schema gốc.
  2. `02_buyer_extensions.sql` – bổ sung các cột, bảng và index Buyer.
  3. `03_seed_data.sql` – tài khoản và sản phẩm mẫu.
  4. `04_thuy_checkout.sql` – bổ sung `Address.street2`, `Address.postalCode`, `OrderTable.guestEmail`, `OrderTable.checkoutRequestId` và unique index `UX_Order_CheckoutRequest` chống tạo đơn trùng.
  5. `05_thuy_auction_offer.sql` – bổ sung cấu hình listing, Bid, AuctionResult, Offer và OrderItem.purchaseType; seed 5 sản phẩm `[DEMO05]`.
  6. `06_thuy_order_email.sql` – tạo OrderEmailOutbox cho email tiếp nhận đơn hàng.
- **Máy đã có DB:** chỉ chạy các script còn thiếu theo thứ tự 04 → 05 → 06. Không chạy lại 01 hoặc tạo lại DB. Chạy lại 05 không mở lại phiên đã kết thúc hoặc reset kho; 06 không gửi lại email cho đơn cũ.
- Dùng solution và thư mục `database/` ở **gốc repository**, không dùng bản `CloneEbay/` lồng bên trong (bản cũ).

### 1.2. Dữ liệu địa chỉ giao hàng

`Services/Data/shipping-address-data.json` phải chứa đủ 34 tỉnh/thành và 3.321 xã/phường/đặc khu (snapshot 20/09/2026). Nếu file đã import đầy đủ và được commit thì không cần tải lại. Nếu chưa, chạy tại thư mục solution:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Import-VietnamAddresses.ps1
```

Nếu script để ngoài project, sửa `$root` trong script thành đường dẫn tuyệt đối tới thư mục chứa `CloneEbay.sln`, rồi gọi `-File` với đường dẫn script thật. Sau import, build lại để nhúng JSON vào assembly. Không cần API key hoặc Internet để sử dụng dữ liệu địa chỉ khi chạy website. Nguồn: [Địa Chỉ Việt](https://diachiviet.com/du-lieu-mo/), [snapshot GitHub](https://github.com/HuyChuong/vietnam-administrative-units/tree/17bc7dd44aa71b1aff671664c6ccb2bd21ed5e32), CC BY 4.0; dữ liệu được chọn trường và nhóm theo tỉnh. ZIP chỉ được gợi ý/kiểm tra định dạng, không xác thực khả năng giao hàng.

### 1.3. Cấu hình kết nối SQL Server

Dùng đúng tên server/instance trong SSMS. Với Windows Authentication, ví dụ cấu hình local (không commit cấu hình riêng của máy):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=CloneEbayDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Có thể override bằng biến môi trường `ConnectionStrings__DefaultConnection` (được cả MVC và `AppConfig` đọc). Ví dụ PowerShell tại thư mục chứa `CloneEbay.sln`:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=.\SQLEXPRESS;Database=CloneEbayDB;Trusted_Connection=True;TrustServerCertificate=True;'
dotnet restore CloneEbay.sln
dotnet build CloneEbay.sln
dotnet test CloneEbay.sln
dotnet run --project CloneEbay.Web --launch-profile https
```

Nếu dùng Visual Studio: cấu hình biến môi trường cho tiến trình VS (hoặc sửa `CloneEbay.Web/appsettings.json` chỉ trên máy local, không stage file cấu hình cá nhân), mở `CloneEbay.sln`, chọn `CloneEbay.Web` làm Startup Project, profile `https`, Build Solution rồi F5/Ctrl+F5. Website: `https://localhost:7180` (HTTP `http://localhost:5180`). Test qua Test Explorer.

Không commit connection string riêng của máy, mật khẩu SQL/SMTP hoặc JWT key thật. `TrustServerCertificate=True` chỉ dùng cho môi trường phát triển. Email xác nhận mặc định `Email:Enabled=false`: ghi log và hiện link xác nhận trong Development; SMTP thật cấu hình local hoặc qua biến môi trường, không commit thông tin xác thực. Để test email đơn hàng, đặt `Email:Enabled=true`, `Host=smtp.gmail.com`, `Port=587`, `UseSsl=true`, `User` và `FromAddress` là tài khoản Gmail gửi thư, `Password` là App Password. Kiểm tra các email Queued cũ trước khi bật SMTP để không gửi nhầm dữ liệu demo. Khi SMTP tắt, email đơn hàng nằm trong hàng đợi; khi bật, khởi động lại web để worker chạy.

### Tài khoản test (sau khi chạy `03_seed_data.sql`)

| Email | Mật khẩu | Ghi chú |
|---|---|---|
| buyer@cloneebay.local | `Buyer@123` | dùng để test |
| buyer2@cloneebay.local | `Buyer@123` | tài khoản người mua thứ hai (có review mẫu) |

`seller@…` / `seller2@cloneebay.local` (mật khẩu `Seller@123`) chỉ là **chủ của các sản phẩm mẫu** (cột `Product.sellerId` cần một user). Trang web này không có màn hình seller/admin.

Mật khẩu trong DB là **BCrypt hash**. Tài khoản đăng ký mới có role `Buyer`, phải xác nhận email mới đăng nhập được. Mọi tài khoản đã đăng nhập đều dùng các chức năng mua hàng như nhau.

## 2. Cấu trúc solution

```
CloneEbay.sln
├─ BusinessObjects/    Models (entity), DTOs, Helpers, Constants
├─ DataAccessLayer/    AppConfig (Singleton), CloneEbayContext, BaseDAO<T>, *DAO (Singleton)
├─ Repositories/       I*Repository + *Repository  (chỉ gọi DAO)
├─ Services/           I*Service + *Service, Validation, Security (BCrypt, JWT), Email, Integration (IPaymentGateway)
├─ CloneEbay.Web/      MVC: Controllers, Views, ViewModels, Middleware, Helpers
├─ CloneEbay.Tests/    xUnit
├─ database/           6 file .sql
├─ deploy/             docker-compose, nginx, k8s, jmeter
└─ Dockerfile, Jenkinsfile, .github/workflows/ci.yml
```

**Luồng gọi (bắt buộc):** `Controller → Service → Repository → DAO → DbContext`. Controller **không** được dùng DbContext hay DAO trực tiếp.

### Quy trình thêm chức năng mới (ví dụ cấu trúc module Address)
Đối với module còn là placeholder, thực hiện các bước sau (Address đã được Thành viên 3 triển khai):

1. `DataAccessLayer/AddressDAO.cs` – thêm query cần thiết (đã có CRUD chung từ `BaseDAO<T>`).
2. `Repositories/IAddressRepository.cs` + `AddressRepository.cs` – khai báo và gọi DAO.
3. `Services/Skeleton/AddressService.cs` – viết logic + validation, trả `ServiceResult`.
4. `CloneEbay.Web/Controllers/AddressesController.cs` – thay placeholder bằng action thật, thêm ViewModel + View trong `Views/Addresses/`.
5. Thêm unit test trong `CloneEbay.Tests`.
6. Nếu thêm repository/service **mới** → đăng ký trong `CloneEbay.Web/DependencyInjection.cs`.

Quy ước: cột DB là camelCase (`userId`), property C# là PascalCase (`UserId`) – `CloneEbayContext` tự map, chỉ cần `ToTable(...)` cho entity mới. Quan hệ có navigation property thì khai báo ở `OnModelCreating`.

## 3. Những gì đã làm (Thành viên 1, 2 & 3) và cách làm

| Yêu cầu | Cách thực hiện |
|---|---|
| Đăng ký (email, password, xác nhận email) | `AuthController.Register` → `AuthService.Register`: validate, chống trùng email (không phân biệt hoa thường + unique index), hash BCrypt, sinh token ngẫu nhiên 24h, gửi mail (`SmtpEmailService`). `ConfirmEmail` so sánh token bằng `FixedTimeEquals`. Có “Resend confirmation” (không lộ email nào tồn tại). |
| Đăng nhập / đăng xuất | `AuthService.Login` (kiểm tra mật khẩu trước, rồi mới báo chưa xác nhận / bị khóa). Sinh **JWT** (HS256) lưu trong cookie **HttpOnly** `access_token`; “Remember me” = 7 ngày, ngược lại 2 giờ. Đăng xuất là **POST** + CSRF token. |
| Cập nhật thông tin cá nhân | `ProfileController`: đổi tên, upload avatar (jpg/png/webp ≤ 2 MB, tên file ngẫu nhiên), đổi mật khẩu (cần mật khẩu cũ). Token được cấp lại để tên/avatar mới hiện ngay. |
| Danh sách sản phẩm | `ProductsController.Index`: phân trang trong SQL (`Skip/Take`), lọc theo danh mục, khoảng giá, tên; sắp xếp; input được chuẩn hóa ở `ProductService` (page, pageSize ≤ 48, whitelist sort). |
| Chi tiết sản phẩm | `ProductsController.Details`: ảnh (gallery), mô tả, người bán + tên store, tồn kho, điểm trung bình, danh sách đánh giá, sản phẩm liên quan. |
| Giỏ hàng | Guest dùng `localStorage`, Buyer dùng `CartItem`; merge sau login, cập nhật số lượng, xóa, Cart Count, Add to cart → See in cart. |
| Checkout | Buy It Now độc lập với Cart; Guest hoặc Sign in (giữ product/quantity qua returnUrl); Guest chỉ mua fixed-price dưới $5,000 mỗi sản phẩm. |
| Địa chỉ | `IAddressService`, `AddressesController`: nhiều địa chỉ, primary, popup chọn địa chỉ; Guest nhập thông tin riêng. `ShippingAddressRules` dùng chung 8 quốc gia, tỉnh/phường Việt Nam, tìm kiếm không dấu, gợi ý/tra ngược ZIP và chuẩn hóa điện thoại. |
| Tạo đơn | `IOrderService.PlaceOrder(int? buyerId, PlaceOrderRequest)` → `IOrderRepository.CreatePending` → `OrderDAO.CreatePending`: transaction lưu Order/OrderItem, snapshot địa chỉ, giữ tồn kho, cập nhật cart, chống trùng theo RequestId; xác minh PurchaseType, OfferId, người thắng và giá từ DB. |
| Auction | `AuctionsController` → `BidService` → `BidRepository` → `BidDAO`; `AuctionRules` tính proxy bidding và bước giá USD, giữ kín maximum bid, ưu tiên người đặt trước khi bằng giá. `AuctionClosingWorker` chốt kết quả khi web chạy. |
| Best Offer | `OffersController` → `OfferService` → `OfferRepository` → `OfferDAO`; Seller giả lập bằng ngưỡng trong DB, 3 lượt mỗi Buyer/listing, Pending/Accepted/Declined/Withdrawn/Expired. `OfferExpiryWorker` xử lý hết hạn. |
| My eBay – Bids/Offers | `BuyingActivityController` hiển thị lịch sử của Buyer hiện tại, phân trang, trạng thái, countdown, liên kết Checkout khi đủ điều kiện. |
| Email tiếp nhận đơn | `OrderEmailOutbox` ghi cùng transaction Order; `OrderEmailWorker` gọi `IOrderEmailService` và SMTP `IEmailService` sau commit. Email cho Guest/Buyer, không phải biên nhận thanh toán. |

### Kiểm thử và tích hợp Checkout (Thành viên 3 → 4/5)

1. Test Guest/Buyer Cart, Buy It Now, Sign in, Ship to và địa chỉ mặc định. Guest chỉ mua fixed-price dưới $5,000 mỗi sản phẩm.
2. Tìm `DEMO05`. Test Fixed Price, Auction Buy It Now trước lượt bid đầu tiên, Auction Won và Accepted Best Offer. Ba nguồn đặc biệt yêu cầu Buyer đăng nhập, mỗi đơn một sản phẩm. Seller chỉ có dữ liệu seed, không có Seller Hub.
3. Trong Development, dùng **Place order (test)**: tạo Order Pending thật, giữ tồn kho, liên kết kết quả đấu giá/offer và ghi hàng đợi email. Không tạo Payment. Không bật endpoint test ở production.
4. Khi SMTP được bật, worker xử lý email Order received sau commit; kiểm tra bảng OrderEmailOutbox. Không gửi lại tự động các dòng Failed hoặc Sending bị treo vì SMTP có thể đã nhận thư.
5. Thành viên 4 dùng Order ID đã tạo để thanh toán, không tạo đơn hoặc trừ kho lần nữa. Thành viên 5 tích hợp coupon trước khi chốt giá và notification đúng sự kiện. Xem [docs/TASKS.md](docs/TASKS.md) và [docs/MEMBER3_FINAL_HANDOFF.md](docs/MEMBER3_FINAL_HANDOFF.md).
6. Chạy `dotnet build CloneEbay.sln -c Release` và `dotnet test CloneEbay.sln -c Release`. Unit test không thay thế kiểm thử DB/transaction và E2E; ghi kết quả thực tế trước khi mở PR.

**Giao diện:** header / footer (layout chung) và trang chủ được dựng theo bố cục trang chủ eBay: thanh tiện ích, ô tìm kiếm bo tròn có chọn danh mục, thanh danh mục, banner carousel (có nút tạm dừng), các ô danh mục (ảnh lấy từ sản phẩm mới nhất của danh mục), banner Money Back Guarantee, băng chuyền *Today's Deals* kèm nút tim (lưu trên trình duyệt), *Trending*, footer 5 cột. Logo là chữ màu tự dựng, ảnh banner lấy từ `picsum.photos`; muốn đổi logo/ảnh thì sửa `Views/Shared/_Layout.cshtml` và `Views/Home/Index.cshtml`.

**Định dạng cột `Product.images`:** một chuỗi, hoặc JSON array `["url1","url2"]`, hoặc các url ngăn cách bởi `;`. Chỉ nhận `http(s)` và đường dẫn tương đối (`javascript:`, `data:` bị loại).

### Yêu cầu phi chức năng của Buyer (nền tảng chung)

* **Bảo mật:** hash BCrypt (work factor 11); **JWT** trong cookie HttpOnly, `ClockSkew = 0`; **CSRF** – `AutoValidateAntiforgeryToken` cho mọi POST; **SSL** – `UseHttpsRedirection` + HSTS (production); security headers (`X-Frame-Options`, `nosniff`…).
* **< 1 giây** cho tìm kiếm / chi tiết: `AsNoTracking` + chiếu thẳng sang DTO, phân trang ở SQL, index (`02_buyer_extensions.sql`), cache danh mục 5 phút. Không dùng response cache vì layout hiển thị tên user. *Cải tiến sau:* Full-Text Search cho ô tìm tên (hiện dùng `LIKE '%…%'`).
* **Responsive / mobile:** Bootstrap grid, nút và ô nhập cao ≥ 44px trên màn hình nhỏ.
* **Mở rộng nhiều user:** web stateless (JWT), `ConnectionStrings__DefaultConnection` / `Jwt__Key` lấy từ biến môi trường, khóa Data Protection chia sẻ (`DataProtection:KeysPath`), rate limiting (300 request/phút/IP, 10/phút/IP cho login/register → 429), `/health`, Docker + Nginx + K8s trong `deploy/`.
* **Gỡ lỗi:** Serilog ra console + file `logs/cloneebay-.log` (xoay theo ngày). Mỗi request có **correlation id** (`X-Correlation-Id`, hiện ở footer & trang lỗi) gắn vào mọi dòng log. Lỗi 4xx (client) ghi `Warning`, lỗi 5xx (server) ghi `Error` kèm exception; trang lỗi hiện rõ “client” hay “server”.

## 4. Docker (tùy chọn)

```bash
cd deploy && cp .env.example .env && docker compose up --build
# http://localhost:8088   (2 bản web chạy sau Nginx)
```

## 5. Quy trình Git (Thành viên 1 tạo repo)

Các lệnh khởi tạo dưới đây chỉ dành cho người tạo repo mới, không chạy lại trên repo chung đã clone.

```bash
git init && git add . && git commit -m "Initial skeleton"
gh repo create <org>/CloneEbay --private --source=. --push      # hoặc tạo repo trên github.com rồi git remote add origin ...
git checkout -b develop && git push -u origin develop
```
* Nhánh: `main` (ổn định) ← `develop` ← `feature/<tên>-<chức-năng>`; mọi thay đổi qua **Pull Request** (có template), CI (`.github/workflows/ci.yml`) phải xanh.
* Không commit `appsettings.Production.json`, `.env`, connection string cá nhân, mật khẩu, khóa JWT.
* Thành viên làm trên repo đã clone: tạo nhánh `feature/<tên>-<chức-năng>`, commit file thuộc phạm vi mình, cập nhật từ `origin/develop`, push nhánh feature và mở PR vào `develop`. Không force push, không push thẳng main/develop.

## 6. Giới hạn đã biết

* JWT là stateless: tài khoản bị khóa (`User.isLocked`) chỉ bị chặn lúc đăng nhập; token đang dùng vẫn sống đến khi hết hạn.
* Ảnh upload lưu trong `wwwroot/uploads` – nhiều replica cần storage dùng chung (S3/Azure Blob/volume).
* Ảnh sản phẩm mẫu lấy từ `picsum.photos` (cần internet); lỗi thì hiện ảnh `no-image.svg`.

* Hỗ trợ Fixed Price, Auction (kèm tùy chọn Buy It Now) và Best Offer. Best Offer là tùy chọn thương lượng trên Fixed Price trong đồ án. Seller thresholds và thời hạn demo là giả lập; chưa hỗ trợ Seller UI, counteroffer, bid retraction, autopay hoặc extended bidding. Accepted offer không giữ kho trước PlaceOrder; phiên đã thắng chỉ dành cho Winner.
* Địa chỉ: tám quốc gia; ZIP quốc tế kiểm tra định dạng, không tra cứu số nhà/đường hoặc xác minh khả năng giao hàng. Địa chỉ cũ không được tự động chuyển đổi. Dữ liệu Việt Nam phải import đầy đủ trước khi dùng.
* Email xác nhận chỉ là Order received (Pending). SMTP chấp nhận thư không bảo đảm vào inbox. Không tự retry Failed/Sending; kiểm tra thủ công để hạn chế email trùng. Không gửi email cho đơn lịch sử.
* Payment/Coupon chưa tích hợp. Pending order giữ tồn kho và tiêu thụ quyền mua đặc biệt; chưa có hết hạn, hoàn kho tự động hoặc khôi phục quyền mua khi hủy. Guest chưa có luồng truy cập đơn qua email/token.
* Docker/CI cần cấu hình kết nối phù hợp môi trường; connection string Windows Authentication ở local không dùng nguyên xi trong Linux container.

## Trang chi tiết sản phẩm & Advanced search (kiểu eBay)

Chạy thêm `database/07_product_detail_advanced_search.sql` (sau 01-06) trước khi mở site. Script này thêm cột cho `Product`/`Store`,
dữ liệu demo và sản phẩm mẫu "Crocs Adult Classic Fleece Lined Clogs". Nếu bỏ qua, trang sản phẩm sẽ lỗi `Invalid column name`.

- Chi tiết sản phẩm: `/Products/Details/{id}`; Advanced search: `/Products/Advanced`; tìm theo số item: `/Products/Item?number=`; tìm cửa hàng: `/Products/Stores`.
- Giá hiển thị thêm VND với tỉ giá cố định `CurrencyHelper.UsdToVnd = 26078`.
- Số liệu sold/watchers/feedback/đánh giá seller là dữ liệu seed (demo), không phải thống kê thật. Coupon chỉ hiển thị, chưa tích hợp thanh toán.
