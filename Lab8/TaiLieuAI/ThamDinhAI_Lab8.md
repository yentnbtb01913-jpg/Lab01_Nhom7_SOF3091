# THẨM ĐỊNH AI – LAB 8 (một trang)

Nguyên tắc: AI chỉ viết **bản nháp**. Mọi lệnh, locator, Assert phải được người học chạy và đối chiếu với trang thật trước khi commit.
Đề hướng dẫn kiểm 3 điểm: **có bịa tính năng không · lệnh có đúng không · giọng có phóng đại không**.

## 1. Đã nhờ AI những việc gì

| # | Việc | AI | Người học kiểm bằng cách |
|---|---|---|---|
| 1 | Sinh bộ ca test checkout (Bài 7) | ChatGPT | Bảng GIỮ/SỬA/BỎ – file `AI_Bai7_PromptVaBangGiuBo.md` |
| 2 | Viết README nháp cho framework (file `README.md.docx` đi kèm source Bài 8) | AI | Đọc từng lệnh, đối chiếu với cấu trúc repo thật |
| 3 | Viết code khung Lab 8 (Page Object, 20 ca, workflow CI) | Claude | `dotnet build`, chạy 3 lần, CI, grep `Thread.Sleep` / `By` trong Tests |

## 2. Bắt được AI sai ở đâu

| # | Chỗ AI viết | Sai gì (điểm nào trong 3 điểm) | Phát hiện bằng cách | Đã sửa |
|---|---|---|---|---|
| 1 | README nháp: `git clone <link-repo>` rồi `cd FirstTests` | **Lệnh sai**: sau khi clone, thư mục có tên theo repo (`Lab01_Nhom7_SOF3091`), framework nằm trong `Lab8/`. Linux (máy CI) còn phân biệt hoa/thường, nên `FirstTests` khác `firsttests` | Tự làm theo hướng dẫn trên thư mục trống | README Lab 8: `cd Lab01_Nhom7_SOF3091/Lab8` |
| 2 | README nháp: `dotnet restore`, `dotnet test` không chỉ định file | **Lệnh thiếu**: thư mục `Lab8/` có cả `.slnx` lẫn `FirstTests/`, nên phải chỉ rõ `Lab8.slnx` cho chắc | Đối chiếu cấu trúc repo | `dotnet test Lab8.slnx` |
| 3 | README nháp: "mỗi lần push / pull request, GitHub Actions tự chạy" + workflow mẫu chỉ có `branches: [main]` | **Phóng đại / sai với repo này**: repo dùng nhánh `master`. Workflow mẫu sẽ **không bao giờ chạy** | `git branch -a` → `master` | Workflow khai báo `[master, main]` |
| 4 | README nháp: cây thư mục đặt `.github/workflows/tests.yml` bên trong `FirstTests/` | **Sai vị trí**: GitHub chỉ đọc workflow ở gốc repo | Tài liệu GitHub Actions + repo có nhiều Lab | Đặt ở `.github/workflows/` gốc repo, `working-directory: Lab8` |
| 5 | README nháp: dòng huy hiệu là ảnh rỗng 0×0; mục "Ảnh minh họa" để trống | **Bịa có**: tiêu đề có nhưng nội dung không có | Mở file, ảnh 70 byte | Badge trỏ đúng URL workflow; ảnh lấy từ `screenshots/minhchung/` |
| 6 | README nháp: "Đa trình duyệt Chrome / Firefox / Edge" | **Giọng phóng đại**: code có hỗ trợ, nhưng Edge chưa từng chạy thật | Lịch sử Lab 5–8: chỉ chạy Chrome (Lab 5 có Firefox) | README ghi rõ "Chrome đã chạy; Firefox/Edge chưa kiểm chứng ở Lab 8" |
| 7 | Source/README mẫu: Assert `"Checkout: Complete!"` **HOẶC** `"Thank you for your order!"` | Assert lỏng, sai nghiệp vụ (đã phát hiện từ Lab 7) | Đọc code | Chỉ chấp nhận `h2.complete-header` = giá trị trong `test_data.json` |
| 8 | Code Claude viết: nhận biết menu đã mở bằng `aria-hidden="false"` của `.bm-menu-wrap` | **Giả định chưa kiểm chứng** (AI chưa nhìn DOM thật) | *Cần kiểm*: DevTools → Ctrl+F `.bm-menu-wrap` khi mở/đóng menu | Code có điều kiện dự phòng (toạ độ link Logout); *ghi kết quả kiểm tra vào đây* |
| 9 | Code Claude viết (không build được trong môi trường của AI) | Chưa biết có lỗi biên dịch hay không | `dotnet build` trên máy | *(điền lỗi gặp khi build/chạy nếu có, hoặc "không có lỗi")* |

## 3. Checklist đã tự kiểm cho code AI viết

- [x] Tests không có `By`, không có `driver.FindElement`, không có `[SetUp]/[TearDown]`, không `new ChromeDriver()` (grep thư mục `Tests/`)
- [x] Không có `Thread.Sleep` trong toàn bộ dự án (grep)
- [x] Locator `private readonly By` nằm trong Page; Page không có Assert, không trả `IWebElement`
- [x] Dữ liệu test (tài khoản, sản phẩm, thông báo mong đợi) ở `Data/*.json`; URL/browser ở `Config/appsettings.json`
- [ ] Locator mới (`shopping_cart_badge`, `bm-menu-wrap`, `summary_*_label`, `cancel`) đã kiểm bằng DevTools Ctrl+F
- [ ] `dotnet build` không lỗi; 3 lượt chạy 20/20 Passed; CI xanh
