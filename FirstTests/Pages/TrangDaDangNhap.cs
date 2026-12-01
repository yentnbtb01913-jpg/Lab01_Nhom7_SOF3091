using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>
/// Phần đầu trang (header) dùng chung cho mọi trang SAU khi đăng nhập:
/// biểu tượng giỏ hàng có số lượng và menu có nút Logout.
/// Viết một lần ở đây, InventoryPage và CartPage kế thừa — không lặp code (DRY).
/// </summary>
public abstract class TrangDaDangNhap : BasePage
{
    private readonly By soTrenGio  = By.ClassName("shopping_cart_badge");
    private readonly By nutMenu    = By.Id("react-burger-menu-btn");
    private readonly By khungMenu  = By.ClassName("bm-menu-wrap");
    private readonly By nutDangXuat = By.Id("logout_sidebar_link");
    private readonly By nutLogin   = By.Id("login-button");

    protected TrangDaDangNhap(IWebDriver d) : base(d) { }

    /// <summary>Số hiển thị trên giỏ hàng; giỏ trống thì saucedemo ẩn hẳn con số -> trả 0.</summary>
    public int SoLuongTrenGio()
    {
        var ds = driver.FindElements(soTrenGio);
        return ds.Count == 0 ? 0 : int.Parse(ds[0].Text.Trim());
    }

    /// <summary>Mở menu rồi bấm Logout. Hiệu ứng: quay về trang có nút Login.</summary>
    public LoginPage DangXuat()
    {
        // Hiệu ứng mở menu: khung menu chuyển aria-hidden="false",
        // hoặc link Logout đã trượt vào trong màn hình (toạ độ X không âm).
        ClickChoDenKhi(nutMenu, d =>
        {
            var khung = d.FindElements(khungMenu);
            if (khung.Count > 0 && khung[0].GetDomAttribute("aria-hidden") == "false") return true;
            var link = d.FindElements(nutDangXuat);
            return link.Count > 0 && link[0].Displayed && link[0].Location.X >= 0;
        });
        ClickChoDenKhi(nutDangXuat, d => d.FindElements(nutLogin).Count > 0);
        return new LoginPage(driver);
    }
}
