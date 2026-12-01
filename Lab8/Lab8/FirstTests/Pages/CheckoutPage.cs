using System.Globalization;
using System.Text.RegularExpressions;
using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>Số tiền đọc được ở trang Overview. Page trả DỮ LIỆU, không trả IWebElement.</summary>
public sealed record TongKetDonHang(List<decimal> GiaTungMon, decimal TamTinh, decimal Thue, decimal Tong);

/// <summary>Luồng thanh toán 3 bước: Your Information → Overview → Complete.</summary>
public class CheckoutPage : BasePage
{
    // Bước 1 — Your Information
    private readonly By oTen        = By.Id("first-name");
    private readonly By oHo         = By.Id("last-name");
    private readonly By oMaBuuChinh = By.Id("postal-code");
    private readonly By nutContinue = By.Id("continue");
    private readonly By nutCancel   = By.Id("cancel");
    private readonly By loi         = By.CssSelector("h3[data-test='error']");
    // Bước 2 — Overview
    private readonly By giaTungMon  = By.CssSelector(".cart_item .inventory_item_price");
    private readonly By tamTinh     = By.ClassName("summary_subtotal_label");
    private readonly By thue        = By.ClassName("summary_tax_label");
    private readonly By tong        = By.ClassName("summary_total_label");
    private readonly By nutFinish   = By.Id("finish");
    // Bước 3 — Complete
    private readonly By thongBaoHoanTat = By.CssSelector("h2.complete-header");

    private static readonly Regex SoTien = new(@"\$([0-9]+(?:\.[0-9]+)?)", RegexOptions.Compiled);

    public CheckoutPage(IWebDriver d) : base(d) { }

    /// <summary>
    /// Nhập thông tin rồi bấm Continue. Ô nào dữ liệu rỗng thì để trống (ca lỗi).
    /// Hiệu ứng hợp lệ có HAI khả năng: sang Overview, HOẶC hiện lỗi thiếu trường.
    /// </summary>
    public CheckoutPage NhapThongTin(string ten, string ho, string maBuuChinh)
    {
        NhapChu(oTen, ten);
        NhapChu(oHo, ho);
        NhapChu(oMaBuuChinh, maBuuChinh);
        ClickChoDenKhi(nutContinue,
            d => d.Url.Contains("checkout-step-two", StringComparison.OrdinalIgnoreCase)
                 || d.FindElements(loi).Count > 0);
        return this;
    }

    public string LayThongBaoLoi() => DocChu(loi);

    /// <summary>Bấm Cancel ở bước nhập thông tin. Hiệu ứng: quay về giỏ hàng.</summary>
    public CartPage HuyVeGioHang()
    {
        ClickChoDenKhi(nutCancel, d => d.Url.Contains("cart.html", StringComparison.OrdinalIgnoreCase));
        return new CartPage(driver);
    }

    /// <summary>Đọc giá từng món, Item total, Tax, Total ở trang Overview.</summary>
    public TongKetDonHang LayTongKet()
    {
        Tim(tong);   // chờ trang Overview hiển thị xong
        var gia = DocDanhSachChu(giaTungMon).Select(DocSoTien).ToList();
        return new TongKetDonHang(gia, DocSoTien(DocChu(tamTinh)), DocSoTien(DocChu(thue)), DocSoTien(DocChu(tong)));
    }

    /// <summary>Bấm Finish. Hiệu ứng: sang trang hoàn tất; trả về thông báo trên trang đó.</summary>
    public string HoanTatVaLayThongBao()
    {
        ClickChoDenKhi(nutFinish,
            d => d.Url.Contains("checkout-complete", StringComparison.OrdinalIgnoreCase));
        return DocChu(thongBaoHoanTat);
    }

    /// <summary>"Item total: $39.98" -> 39.98 (InvariantCulture để không đọc sai dấu chấm).</summary>
    private static decimal DocSoTien(string chu)
    {
        var m = SoTien.Match(chu);
        if (!m.Success) throw new FormatException($"Không đọc được số tiền trong chuỗi: '{chu}'");
        return decimal.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
    }
}
