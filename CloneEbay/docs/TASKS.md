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

### Thành viên 3 (Thúy) – Giỏ hàng, đặt hàng, địa chỉ  🟡
- [ ] Thêm vào giỏ hàng: local (localStorage) + server (`ICartService`, bảng `CartItem`). Nút “Add to cart” ở trang chi tiết đã POST sẵn tới `CartController.Add`
- [ ] Thực hiện đặt hàng – tạo Order + OrderItem (`IOrderService.PlaceOrder`, `CheckoutController`)
- [ ] Chọn địa chỉ giao hàng, nhiều địa chỉ, chọn mặc định (`IAddressService`, `AddressesController`, form popup)

### Thành viên 4 – Thanh toán, lịch sử, hoàn trả  🟡
- [ ] Thanh toán giả lập PayPal / COD (`IPaymentService` + `IPaymentGateway` trong `Services/Integration`, ghi transaction id)
- [ ] Xem lịch sử đơn hàng: trạng thái, chi tiết từng đơn (`OrdersController`)
- [ ] Gửi yêu cầu hoàn trả đơn hàng (`IReturnRequestService`, `ReturnsController`)

### Thành viên 5 – Review, Coupon, Thông báo, phi chức năng  🟡
- [ ] Gửi đánh giá sản phẩm (sao + bình luận) – chỉ sau khi đơn đã giao (`IReviewService`)
- [ ] Sử dụng mã giảm giá (`ICouponService`; kiểm tra ngày, `maxUsage` / `usedCount`)
- [ ] Xem thông báo hệ thống: đơn hàng, khuyến mãi, phản hồi (`INotificationService`)
- [ ] Rà soát bảo mật (cookie `Secure`, CSP, kiểm tra input), responsive trên mobile, kiểm thử tải (JMeter), CI/CD, Nginx, K8s (`deploy/`)

## Yêu cầu phi chức năng – đã có sẵn nền tảng

| Yêu cầu | Có sẵn |
|---|---|
| Hash password, JWT, CSRF, SSL | BCrypt, JWT cookie HttpOnly, anti-forgery toàn cục, HTTPS redirect + HSTS |
| Tìm kiếm / chi tiết < 1 s | Query tối ưu + index + cache danh mục (cần đo bằng JMeter) |
| Responsive / mobile | Bootstrap, nút lớn trên màn hình nhỏ |
| Mở rộng nhiều user | Web stateless, rate limiting, Nginx + 2 replica, K8s (`deploy/`) |
| Gỡ lỗi qua log, phân biệt client/server | Serilog + correlation id, trang lỗi 4xx / 5xx |
| CI/CD, Zero downtime | `.github/workflows/ci.yml`, `Jenkinsfile`, `deploy/k8s/cloneebay.yaml` |
