# Phân công & checklist – Nhóm 1: Người mua (Buyer)

Ký hiệu: ✅ đã làm · 🟡 khung (placeholder + interface, chưa có logic)

### Thành viên 1 – Auth & Profile  ✅
- [x] Đăng ký tài khoản (email, password, xác nhận email)
- [x] Đăng nhập / đăng xuất, cập nhật thông tin cá nhân
- [ ] Tạo repository trên GitHub (xem README mục 5; đã có `.gitignore`, CI, PR template)
- [ ] Thay SMTP thật khi demo, đổi `Jwt:Key`

### Thành viên 2 (Thục Anh) – Sản phẩm  ✅
- [x] Danh sách sản phẩm (phân trang, lọc danh mục / giá / tên, sắp xếp)
- [x] Chi tiết sản phẩm (ảnh, mô tả, người bán, đánh giá…)
- [ ] (gợi ý) Full-Text Search; chạy JMeter để chứng minh < 1 s

### Thành viên 3 (Thúy) – Giỏ hàng, đặt hàng, địa chỉ  ✅
- [x] Thêm vào giỏ hàng: local (localStorage) + server (`ICartService`, bảng `CartItem`); merge khi login, cập nhật số lượng, xóa, Cart Count, Add to cart → See in cart.
- [x] Thực hiện đặt hàng – tạo Order + OrderItem (`IOrderService.PlaceOrder`, `CheckoutController`): Buy It Now, Guest checkout (< $5,000 mỗi sản phẩm fixed-price), Sign in to check out, Pending order, transaction, snapshot giá và địa chỉ, giữ tồn kho, chống tạo đơn trùng theo RequestId.
- [x] Chọn địa chỉ giao hàng, nhiều địa chỉ, chọn mặc định (`IAddressService`, `AddressesController`, form popup); Guest nhập địa chỉ trực tiếp, Buyer dùng sổ địa chỉ.

**Database:** chạy `database/04_thuy_checkout.sql` sau 01–03. Nếu đã có DB chỉ chạy 04.

**Điểm tích hợp:** hiện có nút `Place order (test)` chỉ trong Development, tạo đơn Pending thật và giữ tồn kho, không tạo Payment. Chưa hỗ trợ đấu giá. Xem bàn giao bên dưới.

### Thành viên 4 – Thanh toán, lịch sử, hoàn trả  ✅
- [x] Thanh toán giả lập PayPal / COD (`IPaymentService` + `IPaymentGateway` trong `Services/Integration`, ghi transaction id, nối nút `Confirm and pay` trên Checkout, bỏ nút test)
- [x] Xem lịch sử đơn hàng: trạng thái, chi tiết từng đơn (`OrdersController`, đọc giá snapshot `OrderItem.UnitPrice` và địa chỉ snapshot `Order.AddressId`, hỗ trợ hủy đơn `Pending` hoàn kho 1 lần trong transaction)
- [x] Gửi yêu cầu hoàn trả đơn hàng (`IReturnRequestService`, `ReturnsController`, chỉ cho phép đơn `Delivered` và chống gửi trùng)

### Thành viên 5 – Review, Coupon, Thông báo, phi chức năng  🟡
- [ ] Gửi đánh giá sản phẩm (sao + bình luận) – chỉ sau khi đơn đã giao (`IReviewService`)
- [ ] Sử dụng mã giảm giá (`ICouponService`; kiểm tra ngày, `maxUsage` / `usedCount`)
- [ ] Xem thông báo hệ thống: đơn hàng, khuyến mãi, phản hồi (`INotificationService`)
- [ ] Rà soát bảo mật (cookie `Secure`, CSP, kiểm tra input), responsive trên mobile, kiểm thử tải (JMeter), CI/CD, Nginx, K8s (`deploy/`)

### Contract chung

- `IOrderService.PlaceOrder(int? buyerId, PlaceOrderRequest request)` là overload chính: `RequestId`, `Direct`, `AddressId`, `GuestEmail`, `GuestAddress`, `Items` (ProductId, Quantity, UnitPrice để đối chiếu giá). BuyerId lấy từ danh tính đăng nhập phía server; Guest là null. Không tin tổng tiền/giá từ browser.
- `OrderDAO.CreatePending` lưu `OrderTable`, `OrderItem`, snapshot `Address` (UserId null), giữ kho và xóa cart đã mua trong một transaction. Buy It Now không sửa giỏ hàng. Guest cart xóa phía client sau khi server xác nhận.
- `Order.Status = "Pending"`, `DiscountAmount = 0`, chưa tạo Payment, chưa gửi thông báo. Overload cũ `PlaceOrder(int buyerId, int addressId, string? couponCode)` chỉ mua server cart và từ chối coupon chưa tích hợp; không gọi thêm overload này khi đã tạo order.
- RequestId ổn định cho retry trong cùng trang checkout; refresh tạo request mới. Cần giữ cùng Order ID khi retry payment, không dùng retry để tạo đơn mới.

### Thành viên 4 – Payment / Order History / Return

- Nối Confirm and pay với luồng checkout thật; bỏ nút test và không mở endpoint test Development ra production. Dùng Order ID đã tạo, gọi `IPaymentService` / `IPaymentGateway` giả lập PayPal/COD và lưu transaction id; không tạo Order/OrderItem hoặc trừ tồn kho lần thứ hai.
- Xác minh quyền sở hữu đơn trước khi thanh toán hoặc xem chi tiết; thống nhất trạng thái PayPal thành công/thất bại và COD (chưa thu tiền) với nhóm. Không đánh dấu Paid khi chưa thanh toán.
- Cần xử lý đơn Pending hủy/thất bại/hết hạn và hoàn kho đúng một lần trong transaction; thống nhất chính sách khôi phục cart nếu cần. Chưa có cơ chế tự động này.
- Hoàn thiện `IOrderService.GetOrderHistory`, `GetOrderDetail`, `OrdersController`, `ReturnsController`; giữ nguyên logic PlaceOrder của Thúy. Đọc giá `OrderItem.UnitPrice` và địa chỉ snapshot qua `Order.AddressId` thay vì giá hiện tại hay địa chỉ mặc định.
- Guest có BuyerId null, GuestEmail lưu trong đơn; không xuất hiện trong Purchase History của tài khoản. Nếu làm truy cập đơn Guest, cần token ngẫu nhiên/kiểm tra quyền an toàn; không dùng email hoặc Order ID đơn lẻ để cấp quyền.

### Thành viên 5 – Coupon / Notification / Review

- Tích hợp UI `Add a coupon code` và `ICouponService` vào checkout. Kiểm tra mã, thời hạn, maxUsage/usedCount và điều kiện áp dụng phía server. Phối hợp Thúy mở rộng request/service/DAO để lưu `CouponCode`, `DiscountAmount`, `TotalPrice` sau giảm giá và cập nhật lượt dùng trong transaction nhất quán; xử lý hoàn lượt nếu hủy theo chính sách nhóm. Không chỉ trừ tiền bằng JS và không cập nhật giá sau khi đã thanh toán.
- Đồng bộ tổng tiền hiển thị Order Summary với số tiền lưu Order và chuyển sang PaymentService; phối hợp thành viên 4 trước khi bật Confirm and pay.
- Thông báo theo sự kiện đã commit (đơn tạo, thanh toán, trạng thái, khuyến mãi, phản hồi), tránh gửi trùng khi retry. Guest chưa có email xác nhận đơn thực tế.
- Review chỉ cho Buyer đủ điều kiện đơn đã giao; xác minh quyền sở hữu và sản phẩm trong OrderItem; không làm lại module Cart/Address/PlaceOrder.

Chi tiết kỹ thuật: [MEMBER3_PLACE_ORDER.md](MEMBER3_PLACE_ORDER.md), [MEMBER3_CHECKOUT_ADDRESS.md](MEMBER3_CHECKOUT_ADDRESS.md), [MEMBER3_CART_PHASE1.md](MEMBER3_CART_PHASE1.md) (nếu đã copy các tài liệu tương ứng).

## Yêu cầu phi chức năng – đã có sẵn nền tảng

| Yêu cầu | Có sẵn |
|---|---|
| Hash password, JWT, CSRF, SSL | BCrypt, JWT cookie HttpOnly, anti-forgery toàn cục, HTTPS redirect + HSTS |
| Tìm kiếm / chi tiết < 1 s | Query tối ưu + index + cache danh mục (cần đo bằng JMeter) |
| Responsive / mobile | Bootstrap, nút lớn trên màn hình nhỏ |
| Mở rộng nhiều user | Web stateless, rate limiting, Nginx + 2 replica, K8s (`deploy/`) |
| Gỡ lỗi qua log, phân biệt client/server | Serilog + correlation id, trang lỗi 4xx / 5xx |
| CI/CD, Zero downtime | `.github/workflows/ci.yml`, `Jenkinsfile`, `deploy/k8s/cloneebay.yaml` |
