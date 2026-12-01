# HƯỚNG DẪN GIT, PULL REQUEST, CI VÀ CHỤP MINH CHỨNG – LAB 8

Làm lần lượt từ bước 0 đến bước 7. Mọi lệnh chạy trong **PowerShell tại thư mục repo** `Lab01_Nhom7_SOF3091` trên máy bạn.
Nhánh chính của repo là **`master`** (đề ghi `main`, ý nghĩa như nhau).

Bộ file nhận được gồm 3 phần:

| Trong file zip | Chép vào đâu trong repo | Đưa lên ở bước |
|---|---|---|
| `Lab8/` | `Lab01_Nhom7_SOF3091/Lab8/` | Bước 1 |
| `.github/workflows/tests.yml` | `Lab01_Nhom7_SOF3091/.github/workflows/tests.yml` | Bước 2 |
| `README.md` (gốc, đã thêm badge + Lab 8) | đè lên `Lab01_Nhom7_SOF3091/README.md` | Bước 2 |

---

## Bước 0 — Cập nhật repo trước khi làm (đề: nguyên nhân số 1 gây xung đột là quên bước này)

```powershell
git checkout master
git pull
```

## Bước 1 — Nhánh tính năng `feat/lab8-framework` (framework + 20 ca)

```powershell
git checkout -b feat/lab8-framework
# chép thư mục Lab8/ từ zip vào repo (CHƯA chép .github và README gốc)
```

**Chạy thử trên máy trước khi commit** (main luôn phải chạy được):

```powershell
cd Lab8
dotnet build Lab8.slnx
dotnet test Lab8.slnx
cd ..
```

Nếu có lỗi build/test → gửi nguyên văn lỗi cho Claude sửa, **chưa commit**.

Commit thành nhiều commit nhỏ theo Conventional Commits:

```powershell
git add Lab8/Lab8.slnx Lab8/.gitignore Lab8/ci.runsettings Lab8/DeBai.pdf Lab8/FirstTests/FirstTests.csproj Lab8/FirstTests/.gitignore Lab8/FirstTests/AssemblyInfo.cs Lab8/FirstTests/VongDoiLuotChay.cs Lab8/FirstTests/Config Lab8/FirstTests/Core Lab8/FirstTests/Utilities Lab8/screenshots/minhchung/.gitkeep Lab8/TestReport/.gitkeep
git commit -m "chore(lab8): dung khung du an, cau hinh, BaseTest, logging va bao cao"

git add Lab8/FirstTests/Pages
git commit -m "feat(lab8): them Page Object Login, Inventory, Cart, Checkout"

git add Lab8/FirstTests/Data Lab8/FirstTests/Tests
git commit -m "test(lab8): them 20 ca kiem thu data-driven tu file JSON"

git add Lab8/README.md Lab8/HuongDan_Git_CI.md Lab8/TaiLieuAI Lab8/TieuChiTest
git commit -m "docs(lab8): them README, tai lieu AI va tieu chi cham"

git push -u origin feat/lab8-framework
```

Trên GitHub: bấm **Compare & pull request** → base `master` ← compare `feat/lab8-framework` → tiêu đề `feat(lab8): framework hoan chinh va 20 ca kiem thu` → **Create pull request**.

📸 **C01_PullRequest_FilesChanged.png**: tab *Files changed* (phần so sánh thay đổi).
📸 **C02_PullRequest_NutMerge.png**: tab *Conversation*, thấy nút **Merge pull request**.

Bấm **Merge pull request** → **Confirm merge**.

## Bước 2 — Nhánh `ci/github-actions` (workflow + badge), PR nhỏ

```powershell
git checkout master
git pull
git checkout -b ci/github-actions
# chép .github/workflows/tests.yml và README.md gốc từ zip vào repo
git add .github/workflows/tests.yml
git commit -m "ci: them workflow GitHub Actions chay test Lab8 khi push va pull request"
git add README.md
git commit -m "docs: gan huy hieu CI va them Lab 8 vao README tong"
git push -u origin ci/github-actions
```

Mở PR vào `master`. Workflow **tự chạy trên PR** (tab *Checks* hoặc *Actions*), chạy mất vài phút.
- Xanh ✅ → Merge PR. Sau khi merge, workflow chạy thêm một lần trên `master`.
- Đỏ ❌ → bấm vào job → copy log lỗi gửi Claude, **không merge**.

📸 **D01_Workflow_Xanh.png**: tab *Actions*, lượt chạy trên `master` có dấu ✅.

## Bước 3 — Chứng minh CI hoạt động: cố ý làm ĐỎ rồi sửa XANH

```powershell
git checkout master
git pull
git checkout -b test/demo-ci-do
```

Mở `Lab8/FirstTests/Data/users.json`, ở dòng `locked_out_user` sửa
`"Epic sadface: Sorry, this user has been locked out."` → `"Epic sadface: Sorry, this user has been locked."` (xóa chữ `out`).
Vậy là đúng **1 ca** (`DangNhap_02_locked_out_user`) sai.

```powershell
git add Lab8/FirstTests/Data/users.json
git commit -m "test: co y lam sai 1 ca de kiem chung CI bat loi"
git push -u origin test/demo-ci-do
```

Mở PR vào `master` (KHÔNG merge lúc đang đỏ → `master` vẫn chạy được).

📸 **D02_Workflow_Do.png**: lượt chạy ❌ trên PR.
📸 **D03_Workflow_Do_LogLoi.png**: mở bước *Chay test*, thấy dòng `Failed DangNhap_02_locked_out_user` và `Expected … But was …`.

Sửa lại cho đúng:

```powershell
# trả "locked." về "locked out." trong users.json
git add Lab8/FirstTests/Data/users.json
git commit -m "fix: tra lai thong bao dung cho ca tai khoan bi khoa"
git push
```

📸 **D04_Workflow_XanhSauSua.png**: cùng PR, lượt chạy mới ✅.
Merge PR này (lịch sử sẽ thể hiện đủ: đỏ → sửa → xanh).

## Bước 4 — Chạy 3 lần liên tiếp trên máy và đưa báo cáo lên

```powershell
git checkout master
git pull
git checkout -b docs/lab8-minh-chung
cd Lab8
```

Trước khi chạy: xóa các file **tự sinh** cũ trong `screenshots/` (chỉ file `.png` ở ngoài, **giữ** thư mục `minhchung/`) và trong `TestReport/` (giữ `.gitkeep`), để 3 lượt chính thức là `TestReport`, `TestReport1`, `TestReport2`.

```powershell
dotnet test Lab8.slnx     # lần 1 -> TestReport.*
dotnet test Lab8.slnx     # lần 2 -> TestReport1.*
dotnet test Lab8.slnx     # lần 3 -> TestReport2.*
```

(Hoặc Run All 3 lần trong Test Explorer.) Cả 3 lần phải 20/20 Passed. Nếu có lần rớt, gửi `TestReport/NhatKy_*.log` của lượt đó cho Claude.

📸 **B01_BaoCao_Lan1.png**, **B02_BaoCao_Lan2.png**, **B03_BaoCao_Lan3.png**: mở `TestReport.html` / `TestReport1.html` / `TestReport2.html` bằng trình duyệt, chụp phần tổng (Test Cases 20, Passed 20).
📸 **B04_TestExplorer_20Passed.png** (nên có): Test Explorer hoặc terminal hiện `Passed: 20`.

## Bước 5 — Kiểm tra hướng dẫn chạy trên thư mục trống (đề Phần E)

```powershell
cd C:\
mkdir KiemTraLab8
cd KiemTraLab8
git clone https://github.com/yentnbtb01913-jpg/Lab01_Nhom7_SOF3091.git
cd Lab01_Nhom7_SOF3091/Lab8
dotnet restore Lab8.slnx
dotnet test Lab8.slnx
```

📸 **E02_ChayTheoHuongDan_ThuMucTrong.png**: terminal thấy lệnh `git clone` và kết quả `Passed!`.

## Bước 6 — Rà soát token / mật khẩu trước khi nộp

```powershell
cd <thư mục repo>
git grep -n -I -i -E "ghp_|github_pat_|api[_-]?key|secret|token|password"
```

Kết quả chỉ được thấy: `secret_sauce`/`Password` của tài khoản demo **công khai** SauceDemo, và chữ `token`/`password` trong tài liệu. Không được có chuỗi dạng `ghp_...`, `github_pat_...`.

📸 **E03_RaSoatToken.png**: kết quả lệnh trên.

## Bước 7 — Đưa ảnh minh chứng lên và chỉnh GitHub profile

Chép mọi ảnh 📸 vào `Lab8/screenshots/minhchung/` (đặt **đúng tên** như trên, README đang trỏ tới các tên này), rồi:

```powershell
git add Lab8/screenshots Lab8/TestReport
git commit -m "docs(lab8): them bao cao 3 lan chay va anh minh chung"
git push -u origin docs/lab8-minh-chung
```

Mở PR → chờ CI xanh → Merge.

**Profile GitHub:**
1. Trang profile → **Customize your pins** → tick `Lab01_Nhom7_SOF3091` → Save.
2. **Edit profile**: đổi ảnh đại diện; Bio gợi ý: `Sinh viên FPT Polytechnic – .NET | Kiểm thử tự động C#, NUnit, Selenium, GitHub Actions`.
3. Repo → ⚙ (About) → thêm mô tả: `Framework kiểm thử tự động SauceDemo – C#, NUnit, Selenium, POM, CI GitHub Actions`, topics: `selenium`, `nunit`, `csharp`, `page-object-model`, `github-actions`.
4. Mở profile ở **cửa sổ ẩn danh**, xem trong 30 giây như nhà tuyển dụng.

📸 **E01_Profile_GhimDuAn.png**: profile ở cửa sổ ẩn danh, thấy repo đã ghim, ảnh đại diện và bio.

---

## Danh sách ảnh chụp tay (để trong `Lab8/screenshots/minhchung/`)

| Tên file | Phần | Nội dung |
|---|---|---|
| B01_BaoCao_Lan1.png | B | TestReport.html lượt 1 |
| B02_BaoCao_Lan2.png | B | TestReport1.html lượt 2 |
| B03_BaoCao_Lan3.png | B | TestReport2.html lượt 3 |
| B04_TestExplorer_20Passed.png | B | Test Explorer / terminal 20 Passed (nên có) |
| C01_PullRequest_FilesChanged.png | C | PR – phần so sánh thay đổi |
| C02_PullRequest_NutMerge.png | C | PR – nút Merge |
| C03_LichSuCommit.png | C | Lịch sử commit / Insights → Network (thấy nhánh và merge) |
| D01_Workflow_Xanh.png | D | Actions – lượt chạy xanh gần nhất trên master |
| D02_Workflow_Do.png | D | Actions – lượt đỏ (cố ý) |
| D03_Workflow_Do_LogLoi.png | D | Log lỗi của lượt đỏ |
| D04_Workflow_XanhSauSua.png | D | Lượt xanh sau khi sửa |
| D05_Badge_README.png | D | Trang repo, badge `passing` ở đầu README |
| E01_Profile_GhimDuAn.png | E | Profile (ẩn danh) đã ghim repo |
| E02_ChayTheoHuongDan_ThuMucTrong.png | E | Clone + test trên thư mục trống |
| E03_RaSoatToken.png | E | Kết quả rà token |

Ảnh **tự động** do code chụp (không cần chụp tay): mọi file `.png` trong `Lab8/screenshots/` (ngoài `minhchung/`) và báo cáo `Lab8/TestReport/`.
