# TIÊU CHÍ PHẦN B – LAB 8

**Tên:** Bộ ca kiểm thử & báo cáo  
**Trọng số:** 20%  
**Nguồn:** `Lab8/DeBai.pdf` — mục 2, Phần B.

## Nguyên văn đề

```text
Phần B — Bộ ca kiểm thử & báo cáo (20%)
  ● Hiện thực 15–20 ca kiểm thử chất lượng cho website đã chọn (saucedemo hoặc một trang công khai cho phép kiểm thử).
  ● Chạy 3 lần liên tiếp đều xanh — test phải ổn định, không chập chờn.
  ● Có logging và báo cáo kết quả; nộp ảnh chụp báo cáo.
  ● Ghi lại phần dùng AI (Bài 7): prompt sinh ca test và bảng chọn lọc giữ/bỏ.
```

## Bài làm và trạng thái

- [x] **B1:** 20 ca: Login 6 · Inventory 4 · Cart 3 · Checkout 7; Assert đúng chuỗi/thứ tự/công thức, không chỉ đếm.
- [ ] **B2:** 3 lượt chạy liên tiếp 20/20 Passed: TestReport, TestReport1, TestReport2 (chờ chạy).
- [x] **B3:** Log [INFO]/[ERROR] có thời gian → TestReport/NhatKy_*.log; báo cáo HTML/XLSX/PDF tự xuất.
- [ ] **B4:** Ảnh chụp báo cáo B01–B03 (chờ chụp).
- [x] **B5:** Prompt Bài 7 + bảng GIỮ/SỬA/BỎ + cột ca Lab 8: TaiLieuAI/AI_Bai7_PromptVaBangGiuBo.md.

## Tệp liên quan / minh chứng

- `FirstTests/Tests/`
- `TestReport/`
- `TaiLieuAI/AI_Bai7_PromptVaBangGiuBo.md`
- `screenshots/minhchung/B01..B04`

**Chú ý:** `[x]` = đã có trong mã/tài liệu; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
