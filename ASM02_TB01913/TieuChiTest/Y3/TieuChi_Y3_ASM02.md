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
- [x] **Y3.6:** Ca [Explicit] MinhChung_KhongCho_TaiKhoanTaiCham_Rot cho thấy lỗi khi không chờ.
- [ ] **Y3.7:** Select-String "Thread.Sleep" toàn ASM02_TB01913: 0 kết quả (chờ chụp).
- [ ] **Y3.8:** Chạy 3 lần liên tiếp đều xanh (chờ chạy).

## Tệp liên quan / minh chứng

- `SauceDemoTests/Core/ChoTuongMinh.cs`
- `SauceDemoTests/Core/BaseTest.cs`
- `SauceDemoTests/Tests/Y3_TinhHuongThucTeTests.cs`
- `TestReport/` (3 lượt chạy liên tiếp)

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
