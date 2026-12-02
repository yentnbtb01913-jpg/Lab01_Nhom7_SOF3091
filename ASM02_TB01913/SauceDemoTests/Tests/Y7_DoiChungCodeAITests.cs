using SauceDemoTests.Core;
using SauceDemoTests.Data;
using SauceDemoTests.Pages;
using SauceDemoTests.Pages.AI_Goc;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y7 – BẰNG CHỨNG AI TRẢ LỜI SAI. Chạy lại NGUYÊN cách Assert mà ChatGPT viết
/// (lấy danh sách trên trang, tự sắp xếp lại rồi so với chính nó) trong những tình huống
/// LẼ RA PHẢI RỚT. Cả 3 ca đều [Explicit]: chỉ chạy tay để chụp minh chứng.
/// </summary>
[TestFixture]
public class Y7_DoiChungCodeAITests : BaseTest
{
    private static DuLieuChung D => DuLieuTest.Chung;

    /// <summary>Assert y hệt bản AI cho kiểu Name (A to Z).</summary>
    private static void AssertCuaAI_TenTangDan(List<string> thucTe)
    {
        List<string> mongDoi = thucTe.OrderBy(ten => ten).ToList();
        Assert.That(thucTe, Is.EqualTo(mongDoi));
    }

    /// <summary>
    /// Tình huống 1: QUÊN gọi SapXep. Trang mặc định đã là A→Z nên Assert của AI vẫn XANH
    /// → test của AI không chứng minh được chức năng sắp xếp có chạy hay không.
    /// </summary>
    [Test, Explicit("Minh chứng Y7: Assert của AI vẫn Passed dù không hề sắp xếp")]
    public void AI_Goc_KhongGoiSapXep_VanPassed()
    {
        new LoginPage(driver).DangNhap(D.TaiKhoanChuan.Username, D.TaiKhoanChuan.Password).ChoHienThi();
        var trangAI = new InventoryPageCuaAI(driver);

        // CỐ Ý không gọi trangAI.SapXep("Name (A to Z)")
        var thucTe = trangAI.LayDanhSachTen();
        TestContext.Out.WriteLine($"Không gọi SapXep. AI đọc được {thucTe.Count} sản phẩm → Assert của AI vẫn chạy:");

        AssertCuaAI_TenTangDan(thucTe);
    }

    /// <summary>
    /// Tình huống 2: KHÔNG đăng nhập (đang ở trang Login, không có sản phẩm nào).
    /// Hàm đọc danh sách của AI không chờ nên trả danh sách RỖNG; rỗng so với rỗng → Assert của AI vẫn XANH.
    /// </summary>
    [Test, Explicit("Minh chứng Y7: Assert của AI vẫn Passed khi trang không có sản phẩm nào")]
    public void AI_Goc_TrangKhongCoSanPham_VanPassed()
    {
        var trangAI = new InventoryPageCuaAI(driver);   // vẫn đang ở trang đăng nhập

        var thucTe = trangAI.LayDanhSachTen();
        TestContext.Out.WriteLine($"Đang ở trang đăng nhập. AI đọc được {thucTe.Count} sản phẩm → Assert của AI vẫn chạy:");

        AssertCuaAI_TenTangDan(thucTe);
    }

    /// <summary>
    /// Đối chứng bản ĐÃ SỬA trong cùng tình huống 2: InventoryPage thật CHỜ có sản phẩm
    /// rồi mới đọc → không có sản phẩm thì RỚT (WebDriverTimeoutException). Đây là hành vi đúng.
    /// </summary>
    [Test, Explicit("Đối chứng Y7: bản đã sửa rớt đúng khi trang không có sản phẩm")]
    public void BanDaSua_TrangKhongCoSanPham_PhaiRot()
    {
        var trang = new InventoryPage(driver);          // vẫn đang ở trang đăng nhập

        var thucTe = trang.LayDanhSachTen();            // chờ tối đa TimeoutSeconds rồi báo lỗi
        Assert.That(thucTe, Has.Count.EqualTo(D.SapXep.SoSanPham));
    }
}
