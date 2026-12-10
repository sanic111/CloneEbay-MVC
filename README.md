# CloneEbay – Buyer (Nhóm 1) – ASP.NET Core MVC

Phần **Người mua (Buyer)** của website mua bán kiểu eBay. Dự án chỉ gồm chức năng của người mua; các vai trò khác (Seller, Admin…) là module của nhóm khác và **không có trong dự án này**.

Kiến trúc **3 lớp**, **Repository + Singleton (DAO / AppConfig)**, **EF Core + SQL Server**, .NET 8.

> **Trạng thái:** phần của **Thành viên 1** (đăng ký / xác nhận email / đăng nhập / profile) và **Thành viên 2** (danh sách + chi tiết sản phẩm) đã viết xong. Phần của Thành viên 3, 4, 5 là **khung** để làm tiếp – xem [docs/TASKS.md](docs/TASKS.md).
> Code được viết mà **chưa chạy `dotnet build` trên máy tạo** (không có .NET SDK), nên lần đầu hãy build và báo lỗi nếu có.

## 1. Chạy dự án

Yêu cầu: Visual Studio 2022 (hoặc `dotnet` CLI) + **.NET 8 SDK**, SQL Server 2019+.

1. **Tạo database** – mở SSMS và chạy lần lượt trong thư mục `database/`:
   1. `01_CloneEbayDB.sql` – schema gốc của nhóm (giữ nguyên)
   2. `02_buyer_extensions.sql` – **bổ sung** cột/bảng buyer còn thiếu (xác nhận email, `isActive`, `CartItem`, `Notification`, index…). Chạy lại nhiều lần vẫn an toàn.
   3. `03_seed_data.sql` – tài khoản + sản phẩm mẫu
2. **Sửa connection string** trong `CloneEbay.Web/appsettings.json` (mặc định `Server=(local);Database=CloneEbayDB;uid=sa;pwd=123;...`).
3. Chạy:
   ```bash
   dotnet restore
   dotnet run --project CloneEbay.Web      # https://localhost:7180
   dotnet test                             # unit test
   ```
4. **Email xác nhận:** mặc định `Email:Enabled = false` → email chỉ ghi vào log, và ở môi trường Development trang “Almost done!” hiện luôn **link xác nhận** để test. Muốn gửi mail thật: đặt `Email:Enabled=true` + thông tin SMTP (Gmail dùng *App Password*).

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
├─ database/           3 file .sql
├─ deploy/             docker-compose, nginx, k8s, jmeter
└─ Dockerfile, Jenkinsfile, .github/workflows/ci.yml
```

**Luồng gọi (bắt buộc):** `Controller → Service → Repository → DAO → DbContext`. Controller **không** được dùng DbContext hay DAO trực tiếp.

### Thêm một chức năng mới (ví dụ “Address”)
Khung đã có sẵn model, DAO, repository, service interface (ném `NotImplementedException`) và controller placeholder. Việc cần làm:

1. `DataAccessLayer/AddressDAO.cs` – thêm query cần thiết (đã có CRUD chung từ `BaseDAO<T>`).
2. `Repositories/IAddressRepository.cs` + `AddressRepository.cs` – khai báo và gọi DAO.
3. `Services/Skeleton/AddressService.cs` – viết logic + validation, trả `ServiceResult`.
4. `CloneEbay.Web/Controllers/AddressesController.cs` – thay placeholder bằng action thật, thêm ViewModel + View trong `Views/Addresses/`.
5. Thêm unit test trong `CloneEbay.Tests`.
6. Nếu thêm repository/service **mới** → đăng ký trong `CloneEbay.Web/DependencyInjection.cs`.

Quy ước: cột DB là camelCase (`userId`), property C# là PascalCase (`UserId`) – `CloneEbayContext` tự map, chỉ cần `ToTable(...)` cho entity mới. Quan hệ có navigation property thì khai báo ở `OnModelCreating`.

## 3. Những gì đã làm (Thành viên 1 & 2) và cách làm

| Yêu cầu | Cách thực hiện |
|---|---|
| Đăng ký (email, password, xác nhận email) | `AuthController.Register` → `AuthService.Register`: validate, chống trùng email (không phân biệt hoa thường + unique index), hash BCrypt, sinh token ngẫu nhiên 24h, gửi mail (`SmtpEmailService`). `ConfirmEmail` so sánh token bằng `FixedTimeEquals`. Có “Resend confirmation” (không lộ email nào tồn tại). |
| Đăng nhập / đăng xuất | `AuthService.Login` (kiểm tra mật khẩu trước, rồi mới báo chưa xác nhận / bị khóa). Sinh **JWT** (HS256) lưu trong cookie **HttpOnly** `access_token`; “Remember me” = 7 ngày, ngược lại 2 giờ. Đăng xuất là **POST** + CSRF token. |
| Cập nhật thông tin cá nhân | `ProfileController`: đổi tên, upload avatar (jpg/png/webp ≤ 2 MB, tên file ngẫu nhiên), đổi mật khẩu (cần mật khẩu cũ). Token được cấp lại để tên/avatar mới hiện ngay. |
| Danh sách sản phẩm | `ProductsController.Index`: phân trang trong SQL (`Skip/Take`), lọc theo danh mục, khoảng giá, tên; sắp xếp; input được chuẩn hóa ở `ProductService` (page, pageSize ≤ 48, whitelist sort). |
| Chi tiết sản phẩm | `ProductsController.Details`: ảnh (gallery), mô tả, người bán + tên store, tồn kho, điểm trung bình, danh sách đánh giá, sản phẩm liên quan. |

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

```bash
git init && git add . && git commit -m "Initial skeleton"
gh repo create <org>/CloneEbay --private --source=. --push      # hoặc tạo repo trên github.com rồi git remote add origin ...
git checkout -b develop && git push -u origin develop
```
* Nhánh: `main` (ổn định) ← `develop` ← `feature/<tên>-<chức-năng>`; mọi thay đổi qua **Pull Request** (có template), CI (`.github/workflows/ci.yml`) phải xanh.
* Không commit `appsettings.Production.json`, `.env`, mật khẩu, khóa JWT.

## 6. Giới hạn đã biết

* JWT là stateless: tài khoản bị khóa (`User.isLocked`) chỉ bị chặn lúc đăng nhập; token đang dùng vẫn sống đến khi hết hạn.
* Ảnh upload lưu trong `wwwroot/uploads` – nhiều replica cần storage dùng chung (S3/Azure Blob/volume).
* Ảnh sản phẩm mẫu lấy từ `picsum.photos` (cần internet); lỗi thì hiện ảnh `no-image.svg`.
