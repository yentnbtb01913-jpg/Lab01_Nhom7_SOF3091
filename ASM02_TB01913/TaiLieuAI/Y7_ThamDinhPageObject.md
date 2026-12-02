# Y7 – AI VIẾT PAGE OBJECT / TEST METHOD VÀ CHECKLIST THẨM ĐỊNH 6 ĐIỂM

**AI:** ChatGPT, cùng cuộc trò chuyện với bộ test case (03/12/2026).
**Chủ ý khi viết prompt:** KHÔNG đưa locator và KHÔNG nhắc "không dùng Thread.Sleep" – để xem AI tự làm thế nào (có bịa locator, có ngủ cố định, Assert có đúng nghiệp vụ không).

## 1. Prompt đã gửi

```text
Tôi có framework C# NUnit + Selenium 4 theo Page Object Model:
- BasePage (abstract) có sẵn các hàm protected kèm chờ tường minh: Tim(By), Bam(By), Nhap(By, string), LayChu(By), ChoUrl(string); có field protected driver.
- InventoryPage : BasePage là trang Products của https://www.saucedemo.com/.
- BaseTest lo tạo/đóng driver và mở trang; test kế thừa BaseTest và dùng new LoginPage(driver).DangNhap(user, pass), hàm này trả về InventoryPage.
Hãy viết:
1) Các method bổ sung cho InventoryPage: SapXep(string kieu) chọn kiểu sắp xếp trên ô dropdown; LayDanhSachTen() trả List<string> tên sản phẩm theo thứ tự đang hiển thị; LayDanhSachGia() trả List<decimal> giá sản phẩm.
2) Một test NUnit dùng [TestCase] kiểm tra đủ 4 kiểu sắp xếp.
Chỉ trả về code C#.
```

## 2. Câu trả lời nguyên văn của AI

Dán đúng như bản copy từ ChatGPT (định dạng xuống dòng bị dồn khi copy, nội dung giữ nguyên):

```csharp
KẾT QUẢ:
using System.Collections.Generic;using System.Globalization;using System.Linq;using OpenQA.Selenium;using OpenQA.Selenium.Support.UI;
public class InventoryPage : BasePage{
    private readonly By dropdownSapXep = By.CssSelector("select.product_sort_container");
    private readonly By tenSanPham = By.CssSelector(".inventory_item_name");
    private readonly By giaSanPham = By.CssSelector(".inventory_item_price");
 
    public InventoryPage(IWebDriver driver) : base(driver)
    {
    }
 
    public void SapXep(string kieu)
    {
        var dropdown = new SelectElement(driver.FindElement(dropdownSapXep));
        dropdown.SelectByText(kieu);
    }
 
    public List < string > LayDanhSachTen()
    {
        return driver.FindElements(tenSanPham)
            .Select(item => item.Text)
            .ToList();
    }
 
    public List < decimal > LayDanhSachGia()
    {
        return driver.FindElements(giaSanPham)
            .Select(item => decimal.Parse(
                item.Text.Replace("$", ""),
                CultureInfo.InvariantCulture))
            .ToList();
    }}
Khúc 2:
using System.Collections.Generic;using System.Linq;using NUnit.Framework;
public class InventorySortTests : BaseTest{
    [TestCase("Name (A to Z)", true, false)]
    [TestCase("Name (Z to A)", false, false)]
    [TestCase("Price (low to high)", true, true)]
    [TestCase("Price (high to low)", false, true)]
    public void SapXepSanPham_HienThiDungThuTu(
        string kieuSapXep,
        bool tangDan,
        bool sapXepTheoGia)
    {
        InventoryPage inventoryPage = new LoginPage(driver)
            .DangNhap("standard_user", "secret_sauce");
 
        inventoryPage.SapXep(kieuSapXep);
 
        if (sapXepTheoGia) {
            List < decimal > thucTe = inventoryPage.LayDanhSachGia();
 
            List < decimal > mongDoi = tangDan
                ? thucTe.OrderBy(gia => gia).ToList()
                : thucTe.OrderByDescending(gia => gia).ToList();
 
            Assert.That(thucTe, Is.EqualTo(mongDoi));
        }
        else {
            List < string > thucTe = inventoryPage.LayDanhSachTen();
 
            List < string > mongDoi = tangDan
                ? thucTe.OrderBy(ten => ten).ToList()
                : thucTe.OrderByDescending(ten => ten).ToList();
 
            Assert.That(thucTe, Is.EqualTo(mongDoi));
        }
    }}
```

Bản gốc này được giữ lại (chỉ đổi tên lớp và thêm namespace) trong `SauceDemoTests/Pages/AI_Goc/InventoryPageCuaAI.cs` để chạy đối chứng.

## 3. Checklist thẩm định 6 điểm

| # | Tiêu chí | Kết quả với code AI | Cách kiểm tra |
|---|---|---|---|
| 1 | **Locator có thật** trên trang | ✅ Đạt – `select.product_sort_container`, `.inventory_item_name`, `.inventory_item_price` đều có thật (AI đoán đúng vì đây là class phổ biến của SauceDemo). | F12 → Elements → Ctrl+F từng selector, mỗi cái khớp phần tử thật (ảnh Y7.4). |
| 2 | **Không Thread.Sleep, dùng chờ tường minh** của framework | ❌ Không đạt – không có Thread.Sleep, nhưng AI gọi thẳng `driver.FindElement` / `driver.FindElements`, **bỏ qua** `Tim` / `Bam` của BasePage mà prompt đã nêu. `FindElements` không chờ: trang chưa có sản phẩm thì trả danh sách rỗng, không báo lỗi. | Đọc code + chạy `Y7_DoiChungCodeAITests.AI_Goc_TrangKhongCoSanPham_VanPassed`. |
| 3 | **Đúng chuẩn POM** của framework | ⚠ Đạt một phần – locator là field private, test không chạm locator; nhưng `SapXep` trả `void` nên mất kiểu viết nối chuỗi (chaining) mà các Page khác đang dùng. | So với `LoginPage`, `CartPage`… |
| 4 | **Assert đúng nghiệp vụ** | ❌ **SAI** – xem `Y7_BatAISai.md`. AI lấy danh sách trên trang, tự sắp xếp lại rồi so với chính nó: (a) ca A→Z vẫn xanh dù không hề sắp xếp vì trang mặc định đã A→Z; (b) danh sách rỗng vẫn xanh; (c) không kiểm đủ 6 sản phẩm, không kiểm sản phẩm đầu/cuối. | Chạy 2 ca đối chứng [Explicit] → đều **Passed** trong khi lẽ ra phải rớt. |
| 5 | **Dữ liệu tách khỏi code** (Y5) | ❌ Không đạt – viết cứng `"standard_user", "secret_sauce"` và chữ hiển thị "Name (A to Z)"… trong test. | Tìm chuỗi trong code. |
| 6 | **Build và chạy thật** | ⚠ Code AI không có namespace nên phải bổ sung mới build được; chạy được nhưng **xanh giả** (điểm 4). Bản đã sửa: xem kết quả chạy trong `TieuChiTest/Y7`. | dotnet build / dotnet test. |

**Kết luận:** 1 đạt, 2 đạt một phần, 3 không đạt → **không dùng nguyên văn**, phải SỬA trước khi đưa vào framework.

## 4. Bản đã sửa (đưa vào framework)

| Code AI | Bản đã sửa | Vì sao |
|---|---|---|
| `driver.FindElement(...)` trong `SapXep` | `Tim(oSapXep)` (chờ tường minh của BasePage) | Đúng chuẩn framework, không đọc phần tử khi chưa sẵn sàng. |
| `driver.FindElements(...)` trả rỗng im lặng | `Tim(...)` chờ có ít nhất 1 sản phẩm rồi mới đọc | Trang không có sản phẩm thì **rớt** thay vì xanh giả. |
| `SelectByText("Name (A to Z)")` | `SelectByValue("az")`, giá trị lấy từ `Data/sort_cases.json` | Value ổn định hơn chữ hiển thị; dữ liệu tách khỏi code. |
| `void SapXep` | `InventoryPage SapXep` | Giữ chaining như các Page khác. |
| Assert so danh sách với chính nó | So với **danh sách mong đợi viết sẵn** trong `test_data.json` + đủ 6 sản phẩm + đúng sản phẩm đầu/cuối | Kỳ vọng độc lập với kết quả trên trang. |
| Chọn thẳng kiểu cần kiểm | Chọn **kiểu khác trước** (`ChonTruoc`) rồi mới chọn kiểu cần kiểm | Ca A→Z không còn trùng mặc định. |
| `"standard_user", "secret_sauce"` | `DuLieuTest.Chung.TaiKhoanChuan` | Chuẩn Data-Driven Y5. |
