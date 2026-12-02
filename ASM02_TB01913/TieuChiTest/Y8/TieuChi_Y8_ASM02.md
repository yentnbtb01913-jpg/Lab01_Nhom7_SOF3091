# TIÊU CHÍ Y8 – ASSIGNMENT (ASM02)

**Tên:** Git nâng cao: nhánh & Pull Request  
**Trọng số:** 8%  
**Nguồn:** `ASM02_TB01913/DeBai.pdf` — Y8 (Bài 8).

## Nguyên văn đề

```text
Y8: Git nâng cao: nhánh & Pull Request (Bài 8)
  ● Lịch sử repo phải có ít nhất 1 nhánh tính năng và 1 Pull Request thật đã được merge.
  ● Commit sạch theo Conventional Commits; main luôn ở trạng thái chạy được.
  ● Nâng cao: mô phỏng & giải quyết một xung đột (conflict) — mô tả ngắn cách bạn xử lý.
```

## Bài làm và trạng thái

- [x] **Y8.1:** Mỗi yêu cầu một nhánh tính năng → Pull Request thật → merge vào nhánh chính `master` (repo dùng tên `master`, tương đương `main` trong đề).
- [x] **Y8.2:** Commit theo Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`); trước mỗi lần merge đều chạy test xanh nên `master` luôn chạy được.
- [x] **Y8.3:** Mô phỏng và giải quyết conflict (mô tả bên dưới), merge qua Pull Request.

### Các nhánh và Pull Request của bài

| YC | Nhánh | Pull Request | Commit chính |
|---|---|---|---|
| Dọn repo | `chore/xoa-file-rong` | #18 | `chore: xoa 2 file rong NewFile khong dung den` |
| Y1 | `feat/y1-khoi-tao-du-an` | #19 | `feat: khoi tao du an ASM02 va test kiem tra tieu de SauceDemo` |
| Y2 | `feat/y2-luong-dang-nhap-gio-hang` | #20, #21 | `feat: them luong dang nhap, gio hang va cau truc thu muc, bao cao tu dong nhu cac Lab` |
| Y3 | `feat/y3-cho-tuong-minh` | #22 | `feat: thay toan bo thao tac bang cho tuong minh va them 3 tinh huong thuc te` |
| Y4 | `refactor/y4-page-object-model` | #23 | `refactor: tai cau truc theo Page Object Model…` + `refactor: doi locator o Username…` |
| Y5 | `feat/y5-cau-hinh-data-driven` | #24 | `feat: tach cau hinh ra appsettings.json va du lieu test ra JSON…` |
| Y6 | `feat/y6-bao-cao-song-song` | #25 | `fix: doi minh chung Y3 sang trang Dynamic Loading…` + `feat: chay song song theo class…` |
| Y7 | `feat/y7-tham-dinh-ai` | #26 | `docs: luu prompt, cau tra loi AI…` + `feat: them test sap xep tu de xuat AI…` |
| Y8 | `demo/y8-conflict-a`, `demo/y8-conflict-b` | (PR của nhánh b) | `chore: giai quyet conflict TimeoutSeconds giua 2 nhanh, chon 15 giay` |

(PR #20 chỉ chứa việc xóa file Y1 cũ vì lệnh `git add` chạy nhầm thư mục; PR #21 bổ sung phần còn thiếu – giữ nguyên trong lịch sử, không sửa lại.)

### Mô phỏng conflict và cách xử lý

1. Từ cùng một commit gốc `7bded57` (master sau PR #26) tạo 2 nhánh:
   - `demo/y8-conflict-a`: đổi `"TimeoutSeconds": 10` → `15` (commit `43a683b`, lý do: máy chậm).
   - `demo/y8-conflict-b`: đổi CÙNG dòng đó → `20` (commit `4ab5699`, lý do: CI chậm).
2. Đứng ở nhánh b, chạy `git merge demo/y8-conflict-a` → git báo `CONFLICT (content): Merge conflict in ASM02_TB01913/SauceDemoTests/Config/appsettings.json` vì 2 nhánh sửa cùng một dòng theo 2 cách khác nhau.
3. Mở file thấy dấu conflict:
   ```
   <<<<<<< HEAD
     "TimeoutSeconds": 20,
   =======
     "TimeoutSeconds": 15,
   >>>>>>> demo/y8-conflict-a
   ```
4. **Quyết định:** giữ `15`. 10 giây đôi khi chưa đủ cho máy chậm; 20 giây làm mỗi lần test lỗi thật phải chờ quá lâu, nhất là khi nhiều ca chạy song song; 15 giây là mức cân bằng. Xóa 3 dòng dấu và dòng `20`, giữ 1 dòng `15`, lưu file.
5. `dotnet build` thành công → `git add` → commit merge `b38f7d6` "chore: giai quyet conflict TimeoutSeconds giua 2 nhanh, chon 15 giay".
6. `git log --oneline --graph` thấy 2 nhánh tách ra từ `7bded57` rồi nhập lại ở `b38f7d6`; push nhánh b, tạo Pull Request vào master và merge.

## Tệp liên quan / minh chứng

- `SauceDemoTests/Config/appsettings.json` (dòng TimeoutSeconds)
- Lịch sử git / tab Pull requests trên GitHub

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
