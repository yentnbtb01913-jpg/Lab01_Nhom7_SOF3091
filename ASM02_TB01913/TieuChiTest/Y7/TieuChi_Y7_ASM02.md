# TIÊU CHÍ Y7 – ASSIGNMENT (ASM02)

**Tên:** Khai thác AI có kiểm soát  
**Trọng số:** 13%  
**Nguồn:** `ASM02_TB01913/DeBai.pdf` — Y7 (Bài 7).

## Nguyên văn đề

```text
Y7: Khai thác AI có kiểm soát (Bài 7)
  ● Dùng AI sinh bộ test case cho một tính năng; nộp prompt và bảng chọn lọc GIỮ/BỎ/SỬA kèm lý do loại ≥ 3 ca.
  ● Dùng AI sinh một Page Object / test method đúng chuẩn framework; tự chạy checklist thẩm định 6 điểm.
  ● Nâng cao (bắt buộc): ghi lại ít nhất 1 lần AI trả lời SAI (locator bịa / Assert sai nghiệp vụ / Thread.Sleep), giải thích vì sao sai và cách phát hiện.
```

## Bài làm và trạng thái

- [x] **Y7.1:** AI sinh bộ test case cho tính năng Sắp xếp sản phẩm: prompt + câu trả lời nguyên văn (16 ca) – `TaiLieuAI/Y7_PromptVaBangChonLoc.md`.
- [x] **Y7.2:** Bảng GIỮ 4 / SỬA 5 / BỎ 7, có lý do cho từng ca bị loại (≥ 3).
- [x] **Y7.3:** AI sinh Page Object + test method; checklist thẩm định 6 điểm – `TaiLieuAI/Y7_ThamDinhPageObject.md`.
- [x] **Y7.4:** Bắt AI sai: Assert sai nghiệp vụ (tự so danh sách với chính nó) – `TaiLieuAI/Y7_BatAISai.md`.
- [x] **Y7.5:** Chạy ca đối chứng 03/12/2026 03:14 (TestReport15): `AI_Goc_KhongGoiSapXep_VanPassed` **Passed** dù không gọi SapXep (AI đọc 6 sản phẩm); `AI_Goc_TrangKhongCoSanPham_VanPassed` **Passed** với **0 sản phẩm**; `BanDaSua_TrangKhongCoSanPham_PhaiRot` **Failed** đúng (WebDriverTimeoutException sau 10 giây – không tìm thấy sản phẩm).
- [ ] **Y7.6:** Chạy 7 test sắp xếp đã sửa + toàn bộ: 27/27 Passed (chờ chạy).

## Tệp liên quan / minh chứng

- `TaiLieuAI/` (3 file Y7)
- `SauceDemoTests/Pages/InventoryPage.cs`, `Pages/AI_Goc/InventoryPageCuaAI.cs`
- `SauceDemoTests/Tests/Y7_SapXepTests.cs`, `Tests/Y7_DoiChungCodeAITests.cs`
- `SauceDemoTests/Data/sort_cases.json`

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
