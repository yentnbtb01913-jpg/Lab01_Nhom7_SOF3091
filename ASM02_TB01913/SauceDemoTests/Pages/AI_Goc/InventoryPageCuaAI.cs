using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemoTests.Pages.AI_Goc;

/// <summary>
/// Y7 – BẢN GỐC do ChatGPT viết (03/12/2026), GIỮ NGUYÊN logic để chạy đối chứng trong
/// Tests/Y7_DoiChungCodeAITests.cs. Chỉ đổi tên lớp (InventoryPage → InventoryPageCuaAI) và thêm
/// namespace để không trùng với InventoryPage thật. KHÔNG dùng lớp này trong test nghiệp vụ.
/// Lỗi đã phát hiện: gọi driver.FindElement/FindElements trực tiếp (bỏ qua chờ của BasePage),
/// SapXep trả void, FindElements trả danh sách rỗng mà không báo lỗi.
/// </summary>
public class InventoryPageCuaAI : BasePage
{
    private readonly By dropdownSapXep = By.CssSelector("select.product_sort_container");
    private readonly By tenSanPham = By.CssSelector(".inventory_item_name");
    private readonly By giaSanPham = By.CssSelector(".inventory_item_price");

    public InventoryPageCuaAI(IWebDriver driver) : base(driver)
    {
    }

    public void SapXep(string kieu)
    {
        var dropdown = new SelectElement(driver.FindElement(dropdownSapXep));
        dropdown.SelectByText(kieu);
    }

    public List<string> LayDanhSachTen()
    {
        return driver.FindElements(tenSanPham)
            .Select(item => item.Text)
            .ToList();
    }

    public List<decimal> LayDanhSachGia()
    {
        return driver.FindElements(giaSanPham)
            .Select(item => decimal.Parse(
                item.Text.Replace("$", ""),
                CultureInfo.InvariantCulture))
            .ToList();
    }
}
