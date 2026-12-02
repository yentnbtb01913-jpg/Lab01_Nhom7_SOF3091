# TIÊU CHÍ Y2 – ASSIGNMENT (ASM02)

**Tên:** Tự động hóa luồng với Selenium  
**Trọng số:** 8%  
**Nguồn:** `ASM02_TB01913/DeBai.pdf` — Y2 (Bài 2).

## Nguyên văn đề

```text
Y2: Tự động hóa luồng với Selenium (Bài 2)
  ● Tự động hóa luồng đăng nhập: nhập tài khoản, mật khẩu, bấm đăng nhập, xác nhận vào được trang sản phẩm.
  ● Dùng locator ổn định (id / data-test), tránh XPath dài dễ vỡ.
  ● Nâng cao: bổ sung một luồng thứ hai (thêm sản phẩm vào giỏ và mở giỏ hàng).
```

## Bài làm và trạng thái

- [x] **Y2.1:** Y2_DangNhapTests: đăng nhập hợp lệ vào inventory.html, tiêu đề Products; tài khoản bị khóa hiện đúng thông báo.
- [x] **Y2.2:** Locator: id user-name / password / login-button / add-to-cart-sauce-labs-backpack; data-test title / error / shopping-cart-badge / shopping-cart-link / inventory-item-name. Không dùng XPath.
- [x] **Y2.3:** Y2_GioHangTests: thêm Backpack, giỏ hiện 1, mở giỏ có đúng Sauce Labs Backpack.
- [x] **Y2.4:** Chạy thật trên máy 02/12/2026: 2 lượt, mỗi lượt 4/4 Passed (TestReport.html, TestReport1.html; 8 ảnh trong screenshots/).
- [x] **Y2.5:** PR #20 và PR #21 (feat/y2-luong-dang-nhap-gio-hang) đã merge vào master. (PR #20 chỉ chứa việc xóa file Y1 cũ do lệnh git add chạy sai thư mục; PR #21 bổ sung phần còn lại.)

## Tệp liên quan / minh chứng

- `SauceDemoTests/Tests/Y2_DangNhapTests.cs`
- `SauceDemoTests/Tests/Y2_GioHangTests.cs`
- `SauceDemoTests/Core/BaseTest.cs`

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
