using FirstTests.Core;
using FirstTests.Data;
using FirstTests.Pages;

namespace FirstTests.Tests;

[Category("Login")]
public class LoginTests : BaseTest
{
    // BẮT BUỘC static: NUnit gọi hàm này lúc DÒ test, trước khi tạo đối tượng của class.
    private static IEnumerable<TestCaseData> TuFileUsers()
    {
        var i = 0;
        foreach (var u in DuLieuTest.Doc<List<UserData>>("users.json"))
        {
            i++;
            // Chỉ số i giữ tên DUY NHẤT (NUnit không cho trùng tên ca).
            var ten = string.IsNullOrWhiteSpace(u.Username) ? "TrongUsername" : u.Username.Trim();
            if (string.IsNullOrEmpty(u.Password)) ten += "_TrongPassword";
            yield return new TestCaseData(u)
                .SetName($"DangNhap_{i:00}_{ten}")
                .SetDescription(u.GhiChu);
        }
    }

    [TestCaseSource(nameof(TuFileUsers))]
    public void DangNhap_TuFileJson(UserData u)
    {
        var trangDangNhap = new LoginPage(driver);
        var trangSanPham  = trangDangNhap.DangNhap(u.Username, u.Password);

        if (u.ThanhCong)
        {
            Assert.That(trangSanPham.DaHienThi(), Is.True, "Đăng nhập đúng phải vào trang Products.");
        }
        else
        {
            // Ca nghịch: kiểm ĐÚNG nội dung thông báo, không chỉ "không vào được".
            Assert.Multiple(() =>
            {
                Assert.That(trangSanPham.DaHienThi(), Is.False, "Không được vào trang Products.");
                Assert.That(trangDangNhap.LayThongBaoLoi(), Is.EqualTo(u.ThongBaoLoi));
            });
        }
    }

    [Test]
    [Category("Smoke")]
    public void DangXuat_QuayVeTrangDangNhap()
    {
        var trangSanPham = new LoginPage(driver).DangNhap(DuLieuTest.Chung.TaiKhoanChuan);
        Assert.That(trangSanPham.DaHienThi(), Is.True, "Điều kiện trước: phải đăng nhập được.");

        var trangDangNhap = trangSanPham.DangXuat();

        Assert.That(trangDangNhap.DangHienThi(), Is.True, "Sau Logout phải quay về trang đăng nhập.");
    }
}
