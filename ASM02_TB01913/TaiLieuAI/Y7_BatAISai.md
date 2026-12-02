# Y7 – GHI LẠI LẦN BẮT ĐƯỢC AI TRẢ LỜI SAI

**Loại sai (theo đề):** Assert sai nghiệp vụ.
**Nguồn:** câu trả lời của ChatGPT cho prompt viết Page Object / test method sắp xếp (xem `Y7_ThamDinhPageObject.md`).

## 1. AI đã viết gì

```csharp
List<string> thucTe = inventoryPage.LayDanhSachTen();
List<string> mongDoi = tangDan
    ? thucTe.OrderBy(ten => ten).ToList()
    : thucTe.OrderByDescending(ten => ten).ToList();
Assert.That(thucTe, Is.EqualTo(mongDoi));
```

## 2. Vì sao sai

Kết quả mong đợi (`mongDoi`) được **tạo ra từ chính kết quả thực tế** (`thucTe`). Assert chỉ hỏi "danh sách có đang được sắp xếp không", chứ không hỏi "chức năng sắp xếp có làm đúng việc của nó không". Hệ quả:

1. **Ca "Name (A to Z)" luôn xanh:** trang Products mặc định đã hiển thị A→Z. Nếu chức năng sắp xếp hỏng (hoặc người viết test quên gọi `SapXep`), danh sách vẫn là A→Z và test vẫn **Passed**.
2. **Danh sách rỗng vẫn xanh:** hàm đọc danh sách của AI dùng `FindElements` không chờ. Nếu trang chưa tải hoặc không phải trang sản phẩm, nó trả danh sách rỗng; rỗng so với rỗng → **Passed**.
3. Không kiểm số lượng (6 sản phẩm) và không kiểm sản phẩm đầu/cuối cụ thể.

Một test "luôn xanh" nguy hiểm hơn không có test: nó tạo cảm giác chức năng đã được kiểm thử.

## 3. Phát hiện bằng cách nào

1. **Đọc code:** thấy `mongDoi` được tính từ `thucTe` → nghi ngờ Assert tự so với chính nó.
2. **Đối chiếu trang thật:** đăng nhập, chưa chọn gì thì danh sách đã là A→Z → ca A→Z không phân biệt được "có sắp xếp" và "không sắp xếp".
3. **Chạy thử để chứng minh** (`Tests/Y7_DoiChungCodeAITests.cs`, các ca [Explicit]):
   - `AI_Goc_KhongGoiSapXep_VanPassed`: cố ý không gọi `SapXep`, dùng nguyên Assert của AI → **Passed** (lẽ ra phải rớt).
   - `AI_Goc_TrangKhongCoSanPham_VanPassed`: đứng ở trang đăng nhập (0 sản phẩm), dùng nguyên code AI → **Passed** (lẽ ra phải rớt).
   - `BanDaSua_TrangKhongCoSanPham_PhaiRot`: cùng tình huống nhưng dùng `InventoryPage` đã sửa → **Failed** đúng như mong đợi.

## 4. Đã sửa thế nào

- Kỳ vọng lấy từ dữ liệu độc lập: danh sách tên đúng thứ tự viết sẵn trong `Data/test_data.json`, sản phẩm đầu/cuối của từng kiểu trong `Data/sort_cases.json`.
- Luôn chọn một kiểu **khác** trước rồi mới chọn kiểu cần kiểm → trang buộc phải sắp xếp lại thật.
- Kiểm đủ 6 sản phẩm; hàm đọc danh sách **chờ** có sản phẩm rồi mới đọc, không có thì rớt.

## 5. Bài học

AI viết code "trông đúng" và chạy xanh, nhưng xanh không có nghĩa là đúng. Phải hỏi: **"Nếu chức năng hỏng thì test này có đỏ không?"** – nếu không đỏ thì test vô dụng.
