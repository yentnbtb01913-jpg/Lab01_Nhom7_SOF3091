# Y7 – PROMPT, CÂU TRẢ LỜI CỦA AI VÀ BẢNG CHỌN LỌC GIỮ / BỎ / SỬA

**Tính năng:** Sắp xếp sản phẩm trên trang Products – https://www.saucedemo.com/
**AI sử dụng:** ChatGPT (chatgpt.com), ngày 03/12/2026 – người gửi prompt: Trần Nguyễn Bình Yên (TB01913).
**Nguyên tắc:** AI soạn, người duyệt. Câu trả lời của AI dán **nguyên văn**, không sửa; mọi kỳ vọng được đối chiếu với trang thật trước khi đưa vào code.

## 1. Prompt đã gửi

```text
Bạn là QA Automation Engineer. Website https://www.saucedemo.com/ (đăng nhập standard_user / secret_sauce).
Tính năng cần kiểm thử: SẮP XẾP SẢN PHẨM trên trang Products. Ô chọn sắp xếp có 4 lựa chọn: Name (A to Z), Name (Z to A), Price (low to high), Price (high to low).
Hãy sinh bộ test case cho tính năng này, tối thiểu 12 ca, gồm ca thường, ca biên và ca lỗi.
Trình bày bảng Markdown với các cột: ID | Kịch bản | Dữ liệu / Các bước | Kết quả mong đợi | Loại (Thường/Biên/Lỗi).
Không viết code.
```

## 2. Câu trả lời nguyên văn của AI (16 ca)

| ID | Kịch bản | Dữ liệu / Các bước | Kết quả mong đợi | Loại (Thường/Biên/Lỗi) |
|---|---|---|---|---|
| SORT-01 | Sắp xếp tên sản phẩm A–Z mặc định | Đăng nhập `standard_user / secret_sauce`; vào trang Products | Dropdown mặc định hiển thị **Name (A to Z)**; danh sách sản phẩm được xếp theo tên tăng dần. | Thường |
| SORT-02 | Chọn sắp xếp tên A–Z | Chọn **Name (A to Z)** từ dropdown | Tất cả sản phẩm hiển thị theo thứ tự chữ cái tăng dần; không thiếu hoặc trùng sản phẩm. | Thường |
| SORT-03 | Chọn sắp xếp tên Z–A | Chọn **Name (Z to A)** | Tất cả sản phẩm hiển thị theo thứ tự chữ cái giảm dần; số lượng sản phẩm không đổi. | Thường |
| SORT-04 | Chọn sắp xếp giá thấp đến cao | Chọn **Price (low to high)** | Giá sản phẩm được hiển thị theo thứ tự tăng dần; sản phẩm rẻ nhất đứng đầu. | Thường |
| SORT-05 | Chọn sắp xếp giá cao đến thấp | Chọn **Price (high to low)** | Giá sản phẩm được hiển thị theo thứ tự giảm dần; sản phẩm đắt nhất đứng đầu. | Thường |
| SORT-06 | Chuyển đổi liên tiếp giữa các kiểu sắp xếp | Lần lượt chọn A–Z → Z–A → Giá tăng dần → Giá giảm dần | Mỗi lần chọn, danh sách cập nhật đúng theo lựa chọn hiện tại, không cần tải lại trang thủ công. | Thường |
| SORT-07 | Quay lại lựa chọn mặc định | Chọn **Price (high to low)**, sau đó chọn lại **Name (A to Z)** | Danh sách quay về đúng thứ tự A–Z; dropdown phản ánh lựa chọn hiện tại. | Thường |
| SORT-08 | Kiểm tra phần tử đầu/cuối khi sắp xếp theo giá tăng dần | Chọn **Price (low to high)**; đối chiếu giá phần tử đầu và cuối | Phần tử đầu có giá nhỏ nhất, phần tử cuối có giá lớn nhất; mọi giá ở vị trí sau lớn hơn hoặc bằng vị trí trước. | Biên |
| SORT-09 | Kiểm tra phần tử đầu/cuối khi sắp xếp theo giá giảm dần | Chọn **Price (high to low)**; đối chiếu giá phần tử đầu và cuối | Phần tử đầu có giá lớn nhất, phần tử cuối có giá nhỏ nhất; mọi giá ở vị trí sau nhỏ hơn hoặc bằng vị trí trước. | Biên |
| SORT-10 | Bảo toàn giỏ hàng khi đổi thứ tự | Thêm một sản phẩm vào giỏ; lần lượt đổi các kiểu sắp xếp | Sản phẩm đã thêm vẫn nằm trong giỏ; badge số lượng giỏ không thay đổi; chỉ thứ tự hiển thị sản phẩm thay đổi. | Biên |
| SORT-11 | Bảo toàn số lượng sản phẩm sau khi sắp xếp | Ghi nhận số lượng sản phẩm ban đầu; chọn từng tùy chọn sắp xếp | Số lượng sản phẩm trước và sau mỗi lần sắp xếp giống nhau; không có sản phẩm bị mất hoặc xuất hiện thêm. | Biên |
| SORT-12 | Làm mới trang sau khi chọn sắp xếp | Chọn một tùy chọn không mặc định, ví dụ **Price (low to high)**; làm mới trang | Trang tải thành công, không lỗi; thứ tự và/hoặc lựa chọn hiển thị tuân theo hành vi thiết kế đã thống nhất (mặc định hoặc được lưu phiên). | Biên |
| SORT-13 | Kiểm tra chỉ có bốn lựa chọn hợp lệ | Mở dropdown sắp xếp | Dropdown chỉ có đúng 4 lựa chọn: Name (A to Z), Name (Z to A), Price (low to high), Price (high to low); không có lựa chọn rỗng hay không hợp lệ. | Lỗi |
| SORT-14 | Thao tác khi dropdown không tải hoặc không thể chọn | Mô phỏng lỗi tải giao diện/mạng khiến dropdown không hiển thị hoặc bị vô hiệu hóa | Ứng dụng không bị treo; không hiển thị danh sách sai thứ tự; lỗi được xử lý rõ ràng theo thiết kế hoặc người dùng vẫn có thể tải lại trang an toàn. | Lỗi |
| SORT-15 | Kiểm tra lỗi dữ liệu giá không hợp lệ | Mô phỏng dữ liệu sản phẩm có giá rỗng, ký tự không phải số hoặc định dạng tiền tệ lỗi; chọn sắp xếp theo giá | Ứng dụng không văng lỗi giao diện; các giá hợp lệ vẫn được xử lý nhất quán, dữ liệu lỗi được xử lý theo quy tắc thiết kế và không làm sai thứ tự toàn bộ danh sách. | Lỗi |
| SORT-16 | Kiểm tra lỗi dữ liệu tên không hợp lệ | Mô phỏng tên sản phẩm rỗng, trùng lặp hoặc chứa ký tự đặc biệt; chọn A–Z và Z–A | Ứng dụng không văng lỗi; kết quả sắp xếp nhất quán theo quy tắc đã định nghĩa; không mất sản phẩm hoặc hiển thị bản ghi lỗi bất thường. | Lỗi |

## 3. Bảng chọn lọc GIỮ / BỎ / SỬA

| ID | Quyết định | Lý do | Thành ca nào trong framework |
|---|---|---|---|
| SORT-01 | **GIỮ** | Đúng hành vi mặc định của trang, kiểm được bằng Assert rõ ràng (ô chọn = Name (A to Z) và tên đúng thứ tự). | `Y7_SapXepTests.SapXep_MacDinh_LaTenAZ` |
| SORT-02 | **SỬA** | Thứ tự A→Z **trùng với thứ tự mặc định** nên "chọn A→Z rồi kiểm A→Z" không chứng minh được gì: dù chức năng sắp xếp hỏng, ca vẫn xanh. Sửa: chọn Z→A trước rồi mới chọn A→Z; kết quả mong đợi so với danh sách tên viết sẵn trong `test_data.json`. | `SapXep_TheoKieu` – ca `SapXep_01_TenAZ` |
| SORT-03 | **GIỮ** (bổ sung kỳ vọng cụ thể) | Kỳ vọng "giảm dần" được ghi cụ thể: đầu = Test.allTheThings() T-Shirt (Red), cuối = Sauce Labs Backpack. | `SapXep_02_TenZA` |
| SORT-04 | **SỬA** | "Sản phẩm rẻ nhất đứng đầu" chưa đủ cụ thể để Assert. Sửa: đầu = Sauce Labs Onesie ($7.99), cuối = Sauce Labs Fleece Jacket ($49.99), giá tăng dần. | `SapXep_03_GiaThapDenCao` |
| SORT-05 | **SỬA** | Như SORT-04: đầu = Sauce Labs Fleece Jacket, cuối = Sauce Labs Onesie, giá giảm dần. | `SapXep_04_GiaCaoDenThap` |
| SORT-06 | **GIỮ** | Chuyển liên tiếp 4 kiểu, mỗi lần kiểm đúng sản phẩm đầu – bắt được lỗi "lần chọn sau không cập nhật". | `SapXep_DoiLienTiep_GioHangGiuNguyen` |
| SORT-07 | **BỎ** (gộp) | Trùng ý với SORT-02 đã sửa (chọn kiểu khác rồi quay về A→Z) và SORT-06. | — |
| SORT-08 | **BỎ** (gộp) | Trùng SORT-04; kiểm đầu/cuối đã gộp vào SORT-04. Ngoài ra AI xếp vào loại **Biên** là sai – đây là ca thường. | gộp vào `SapXep_03_GiaThapDenCao` |
| SORT-09 | **BỎ** (gộp) | Trùng SORT-05, cùng lý do như SORT-08. | gộp vào `SapXep_04_GiaCaoDenThap` |
| SORT-10 | **GIỮ** | Ca biên có giá trị: đổi thứ tự không được làm mất sản phẩm trong giỏ. | `SapXep_DoiLienTiep_GioHangGiuNguyen` (badge giỏ = 1 sau mỗi lần đổi) |
| SORT-11 | **SỬA** (gộp) | Đúng ý nhưng không cần ca riêng: thành Assert chung "đủ 6 sản phẩm" trong mọi ca sắp xếp. | `SapXep_TheoKieu` (Assert `Has.Count.EqualTo(6)`) |
| SORT-12 | **BỎ** | Kết quả mong đợi **mơ hồ** ("tuân theo hành vi thiết kế đã thống nhất (mặc định hoặc được lưu phiên)") – không có tiêu chí đúng/sai để viết Assert. | — |
| SORT-13 | **SỬA** | Nội dung tốt nhưng **phân loại sai**: kiểm tra danh sách lựa chọn là ca thường/giao diện, không phải ca "Lỗi". | `SapXep_CoDungBonLuaChon` |
| SORT-14 | **BỎ** | Đòi "mô phỏng lỗi tải giao diện/mạng" – SauceDemo là trang demo công khai, test UI không điều khiển được mạng/máy chủ; kỳ vọng cũng mơ hồ ("theo thiết kế"). | — |
| SORT-15 | **BỎ** | Đòi "mô phỏng dữ liệu giá rỗng / sai định dạng" – không có cách đưa dữ liệu lỗi vào trang demo (không có API hay cơ sở dữ liệu để sửa). Không thực thi được. | — |
| SORT-16 | **BỎ** | Tương tự SORT-15 cho tên sản phẩm: không tạo được dữ liệu lỗi trên trang thật. | — |

**Tổng kết:** GIỮ 4 · SỬA 5 · BỎ 7 (lý do loại: 3 ca trùng lặp, 1 ca kỳ vọng mơ hồ, 3 ca không thực thi được trên trang demo).
Từ 16 ca của AI còn lại **7 test chạy thật** (1 + 4 ca dữ liệu + 1 + 1) trong `Tests/Y7_SapXepTests.cs`.

## 4. Điều AI bỏ sót (người phát hiện khi đối chiếu trang thật)

- **Ca biên thật:** trang có **2 sản phẩm cùng giá $15.99** (Sauce Labs Bolt T-Shirt và Test.allTheThings() T-Shirt (Red)). AI ghi "mọi giá ở vị trí sau lớn hơn **hoặc bằng**" nhưng không nêu ra trường hợp bằng nhau này. Test của framework dùng `Is.Ordered` (cho phép bằng nhau) và không ép thứ tự giữa 2 sản phẩm cùng giá.
- **Vấn đề "trùng mặc định"** ở SORT-02 (xem bảng) – AI không nhận ra ca A→Z không chứng minh được gì.
