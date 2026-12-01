using FirstTests.Core;
using FirstTests.Data;
using FirstTests.Pages;

namespace FirstTests.Tests;

[Category("Inventory")]
public class InventoryTests : BaseTest
{
    private static IEnumerable<TestCaseData> TuFileSort()
    {
        var i = 0;
        foreach (var c in DuLieuTest.Doc<List<SortCase>>("sort_cases.json"))
        {
            i++;
            yield return new TestCaseData(c)
                .SetName($"SapXep_{i:00}_{c.TenCa}")
                .SetDescription(c.GhiChu);
        }
    }

    [Test]
    [Category("Smoke")]
    public void SanPham_HienThiDuVaHopLe()
    {
        var duLieu = DuLieuTest.Chung;
        var trang  = new LoginPage(driver).DangNhap(duLieu.TaiKhoanChuan);

        var ten = trang.LayDanhSachTen();
        var gia = trang.LayDanhSachGia();

        // Kiểm chặt hơn đếm số lượng: tên không rỗng, giá dương, có đúng sản phẩm cụ thể.
        Assert.Multiple(() =>
        {
            Assert.That(ten, Has.Count.EqualTo(duLieu.SoSanPhamTrenTrang));
            Assert.That(gia, Has.Count.EqualTo(duLieu.SoSanPhamTrenTrang));
            Assert.That(ten, Has.All.Not.Empty);
            Assert.That(gia, Has.All.GreaterThan(0m));
            Assert.That(ten, Does.Contain(duLieu.SanPham[0].Ten));
        });
    }

    [TestCaseSource(nameof(TuFileSort))]
    public void SapXep_TuFileJson(SortCase c)
    {
        var trang = new LoginPage(driver)
            .DangNhap(DuLieuTest.Chung.TaiKhoanChuan)
            .SapXep(c.GiaTri);                       // chaining: ở lại trang -> trả về chính nó

        if (c.TieuChi == "Gia")
        {
            var gia = trang.LayDanhSachGia();
            Assert.That(gia, Has.Count.EqualTo(DuLieuTest.Chung.SoSanPhamTrenTrang));
            Assert.That(gia, c.TangDan ? Is.Ordered.Ascending : Is.Ordered.Descending);
        }
        else
        {
            var ten = trang.LayDanhSachTen();
            Assert.That(ten, Has.Count.EqualTo(DuLieuTest.Chung.SoSanPhamTrenTrang));
            Assert.That(ten, c.TangDan
                ? Is.Ordered.Ascending.Using((IComparer<string>)StringComparer.Ordinal)
                : Is.Ordered.Descending.Using((IComparer<string>)StringComparer.Ordinal));
        }
    }
}
