using SauceDemoTests.Core;
using SauceDemoTests.Data;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y7 – Test sắp xếp sản phẩm, viết từ đề xuất của ChatGPT SAU KHI thẩm định
/// (xem TaiLieuAI/Y7_PromptVaBangChonLoc.md và Y7_ThamDinhPageObject.md).
/// Khác bản AI: (1) dữ liệu mong đợi lấy từ JSON, KHÔNG suy ra từ chính kết quả trên trang;
/// (2) luôn chọn một kiểu KHÁC trước để trang phải đổi thứ tự thật; (3) kiểm đủ 6 sản phẩm.
/// </summary>
[TestFixture]
public class Y7_SapXepTests : BaseTest
{
    private static DuLieuChung D => DuLieuTest.Chung;

    private static IEnumerable<TestCaseData> CacKieuSapXep() =>
        DuLieuTest.CaSapXep.Select(ca => new TestCaseData(ca)
            .SetName($"SapXep_{ca.TenCa}")
            .SetDescription($"Loại ca: {ca.Loai}"));

    private InventoryPage DangNhap() =>
        new LoginPage(driver)
            .DangNhap(D.TaiKhoanChuan.Username, D.TaiKhoanChuan.Password)
            .ChoHienThi();

    /// <summary>SORT-01 (GIỮ): vào trang Products thì ô chọn mặc định là Name (A to Z) và danh sách đúng A→Z.</summary>
    [Test]
    public void SapXep_MacDinh_LaTenAZ()
    {
        var trang = DangNhap();

        Assert.Multiple(() =>
        {
            Assert.That(trang.LayKieuDangChon(), Is.EqualTo(D.SapXep.MacDinh));
            Assert.That(trang.LayDanhSachTen(), Is.EqualTo(D.SapXep.TenTheoAZ));
        });
    }

    /// <summary>SORT-02…05, 08, 09, 11 (GIỮ + SỬA + GỘP): mỗi kiểu sắp xếp, dữ liệu trong Data/sort_cases.json.</summary>
    [TestCaseSource(nameof(CacKieuSapXep))]
    public void SapXep_TheoKieu(CaSapXep ca)
    {
        var trang = DangNhap()
            .SapXep(ca.ChonTruoc)   // đổi sang kiểu khác trước → kiểu cần kiểm buộc trang phải sắp lại thật
            .SapXep(ca.GiaTri);

        var ten = trang.LayDanhSachTen();
        var gia = trang.LayDanhSachGia();
        TestContext.Out.WriteLine($"[{ca.Loai}] {ca.Nhan}: " + string.Join(" | ", ten.Zip(gia, (t, g) => $"{t} ${g}")));

        Assert.Multiple(() =>
        {
            Assert.That(trang.LayKieuDangChon(), Is.EqualTo(ca.Nhan));
            Assert.That(ten, Has.Count.EqualTo(D.SapXep.SoSanPham), "Không được mất hoặc thêm sản phẩm khi sắp xếp.");
            Assert.That(ten.First(), Is.EqualTo(ca.DauTien));
            Assert.That(ten.Last(), Is.EqualTo(ca.CuoiCung));

            if (ca.TieuChi == "Ten")
            {
                var mongDoi = ca.TangDan ? D.SapXep.TenTheoAZ : Enumerable.Reverse(D.SapXep.TenTheoAZ).ToList();
                Assert.That(ten, Is.EqualTo(mongDoi), "Thứ tự tên phải khớp danh sách mong đợi trong test_data.json.");
            }
            else
            {
                // Có 2 sản phẩm cùng giá $15.99 (ca biên AI bỏ sót) → dùng Is.Ordered (cho phép bằng nhau).
                Assert.That(gia, ca.TangDan ? Is.Ordered.Ascending : Is.Ordered.Descending);
            }
        });
    }

    /// <summary>SORT-13 (SỬA phân loại Lỗi → Thường): ô chọn có đúng 4 lựa chọn theo thứ tự.</summary>
    [Test]
    public void SapXep_CoDungBonLuaChon()
    {
        Assert.That(DangNhap().LayCacLuaChonSapXep(), Is.EqualTo(D.SapXep.CacLuaChon));
    }

    /// <summary>SORT-06 + SORT-10 (GIỮ): đổi liên tiếp 4 kiểu, mỗi lần đúng sản phẩm đầu và giỏ hàng vẫn giữ 1 sản phẩm.</summary>
    [Test]
    public void SapXep_DoiLienTiep_GioHangGiuNguyen()
    {
        var trang = DangNhap().ThemVaoGio(D.SanPham.Ma);

        foreach (var ca in DuLieuTest.CaSapXep.OrderByDescending(c => c.TenCa))
        {
            trang.SapXep(ca.GiaTri);
            string dauTien = trang.LayDanhSachTen().First();
            string soTrenGio = trang.LaySoTrenGio();
            TestContext.Out.WriteLine($"{ca.Nhan}: đầu danh sách = {dauTien}; giỏ = {soTrenGio}");

            Assert.Multiple(() =>
            {
                Assert.That(dauTien, Is.EqualTo(ca.DauTien), $"Sau khi chọn {ca.Nhan}");
                Assert.That(soTrenGio, Is.EqualTo("1"), "Đổi kiểu sắp xếp không được làm mất sản phẩm trong giỏ.");
            });
        }
    }
}
