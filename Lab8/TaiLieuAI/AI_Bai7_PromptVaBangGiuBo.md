# PHẦN DÙNG AI (BÀI 7) — PROMPT SINH CA TEST VÀ BẢNG CHỌN LỌC GIỮ / BỎ

Đề Lab 8 Phần B yêu cầu: *"Ghi lại phần dùng AI (Bài 7): prompt sinh ca test và bảng chọn lọc giữ/bỏ."*
Nguồn gốc: `Lab7/TaiLieuAI/PhanA_PromptVaDanhSachAI.md`, `Lab7/TaiLieuAI/PhanB_BangGiuBoSua.md`; ảnh hội thoại ChatGPT nằm ở `Lab7/screenshots/minhchung/A01a_*.png` đến `A01e_*.png`.
Phần mới ở Lab 8 là cột **"Thành ca nào ở Lab 8"**. Lab 7 mới dừng ở mức thẩm định 11 ca SỬA; Lab 8 đã viết code thật cho phần lớn số đó.

## 1. Prompt gửi ChatGPT (nguyên văn, Bài 7)

```text
VAI TRÒ: Bạn là Senior QA Automation Engineer dùng NUnit và Selenium C#.
NGỮ CẢNH: Project FirstTests chạy .NET 10, NUnit 4, Selenium WebDriver 4, Page Object Model gồm BasePage, LoginPage, InventoryPage, CheckoutPage; dữ liệu đưa vào checkout_cases.json. Website cần kiểm thử là https://www.saucedemo.com/. Checkout gồm giỏ hàng, nhập First Name, Last Name, Zip/Postal Code, trang overview và Finish.
YÊU CẦU: Đề xuất tối thiểu 12 test case gồm ca thường, ca lỗi và ca biên. Không giả định hành vi trang là đã được kiểm chứng. Mỗi ca có ID, bước, dữ liệu, expected, và điều cần xác minh; nếu bạn đề xuất chức năng ngoài checkout hiện có hãy ghi rõ giả thuyết.
ĐỊNH DẠNG: Xuất bảng Markdown với các cột ID | Kịch bản | Dữ liệu | Expected đề xuất | Điều cần kiểm chứng. Không sinh code ở phần này.
```

Bốn thành phần: **vai trò** · **ngữ cảnh framework** · **yêu cầu rõ** · **định dạng đầu ra**.
ChatGPT trả về **20 ca** (C01–C20): 6 ca thường, 8 ca lỗi, 6 ca biên. Bảng đầy đủ xem file nguồn Lab 7.

## 2. Bảng chọn lọc GIỮ / SỬA / BỎ và kết quả ở Lab 8

| ID | Ca AI đề xuất (tóm tắt) | Quyết định (Bài 7) | Lý do | Thành ca nào ở Lab 8 |
|---|---|---|---|---|
| C01 | Thanh toán hợp lệ 1 sản phẩm | **GIỮ** | Luồng thuận, đã chạy Passed | `ThanhToan_01_CaThuong_HopLe` |
| C02 | 2 sản phẩm, Overview đúng tổng | SỬA | Expected phải có công thức cụ thể | `ThanhToan_TongKet_TongTienBangTamTinhCongThue` |
| C03 | Xóa sản phẩm khỏi giỏ | SỬA | Cần CartPage; "số lượng cập nhật" → badge biến mất | `GioHang_XoaSanPham_GioTrongVaMatSoLuong` (đã thêm `CartPage`) |
| C04 | Checkout với giỏ rỗng bị chặn | **BỎ** | Quy tắc do AI tự đặt, trang không mô tả | — |
| C05 | Để trống First Name | SỬA | Phải ghi đúng chuỗi lỗi | `ThanhToan_02_CaLoi_DeTrongTen` |
| C06 | Để trống Last Name | **GIỮ** | Expected = "Error: Last Name is required" | `ThanhToan_03_CaLoi_DeTrongHo` |
| C07 | Để trống Postal Code | **GIỮ** | Expected = "Error: Postal Code is required" | `ThanhToan_04_CaLoi_DeTrongMaBuuChinh` |
| C08 | Để trống cả 3 ô | **GIỮ** | Chỉ hiện lỗi First Name | Gộp vào ca 02 (cùng thông báo, giữ bộ test gọn 20 ca) |
| C09 | First Name chỉ có khoảng trắng | SỬA | Chưa xác nhận trang có cắt khoảng trắng | Chưa triển khai (chưa kiểm chứng thủ công) |
| C10 | Last Name chỉ có khoảng trắng | SỬA | Như C09 | Chưa triển khai |
| C11 | Postal Code chỉ có khoảng trắng | SỬA | Như C09 | Chưa triển khai |
| C12 | Tên tiếng Việt có dấu | **GIỮ** | Đã chạy Passed | `ThanhToan_05_CaBien_TiengVietVaKyTuDacBiet` |
| C13 | Tên có ký tự đặc biệt | SỬA | Expected có nhánh "hoặc" → sửa thành "hoàn tất" | Gộp vào ca 05 |
| C14 | Tên 256 ký tự | SỬA | Chưa biết giới hạn độ dài | Chưa triển khai |
| C15 | Postal Code "00123" giữ số 0 | **BỎ** | Overview/Complete không hiển thị lại Postal Code → không có gì để Assert | — |
| C16 | Postal Code chữ + số | **BỎ** | Trùng ca biên đã có; Expected chỉ là "nếu hệ thống hỗ trợ" | — |
| C17 | Cancel trước Overview | SỬA | Chưa có phương thức Cancel; phải quan sát trang đích thật | `ThanhToan_HuyOBuocThongTin_QuayVeGioHangGiuSanPham` (đã thêm `HuyVeGioHang()`) |
| C18 | Cancel ở Overview | SỬA | Như C17 | Chưa triển khai (giữ tổng 20 ca) |
| C19 | Đối chiếu tiền ở Overview | SỬA | Total = Item total + Tax, đọc số từ trang, không đặt cứng thuế | `ThanhToan_TongKet_TongTienBangTamTinhCongThue` |
| C20 | Tải lại trang hoàn tất không tạo đơn mới | **BỎ** | Không có màn hình liệt kê đơn để so sánh | — |

**Tổng hợp Bài 7:** GIỮ 5 · SỬA 11 · BỎ 4.
**Ở Lab 8:** 9 ca AI đã thành ca test chạy thật hoặc được gộp vào ca khác: C01, C02/C19, C03, C05/C08, C06, C07, C12/C13, C17. Còn 6 ca SỬA chưa triển khai (C09–C11, C14, C18) vì cần chạy thử thủ công trước để biết Expected thật, **không** viết Assert theo phỏng đoán của AI. 4 ca BỎ giữ nguyên lý do.

## 3. Các ca Lab 8 không đến từ AI

Đăng nhập (5 ca + đăng xuất), hiển thị và sắp xếp sản phẩm (4 ca), thêm vào giỏ (2 ca) kế thừa từ bài làm Lab 2–6. AI không sinh các ca này, nên không đưa vào bảng trên.
