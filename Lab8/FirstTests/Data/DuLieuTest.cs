using System.Collections.Concurrent;
using System.Text.Json;

namespace FirstTests.Data;

/// <summary>
/// Đọc dữ liệu test từ các file JSON trong Data/. Test KHÔNG viết cứng tài khoản,
/// mã sản phẩm hay thông báo — thêm/sửa dữ liệu chỉ cần sửa JSON, không sửa file .cs.
/// </summary>
public static class DuLieuTest
{
    private static readonly ConcurrentDictionary<string, object> Cache = new();

    /// <summary>Đọc 1 file JSON trong thư mục Data (đã chép ra bin/ khi build). Đọc 1 lần, dùng lại.</summary>
    public static T Doc<T>(string tenFile) where T : class =>
        (T)Cache.GetOrAdd(tenFile, ten =>
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data", ten);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Không thấy Data/{ten} trong output — kiểm tra CopyToOutputDirectory.", path);
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path))
                   ?? throw new InvalidDataException($"Data/{ten} rỗng hoặc sai định dạng.");
        });

    /// <summary>Dữ liệu chung: tài khoản chuẩn, sản phẩm, khách hàng, thông báo hoàn tất.</summary>
    public static DuLieuChung Chung => Doc<DuLieuChung>("test_data.json");
}

public sealed class TaiKhoan
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public sealed class SanPham
{
    public string Ma  { get; set; } = "";   // dùng ghép id nút: add-to-cart-<Ma>
    public string Ten { get; set; } = "";   // tên hiển thị trên trang
}

public sealed class KhachHang
{
    public string Ten        { get; set; } = "";
    public string Ho         { get; set; } = "";
    public string MaBuuChinh { get; set; } = "";
}

public sealed class DuLieuChung
{
    public TaiKhoan      TaiKhoanChuan      { get; set; } = new();
    public List<SanPham> SanPham            { get; set; } = new();
    public KhachHang     KhachHang          { get; set; } = new();
    public int           SoSanPhamTrenTrang { get; set; }
    public string        ThongBaoHoanTat    { get; set; } = "";
}
