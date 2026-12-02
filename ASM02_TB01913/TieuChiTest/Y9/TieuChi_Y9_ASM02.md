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
- [ ] **Y9.4:** Workflow XANH ở lần chạy gần nhất (chờ chạy).
- [ ] **Y9.5:** Nâng cao – cố tình làm 1 test sai → CI đỏ, đọc log → sửa → CI xanh (chờ làm).
- [ ] **Y9.6:** Badge trạng thái CI ở đầu README (làm ở Y10).

## Tệp liên quan / minh chứng

- `.github/workflows/tests.yml`
- `ASM02_TB01913/ci.runsettings`
- `SauceDemoTests/Core/DriverFactory.cs`, `Config/ConfigReader.cs`

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
