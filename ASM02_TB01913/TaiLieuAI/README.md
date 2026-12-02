# TÀI LIỆU AI – ASSIGNMENT (Y7)

Thư mục này lưu bằng chứng phần **Y7 – Khai thác AI có kiểm soát** (AI soạn, người duyệt):

| File | Nội dung |
|---|---|
| `Y7_PromptVaBangChonLoc.md` | Prompt gửi ChatGPT, câu trả lời nguyên văn (16 test case sắp xếp), bảng GIỮ / BỎ / SỬA kèm lý do (BỎ 7 ca) |
| `Y7_ThamDinhPageObject.md` | Prompt nhờ AI viết Page Object + test method, câu trả lời nguyên văn, checklist thẩm định 6 điểm, bảng so sánh bản AI và bản đã sửa |
| `Y7_BatAISai.md` | Lần bắt AI sai: Assert sai nghiệp vụ (tự so danh sách với chính nó) – vì sao sai, phát hiện bằng cách nào, chứng minh bằng test chạy thật |

Code liên quan: `SauceDemoTests/Pages/AI_Goc/InventoryPageCuaAI.cs` (bản gốc AI, chỉ để đối chứng), `Pages/InventoryPage.cs` (bản đã sửa), `Tests/Y7_SapXepTests.cs`, `Tests/Y7_DoiChungCodeAITests.cs`, `Data/sort_cases.json`.

Nguyên tắc: câu trả lời của AI được dán **nguyên văn**, không sửa; mọi locator và kỳ vọng AI đưa ra đều đối chiếu với trang thật trước khi dùng.
