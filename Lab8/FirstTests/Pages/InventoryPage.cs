using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FirstTests.Pages;

public class InventoryPage : TrangDaDangNhap
{
    private readonly By tieuDe     = By.ClassName("title");
    private readonly By tenSanPham = By.ClassName("inventory_item_name");
    private readonly By giaSanPham = By.ClassName("inventory_item_price");
    private readonly By combo      = By.ClassName("product_sort_container");
    private readonly By lienKetGio = By.ClassName("shopping_cart_link");

    // Nút "Add to cart" / "Remove" của MỘT sản phẩm — id do saucedemo sinh theo mã sản phẩm.
    private static By NutThem(string maSanPham) => By.Id($"add-to-cart-{maSanPham}");
    private static By NutBo(string maSanPham)   => By.Id($"remove-{maSanPham}");

    public InventoryPage(IWebDriver d) : base(d) { }

    /// <summary>
    /// Đang ở trang sản phẩm hay không. Hàm trả bool phải trả lời được cả KHÔNG:
    /// LoginPage.DangNhap đã chờ xong kết quả, nên ở đây chỉ cần kiểm tra, không chờ hết timeout.
    /// </summary>
    public bool DaHienThi()
    {
        if (!driver.Url.Contains("inventory.html", StringComparison.OrdinalIgnoreCase)) return false;
        // Đã đúng URL: chờ ngắn cho tiêu đề "Products" vẽ xong.
        return ChoHieuUng(d =>
        {
            var ds = d.FindElements(tieuDe);
            return ds.Count > 0 && ds[0].Text.Trim() == "Products";
        });
    }

    public List<string> LayDanhSachTen() => DocDanhSachChu(tenSanPham);

    /// <summary>InvariantCulture BẮT BUỘC: máy vi-VN đọc "29.99" thành 2999 mà KHÔNG báo lỗi.</summary>
    public List<decimal> LayDanhSachGia() =>
        DocDanhSachChu(giaSanPham)
            .Select(t => decimal.Parse(t.Replace("$", ""), CultureInfo.InvariantCulture))
            .ToList();

    /// <summary>Chọn kiểu sắp xếp (az | za | lohi | hilo). Ở lại trang -> trả về chính nó.</summary>
    public InventoryPage SapXep(string giaTri)
    {
        new SelectElement(TimCoTheClick(combo)).SelectByValue(giaTri);
        // Chờ React áp dụng xong lựa chọn rồi mới cho đọc danh sách.
        wait.Until(d => new SelectElement(d.FindElement(combo)).SelectedOption
                            .GetDomProperty("value") == giaTri);
        return this;
    }

    /// <summary>Thêm 1 sản phẩm. Hiệu ứng chứng minh click đã ăn: nút đổi thành "Remove".</summary>
    public InventoryPage ThemVaoGio(string maSanPham)
    {
        ClickChoDenKhi(NutThem(maSanPham), d => d.FindElements(NutBo(maSanPham)).Count > 0);
        return this;
    }

    /// <summary>Mở giỏ hàng. Hiệu ứng: URL đã sang trang giỏ.</summary>
    public CartPage MoGioHang()
    {
        ClickChoDenKhi(lienKetGio, d => d.Url.Contains("cart.html", StringComparison.OrdinalIgnoreCase));
        return new CartPage(driver);    // trả về TRANG TIẾP THEO
    }
}
