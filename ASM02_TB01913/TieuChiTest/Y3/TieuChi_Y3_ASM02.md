# TIÊU CHÍ Y3 – ASSIGNMENT (ASM02)

**Tên:** Xử lý tình huống thực tế & chờ tường minh  
**Trọng số:** 10%  
**Nguồn:** `ASM02_TB01913/DeBai.pdf` — Y3 (Bài 3).

## Nguyên văn đề

```text
Y3: Xử lý tình huống thực tế & chờ tường minh (Bài 3)
  ● Thay MỌI Thread.Sleep bằng chờ tường minh (WebDriverWait). Cả dự án KHÔNG được còn Thread.Sleep.
  ● Xử lý ít nhất một tình huống thực tế: phần tử tải chậm, thông báo lỗi xuất hiện có độ trễ, hoặc trang chuyển bước.
  ● Nâng cao: chứng minh test ổn định — chạy 3 lần liên tiếp đều xanh (đính kèm ảnh).
```

## Bài làm và trạng thái

- [x] **Y3.1:** Core/ChoTuongMinh.cs – HienThi / Click / Nhap / Chu / UrlChua đều dùng WebDriverWait (bỏ qua NoSuchElement, StaleElement); BaseTest tạo sẵn `cho` cho mọi test.
- [x] **Y3.2:** Y2_DangNhapTests, Y2_GioHangTests chuyển sang dùng `cho`, không còn FindElement trực tiếp.
- [x] **Y3.3:** Tình huống tải chậm: TaiKhoanTaiCham_ChoDenKhiVaoTrangSanPham (performance_glitch_user, chờ tối đa 20 giây, in số giây đã chờ).
- [x] **Y3.4:** Thông báo lỗi xuất hiện sau khi bấm: SaiMatKhau_ThongBaoLoiXuatHienSauKhiBam.
- [x] **Y3.5:** Trang chuyển bước: ThanhToan_ChuyenQuaTungBuoc_DenTrangHoanTat (step-one → step-two → complete).
- [x] **Y3.6:** Phần tử tải động trên cùng trang: PhanTuTaiDong_ChoDenKhiHienKetQua (Dynamic Loading, the-internet.herokuapp.com) – chờ tường minh tới khi #finish hiện "Hello World!".
- [x] **Y3.6b:** Ca [Explicit] MinhChung_KhongCho_PhanTuTaiDong_Rot: đọc kết quả ngay, không chờ → rớt NoSuchElementException (minh chứng "trước khi sửa").

**Ghi chú phát hiện khi chạy thật (03/12/2026):** bản đầu, ca minh chứng dùng performance_glitch_user và đọc tiêu đề ngay sau khi bấm Login mà không chờ – nhưng ca này lại **Passed**. Nguyên nhân: bấm Login làm trình duyệt **chuyển trang**, và Selenium tự đợi trang mới tải xong (pageLoadStrategy=normal) rồi mới trả lệnh Click về, nên khi đọc tiêu đề thì trang đã có sẵn. Vì vậy tài khoản chậm không chứng minh được lỗi thiếu chờ. Đã đổi minh chứng sang Dynamic Loading – nơi phần tử được JavaScript tạo trễ trên **cùng một trang** (không chuyển trang), nên không chờ thì chắc chắn rớt.
- [x] **Y3.7:** `Get-ChildItem .\ASM02_TB01913 -Recurse -Filter *.cs | Select-String "Thread.Sleep"`: 0 kết quả (02/12/2026).
- [x] **Y3.8:** 3 lượt liên tiếp 02/12/2026 đều 7/7 Passed: TestReport2 (23:29), TestReport3 (23:30), TestReport4 (23:42); TaiKhoanTaiCham chờ thật khoảng 7–8 giây.

## Tệp liên quan / minh chứng

- `SauceDemoTests/Core/ChoTuongMinh.cs`
- `SauceDemoTests/Core/BaseTest.cs`
- `SauceDemoTests/Tests/Y3_TinhHuongThucTeTests.cs`
- `TestReport/` (3 lượt chạy liên tiếp)

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
