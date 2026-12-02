# TIÊU CHÍ Y4 – ASSIGNMENT (ASM02)

**Tên:** OOP & Page Object Model  
**Trọng số:** 12%  
**Nguồn:** `ASM02_TB01913/DeBai.pdf` — Y4 (Bài 4).

## Nguyên văn đề

```text
Y4: OOP & Page Object Model (Bài 4)
  ● Tái cấu trúc theo POM: một BasePage (hàm tìm phần tử kèm chờ) và các Page riêng (Login, Inventory, Checkout...).
  ● Locator để trong field private của mỗi Page; test KHÔNG thao tác trực tiếp với locator.
  ● Nâng cao: chứng minh lợi ích POM — mô tả một thay đổi locator chỉ cần sửa ở MỘT chỗ.
```

## Bài làm và trạng thái

- [x] **Y4.1:** Pages/BasePage.cs (abstract) giữ driver + ChoTuongMinh; hàm Tim / Bam / Nhap / LayChu / ChoUrl đều kèm chờ, phạm vi protected.
- [x] **Y4.2:** Các Page riêng: LoginPage, InventoryPage, CartPage, CheckoutPage – mọi locator là `private readonly By`.
- [x] **Y4.3:** Thư mục Tests/ không còn `By.` hay `FindElement` (đã tìm toàn bộ); test chỉ gọi hành vi Page và giữ Assert.
- [x] **Y4.4:** Method chaining: LoginPage.DangNhap → InventoryPage.ThemVaoGio → MoGioHang → CartPage.BamCheckout → CheckoutPage.HoanTat.
- [x] **Y4.5:** Chạy lại toàn bộ test sau refactor: 7/7 Passed (TestReport6, 03/12/2026 00:23).
- [x] **Y4.6:** Nâng cao – đổi locator ô Username `By.Id("user-name")` → `By.CssSelector("[data-test='username']")`: `git diff --stat` = 1 file changed, 1 insertion(+), 1 deletion(-); chạy lại 7/7 Passed (03/12/2026 00:35). Commit 1d441c6, PR #23.

## Vì sao đổi giao diện chỉ sửa một chỗ

Trước Y4, locator ô Username `By.Id("user-name")` được khai báo lặp lại trong 3 file test (Y2_DangNhapTests, Y2_GioHangTests, Y3_TinhHuongThucTeTests). Nếu trang đổi id, phải sửa cả 3 file và dễ sót.
Sau Y4, locator đó chỉ còn ở field private `oTaiKhoan` trong `Pages/LoginPage.cs`. Mọi test đăng nhập đều gọi `LoginPage.DangNhap(...)`, nên khi giao diện đổi chỉ cần sửa đúng 1 dòng.

## Tệp liên quan / minh chứng

- `SauceDemoTests/Pages/BasePage.cs`
- `SauceDemoTests/Pages/LoginPage.cs`
- `SauceDemoTests/Pages/InventoryPage.cs`
- `SauceDemoTests/Pages/CartPage.cs`
- `SauceDemoTests/Pages/CheckoutPage.cs`
- `SauceDemoTests/Tests/` (4 file test đã refactor)

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
