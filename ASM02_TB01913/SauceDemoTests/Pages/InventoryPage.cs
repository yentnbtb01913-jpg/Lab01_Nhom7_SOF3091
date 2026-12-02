using OpenQA.Selenium;
using SauceDemoTests.Core;

namespace SauceDemoTests.Pages;

/// <summary>Trang danh sách sản phẩm (inventory.html).</summary>
public class InventoryPage : BasePage
{
    private readonly By tieuDe     = By.CssSelector("[data-test='title']");
    private readonly By soTrenGio  = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By lienKetGio = By.CssSelector("[data-test='shopping-cart-link']");
    private static By NutThem(string maSanPham) => By.Id($"add-to-cart-{maSanPham}");

    public InventoryPage(IWebDriver driver) : base(driver) { }

    /// <summary>Chờ trang sản phẩm tải xong. Tài khoản chậm thì truyền số giây chờ lớn hơn.</summary>
    public InventoryPage ChoHienThi(int? soGiay = null)
    {
        var choRieng = new ChoTuongMinh(driver, soGiay ?? SoGiayChoMacDinh);
        choRieng.UrlChua("inventory.html");
        choRieng.HienThi(tieuDe);
        return this;
    }

    public string LayTieuDe() => LayChu(tieuDe);

    /// <summary>Thêm sản phẩm theo mã (vd "sauce-labs-backpack"); ở lại trang này để thao tác tiếp.</summary>
    public InventoryPage ThemVaoGio(string maSanPham)
    {
        Bam(NutThem(maSanPham));
        return this;
    }

    public string LaySoTrenGio() => LayChu(soTrenGio);

    public CartPage MoGioHang()
    {
        Bam(lienKetGio);
        return new CartPage(driver).ChoHienThi();
    }

    /// <summary>
    /// CHỈ dùng cho minh chứng Y3 (ca [Explicit]): đọc tiêu đề NGAY, không chờ,
    /// để thấy lỗi NoSuchElementException khi trang chưa kịp tải.
    /// </summary>
    public string LayTieuDeKhongCho() => driver.FindElement(tieuDe).Text;
}
