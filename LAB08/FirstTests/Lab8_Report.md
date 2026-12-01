# LAB 8 – GitHub nâng cao, CI/CD và dự án tổng kết

**Dự án:** FirstTests – Selenium C# / NUnit  
**Website chính:** https://www.saucedemo.com/  
**Mục tiêu:** giữ nguyên các bài Lab 1–7 và bổ sung quy trình Git, GitHub Actions, README và minh chứng tổng kết.

> Tài liệu này phân biệt phần đã chuẩn bị trong mã nguồn với phần bạn phải thao tác trên GitHub/máy cá nhân. Chỉ đánh dấu hoàn thành sau khi có kết quả thật.

## A. Kiểm tra framework (25%)

### Thành phần hiện có trong project

| Yêu cầu | Vị trí hiện có | Việc cần xác nhận |
|---|---|---|
| Page Object Model | `Page/`, `Pages/` | Project hiện còn hai nhóm Page Object cũ/mới. Không xóa nhóm nào trong lần bổ sung Lab 8 này; cần thống nhất sau khi giảng viên yêu cầu refactor. |
| BasePage có Explicit Wait | `Page/BasePage.cs`, `Pages/BasePage.cs` | Có hai BasePage. Kiểm tra test đang dùng đúng namespace và hàm `Tim()`. |
| BaseTest quản lý driver | `BaseTest.cs`, `Core/BaseTests.cs` | Có hai lớp BaseTest khác namespace/cách khởi tạo. Một số test kế thừa `FirstTests.BaseTest`, một số kế thừa `FirstTests.Core.BaseTests`. Đây là điểm cần rà soát để framework cuối cùng chỉ có một cách quản lý driver. |
| Cấu hình tách riêng | `Config/appsettings.json`, `Config/ConfigReader.cs`, `Config/TestConfig.cs` | Có cấu hình URL, browser, headless và kích thước cửa sổ. Tuy nhiên `BaseTest.cs` hiện vẫn tự tạo ChromeDriver và dùng hằng `Headless`; không đọc toàn bộ cấu hình này. |
| Dữ liệu tách riêng | `Data/users.json` | Có dữ liệu đăng nhập; kiểm tra các test mới không hard-code dữ liệu nếu có thể dùng data source. |
| Chạy song song | `AssemblyInfo.cs`, `Parallel.runsettings` | Đã cấu hình tối đa 4 workers. Chạy thử để xác nhận các fixture độc lập, không tranh chấp tài nguyên. |
| Không dùng Thread.Sleep | Các file `.cs` | Tìm toàn solution `Thread.Sleep`; kết quả trong mã C# phải bằng 0. Ghi chú trong README/report không phải lệnh thực thi. |

**Lệnh kiểm tra trên Windows PowerShell (mở tại thư mục project):**

```powershell
Get-ChildItem -Recurse -Filter *.cs | Select-String "Thread\.Sleep"
dotnet build
```

Nếu lệnh tìm kiếm trả về bất kỳ dòng `.cs` nào, kiểm tra và thay bằng Explicit Wait phù hợp. Không tuyên bố phần A hoàn tất chỉ dựa vào việc có các file cùng tên; cần xử lý sự trùng lặp BaseTest/BasePage trước khi chốt framework.

## B. Bộ test và báo cáo (20%)

Đề Lab 8 yêu cầu 15–20 ca kiểm thử chất lượng và 3 lần chạy liên tiếp đều xanh. Project hiện có test login, product sort, cart, alert/iframe, dynamic loading và các bài Selenium trước đó. Số lượng test được NUnit phát hiện phải được kiểm tra thực tế, không cộng số method thủ công.

Chạy toàn bộ test 3 lần, mỗi lần lưu báo cáo riêng:

```powershell
dotnet test --logger "trx;LogFileName=lab8-run-1.trx" --results-directory TestResults/Run1
dotnet test --logger "trx;LogFileName=lab8-run-2.trx" --results-directory TestResults/Run2
dotnet test --logger "trx;LogFileName=lab8-run-3.trx" --results-directory TestResults/Run3
```

Kiểm tra Test Explorer hoặc kết quả terminal: số Passed/Failed/Skipped, thời gian chạy và lỗi. Nếu có test lỗi/chập chờn, sửa nguyên nhân rồi chạy lại đủ 3 lần. Không chụp ảnh một lần chạy rồi ghi là đã chạy 3 lần.

## C. Quy trình Git và Pull Request (20%)

### 1. Tạo repository

1. Đăng nhập GitHub.
2. Tạo repository mới, ví dụ `FirstTests-Selenium-NUnit`.
3. Chọn **Public** theo yêu cầu đề.
4. Nếu project đã có README tại máy, không cần tạo README trống trên GitHub để tránh xung đột ban đầu.

### 2. Mở terminal tại thư mục chứa `FirstTests.csproj`

Nếu thư mục hiện tại chưa được nối với GitHub repository, chạy:

```powershell
git init
git add .
git commit -m "chore: preserve labs 1-7 and add lab 8 setup"
git branch -M main
git remote add origin https://github.com/YOUR_GITHUB_USERNAME/YOUR_REPOSITORY.git
git push -u origin main
```

Thay URL bằng URL repository thật. Nếu project đã có Git remote thì **không chạy lại `git init` hoặc `git remote add`**; kiểm tra trước bằng `git status` và `git remote -v`.

### 3. Tạo nhánh tính năng và Pull Request thật

```powershell
git checkout main
git pull origin main
git checkout -b feature/lab8-github-actions
git add .
git commit -m "ci: add GitHub Actions workflow for NUnit tests"
git push -u origin feature/lab8-github-actions
```

Trên GitHub:
1. Mở tab **Pull requests** → **New pull request**.
2. Base: `main`; Compare: `feature/lab8-github-actions`.
3. Kiểm tra danh sách file thay đổi, viết mô tả ngắn.
4. Tạo Pull Request, chờ workflow chạy.
5. Khi kiểm tra xong và workflow xanh, nhấn **Merge pull request** → **Confirm merge**.
6. Chụp ảnh trang PR thể hiện nhánh so sánh và trạng thái đã merge.

Không commit code cố tình làm hỏng trực tiếp lên `main`.

## D. GitHub Actions CI (20%)

Đã bổ sung workflow: `.github/workflows/tests.yml`.

Workflow được cấu hình để:
- Chạy khi `push`.
- Chạy khi có `pull_request` vào nhánh `main`.
- Có thể chạy thủ công bằng `workflow_dispatch`.
- Cài .NET 10, restore, build và chạy NUnit test.
- Xuất TRX vào `TestResults/` và upload artifact kể cả khi test thất bại.

### 1. Kiểm tra workflow xanh

1. Push project lên GitHub.
2. Mở repository → tab **Actions**.
3. Chọn workflow **Selenium NUnit Tests**.
4. Mở lần chạy mới nhất, kiểm tra các bước Checkout, Setup .NET, Restore, Build, Run NUnit Tests.
5. Chờ trạng thái hoàn tất. Chỉ chụp ảnh xanh khi GitHub thực sự hiển thị dấu tick xanh.
6. Mở phần Artifacts và tải `lab8-test-results` nếu cần xem báo cáo TRX.

### 2. Tạo minh chứng workflow đỏ có kiểm soát

**Chỉ làm trên nhánh thử nghiệm, không làm trên `main`.** Trước khi thực hiện, đảm bảo lần chạy xanh đã được lưu ảnh.

1. Tạo nhánh: `git checkout -b test/lab8-ci-failure`.
2. Mở một test đơn giản, tạm thời đổi một expected result đúng thành giá trị sai có chủ đích, ví dụ kiểm tra title `Swag Labs` thành `Wrong Title`. Không sửa logic sản phẩm hoặc thêm chức năng giả.
3. Chạy test riêng để xác nhận test thất bại vì assertion.
4. Commit và push nhánh thử nghiệm:

```powershell
git add .
git commit -m "test: demonstrate failing CI workflow"
git push -u origin test/lab8-ci-failure
```

5. Mở GitHub → Actions → lần chạy tương ứng. Chụp ảnh trạng thái đỏ và mở log của bước chạy test để chụp nguyên nhân assertion fail.
6. **Khôi phục ngay expected result đúng**, chạy test lại trên máy.
7. Commit và push bản sửa:

```powershell
git add .
git commit -m "test: restore correct assertion after CI demo"
git push
```

8. Chờ workflow chạy lại và xác nhận xanh. Chụp ảnh workflow xanh sau khi sửa.

Nếu dùng Pull Request để thử lỗi, không merge phiên bản đang đỏ. Chỉ merge sau khi đã sửa và workflow xanh.

## E. README và GitHub Profile (15%)

README đã được bổ sung phần giới thiệu dự án, công nghệ, cấu trúc thư mục, cách chạy, CI và đường dẫn đến báo cáo Lab 8. Trước khi nộp:

1. Thay `YOUR_GITHUB_USERNAME` và `YOUR_REPOSITORY` trong badge đầu README bằng thông tin repository thật.
2. Mở một terminal mới tại thư mục project và tự chạy đúng các lệnh `dotnet restore`, `dotnet build`, `dotnet test` được ghi trong README.
3. Chỉ thêm ảnh minh họa thật vào `screenshots/` và cập nhật đường dẫn ảnh trong README nếu muốn hiển thị trực tiếp.
4. Mở GitHub Profile → **Edit profile**, cập nhật ảnh đại diện và phần giới thiệu ngắn, đúng sự thật.
5. Vào **Customize your pins** → ghim repository FirstTests.
6. Mở repository và rà soát không có password cá nhân, token, API key hoặc secret. `secret_sauce` là tài khoản demo công khai của SauceDemo trong bài thực hành; không dùng mật khẩu tài khoản cá nhân.
7. Mở trang profile ở cửa sổ ẩn danh để kiểm tra nội dung người ngoài nhìn thấy.

## Danh sách ảnh minh chứng cần chụp

Lưu ảnh vào `screenshots/` với tên gợi ý dưới đây. Ảnh phải chụp từ máy/GitHub của bạn, không dùng ảnh minh họa trong tài liệu này.

| Tên ảnh | Chụp màn hình nào | Khi nào chụp |
|---|---|---|
| `L8_A_Framework.png` | Solution Explorer thấy các thư mục Core, Page/Pages, Config, Data, Utilities, Test | Sau khi mở project trong Visual Studio |
| `L8_A_NoThreadSleep.png` | Find in Files tìm `Thread.Sleep` trong toàn solution, không có kết quả trong file `.cs` | Sau khi kiểm tra toàn bộ mã C# |
| `L8_B_TestRun1.png` | Kết quả lần chạy test thứ nhất | Sau khi chạy xong Run1 |
| `L8_B_TestRun2.png` | Kết quả lần chạy test thứ hai | Sau khi chạy xong Run2 |
| `L8_B_TestRun3.png` | Kết quả lần chạy test thứ ba | Sau khi chạy xong Run3 |
| `L8_B_Report.png` | Test Explorer hoặc báo cáo TRX/HTML có tổng Passed/Failed | Sau khi tạo báo cáo thật |
| `L8_C_PullRequest.png` | Trang Pull Request có base/compare và trạng thái merged | Sau khi merge PR thật |
| `L8_D_Workflow_Red.png` | GitHub Actions hiển thị workflow đỏ | Sau khi push assertion sai trên nhánh thử nghiệm |
| `L8_D_Workflow_ErrorLog.png` | Log chi tiết cho thấy assertion thất bại | Mở bước Run NUnit Tests của lần chạy đỏ |
| `L8_D_Workflow_Green.png` | GitHub Actions hiển thị workflow xanh gần nhất | Sau khi khôi phục assertion đúng và push |
| `L8_D_TRX_Artifact.png` | Artifact `lab8-test-results` được tạo | Ở trang chi tiết lần chạy Actions |
| `L8_E_README.png` | README trên GitHub hiển thị mô tả, công nghệ, cấu trúc, cách chạy và badge | Sau khi push README đã thay badge |
| `L8_E_Profile.png` | GitHub Profile có avatar, bio và project được ghim | Sau khi chỉnh profile |

### Thứ tự thực hiện gợi ý

1. Mở project, kiểm tra build và test hiện tại.
2. Tạo GitHub repository public, push bản hiện tại.
3. Kiểm tra workflow xanh và lưu ảnh.
4. Tạo nhánh thử nghiệm để chứng minh workflow đỏ, chụp log, khôi phục và push để workflow xanh lại.
5. Tạo nhánh tính năng Lab 8, mở PR, kiểm tra rồi merge.
6. Hoàn thiện badge, README và GitHub Profile.
7. Chạy đủ 3 lượt test và chụp báo cáo.
8. Rà soát token/password, kiểm tra profile ở chế độ ẩn danh.

## Trạng thái nộp bài

- [ ] Phần A: rà soát/khắc phục điểm trùng BaseTest và BasePage; build thành công; không có `Thread.Sleep` trong `.cs`.
- [ ] Phần B: có 15–20 test case phù hợp; 3 lượt chạy liên tiếp xanh; có log và báo cáo.
- [ ] Phần C: có nhánh tính năng và ít nhất 1 Pull Request thật đã merge.
- [ ] Phần D: workflow tự chạy khi push/PR; có ảnh đỏ + log lỗi + ảnh xanh; badge hoạt động.
- [ ] Phần E: README đủ nội dung, lệnh chạy đã tự kiểm tra, profile đã cập nhật và ghim project; đã rà secret.
- [ ] Đã chụp và lưu ảnh minh chứng thật trong `screenshots/`.

**Giới hạn xác nhận:** môi trường tạo gói không có .NET SDK và không đăng nhập GitHub của bạn, vì vậy chưa thể xác nhận build/test, push, PR, workflow xanh/đỏ hoặc profile. Những mục này cần hoàn tất theo hướng dẫn trên máy và tài khoản GitHub của bạn.
