using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemoTests.Core;

namespace SauceDemoTests.Pages;

/// <summary>Trang danh sách sản phẩm (inventory.html).</summary>
public class InventoryPage : BasePage
{
    private readonly By tieuDe     = By.CssSelector("[data-test='title']");
    private readonly By soTrenGio  = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By lienKetGio = By.CssSelector("[data-test='shopping-cart-link']");
    private static By NutThem(string maSanPham) => By.Id($"add-to-cart-{maSanPham}");

    // Y7 – sắp xếp (bản đã thẩm định từ code AI: giữ locator AI đưa ra cho ô chọn vì đã đối chiếu
    // đúng trên trang thật; tên và giá dùng data-test như các Page khác).
    private readonly By oSapXep      = By.CssSelector("select.product_sort_container");
    private readonly By tenTungMon   = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By giaTungMon   = By.CssSelector("[data-test='inventory-item-price']");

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

    /// <summary>Y7 – Chọn kiểu sắp xếp theo VALUE của ô chọn (az | za | lohi | hilo), ổn định hơn chọn theo chữ hiển thị.</summary>
    public InventoryPage SapXep(string giaTri)
    {
        new SelectElement(Tim(oSapXep)).SelectByValue(giaTri);
        return this;
    }

    /// <summary>Chữ của lựa chọn đang được chọn trên ô sắp xếp.</summary>
    public string LayKieuDangChon() => new SelectElement(Tim(oSapXep)).SelectedOption.Text.Trim();

    /// <summary>Toàn bộ lựa chọn trong ô sắp xếp (theo thứ tự hiển thị).</summary>
    public List<string> LayCacLuaChonSapXep() =>
        new SelectElement(Tim(oSapXep)).Options.Select(o => o.Text.Trim()).ToList();

    /// <summary>Tên sản phẩm theo thứ tự đang hiển thị. CHỜ có ít nhất 1 sản phẩm trước khi đọc → không bao giờ trả danh sách rỗng "im lặng".</summary>
    public List<string> LayDanhSachTen()
    {
        Tim(tenTungMon);
        return driver.FindElements(tenTungMon).Select(e => e.Text.Trim()).ToList();
    }

    /// <summary>Giá sản phẩm (decimal) theo thứ tự đang hiển thị, cũng chờ có sản phẩm trước khi đọc.</summary>
    public List<decimal> LayDanhSachGia()
    {
        Tim(giaTungMon);
        return driver.FindElements(giaTungMon)
            .Select(e => decimal.Parse(e.Text.Trim().TrimStart('$'), CultureInfo.InvariantCulture))
            .ToList();
    }
}
