using SauceDemoTests.Core;
using SauceDemoTests.Data;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y5 – Data-Driven đăng nhập: mỗi dòng trong Data/dang_nhap_cases.json là 1 ca riêng trong Test Explorer.
/// Bộ dữ liệu có ca Thường, Biên và Lỗi. Thêm ca mới chỉ cần thêm 1 dòng JSON.
/// </summary>
[TestFixture]
public class Y5_DangNhapDataDrivenTests : BaseTest
{
    // BẮT BUỘC static: NUnit gọi hàm này lúc DÒ test, trước khi tạo đối tượng của class.
    private static IEnumerable<TestCaseData> CacCaDangNhap() =>
        DuLieuTest.CaDangNhap.Select(ca => new TestCaseData(ca)
            .SetName($"DangNhap_{ca.TenCa}")
            .SetDescription($"Loại ca: {ca.Loai}"));

    [TestCaseSource(nameof(CacCaDangNhap))]
    public void DangNhap_TheoDuLieuJson(CaDangNhap ca)
    {
        TestContext.Out.WriteLine($"[{ca.Loai}] {ca.TenCa}: Username='{ca.Username}', Password='{ca.Password}'");
        var trangDangNhap = new LoginPage(driver);

        if (ca.ThanhCong)
        {
            var trangSanPham = trangDangNhap.DangNhap(ca.Username, ca.Password).ChoHienThi();
            Assert.That(trangSanPham.LayTieuDe(), Is.EqualTo(DuLieuTest.Chung.TieuDeTrangSanPham),
                "Đăng nhập đúng phải vào trang Products.");
        }
        else
        {
            string loi = trangDangNhap.DangNhapThatBai(ca.Username, ca.Password).LayThongBaoLoi();
            TestContext.Out.WriteLine("Thông báo lỗi: " + loi);
            Assert.Multiple(() =>
            {
                // Ca nghịch: kiểm ĐÚNG nội dung thông báo, không chỉ "không vào được".
                Assert.That(loi, Is.EqualTo(ca.ThongBaoLoi));
                Assert.That(trangDangNhap.DuongDan, Does.Not.Contain("inventory.html"));
            });
        }
    }
}
