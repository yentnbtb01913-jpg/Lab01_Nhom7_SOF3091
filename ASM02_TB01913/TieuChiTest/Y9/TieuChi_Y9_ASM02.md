# TIÊU CHÍ Y9 – ASSIGNMENT (ASM02)

**Tên:** CI/CD với GitHub Actions  
**Trọng số:** 12%  
**Nguồn:** `ASM02_TB01913/DeBai.pdf` — Y9 (Bài 8).

## Nguyên văn đề

```text
Y9: CI/CD với GitHub Actions (Bài 8)
  ● Tạo .github/workflows/tests.yml tự chạy test khi push và khi mở pull request vào main.
  ● Workflow phải đang XANH ở lần chạy gần nhất; chạy Chrome headless trên máy ảo.
  ● Nâng cao: chứng minh CI hoạt động — cố tình làm 1 test SAI để CI đỏ, chụp log, rồi sửa cho xanh; đọc & giải thích được nguyên nhân.
```

## Bài làm và trạng thái

- [x] **Y9.1:** `.github/workflows/tests.yml` (ở gốc repo) có job **ASM02_TB01913**, chạy khi `push` và `pull_request` vào `master`/`main` (và chạy tay `workflow_dispatch`).
- [x] **Y9.2:** Chạy trên máy ảo `ubuntu-latest`, Chrome **headless** (`TEST_Headless=true` + `DriverFactory` tự bật headless khi `CI=true`), cửa sổ 1920x1080 (`--window-size` từ appsettings.json), 2 luồng song song (`ci.runsettings`).
- [x] **Y9.3:** Kết quả .trx, TestReport và ảnh được tải lên làm artifact `ket-qua-test-asm02`, kể cả khi test rớt (`if: always()`).
- [x] **Y9.4:** Lần chạy CI trên PR `ci/y9-github-actions` (03/12/2026): job ASM02_TB01913 – `Headless=True`, discovered 27 of 31 (4 ca [Explicit] bỏ qua), **Test Run Successful – Passed 27/27** (46,3 giây); job Lab8 – Passed 20/20.
- [x] **Y9.5:** Nâng cao – PR #29 (`test/y9-demo-ci-do`): commit `8b036b1` cố ý đổi `TieuDeTab` trong `Data/test_data.json` thành "Swag Labs SAI" → job ASM02_TB01913 **đỏ** ("Failing after 50s"), job Lab8 vẫn xanh; commit `c82c9cd` trả lại "Swag Labs" → **All checks have passed** → merge.

**Đọc và giải thích log đỏ:** trong bước "Chay test" có dòng `Failed MoSauceDemo_TieuDeLaSwagLabs` với `Expected: "Swag Labs SAI"  But was: "Swag Labs"`. Test đọc tiêu đề thật của trang rồi so với giá trị mong đợi trong `test_data.json`; giá trị mong đợi bị sửa sai nên Assert rớt → `dotnet test` trả mã lỗi → bước và job thất bại → PR bị đánh dấu ❌. Lab8 dùng dữ liệu riêng nên không bị ảnh hưởng. Cách đọc: tìm chữ `Failed`, đọc `Expected / But was`, lần theo tên test và file của mình (`Tests/Y1_TieuDeTests.cs`) – không đoán mò.
- [ ] **Y9.6:** Badge trạng thái CI ở đầu README (làm ở Y10).

## Tệp liên quan / minh chứng

- `.github/workflows/tests.yml`
- `ASM02_TB01913/ci.runsettings`
- `SauceDemoTests/Core/DriverFactory.cs`, `Config/ConfigReader.cs`

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
