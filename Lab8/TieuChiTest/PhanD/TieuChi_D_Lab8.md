# TIÊU CHÍ PHẦN D – LAB 8

**Tên:** CI với GitHub Actions  
**Trọng số:** 20%  
**Nguồn:** `Lab8/DeBai.pdf` — mục 2, Phần D.

## Nguyên văn đề

```text
Phần D — CI với GitHub Actions (20%)
  ● Tạo .github/workflows/tests.yml chạy khi push và khi có pull_request vào main.
  ● Workflow phải đang XANH ở lần chạy gần nhất.
  ● Chứng minh CI hoạt động: cố tình làm 1 ca test SAI → push → chụp ảnh workflow ĐỎ và log lỗi → sửa lại cho xanh.
  ● Gắn huy hiệu trạng thái (badge) lên đầu README.
```

## Bài làm và trạng thái

- [x] **D1:** .github/workflows/tests.yml ở gốc repo: push + pull_request vào master/main; trx + artifact.
- [ ] **D2:** Lượt chạy gần nhất trên master XANH (ảnh D01).
- [ ] **D3:** Nhánh test/demo-ci-do: sửa sai 1 ca → ĐỎ (D02, D03 log) → sửa → XANH (D04).
- [x] **D4:** Badge ở đầu README gốc và Lab8/README.md (ảnh D05 khi đã passing).

## Tệp liên quan / minh chứng

- `.github/workflows/tests.yml`
- `ci.runsettings`
- `screenshots/minhchung/D01..D05`

**Chú ý:** `[x]` = đã có trong mã/tài liệu; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
