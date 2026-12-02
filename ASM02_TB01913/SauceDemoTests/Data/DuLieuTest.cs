using System.Collections.Concurrent;
using System.Text.Json;

namespace SauceDemoTests.Data;

/// <summary>
/// Y5 – Đọc dữ liệu test từ các file JSON trong Data/. Test KHÔNG viết cứng tài khoản,
/// sản phẩm hay thông báo: thêm/sửa dữ liệu chỉ cần sửa JSON, không sửa file .cs.
/// </summary>
public static class DuLieuTest
{
    private static readonly ConcurrentDictionary<string, object> Cache = new();

    /// <summary>Đọc 1 file JSON trong Data/ (đã chép ra bin/ khi build). Đọc 1 lần, dùng lại.</summary>
    public static T Doc<T>(string tenFile) where T : class =>
        (T)Cache.GetOrAdd(tenFile, ten =>
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data", ten);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Không thấy Data/{ten} trong output — kiểm tra CopyToOutputDirectory.", path);
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path))
                   ?? throw new InvalidDataException($"Data/{ten} rỗng hoặc sai định dạng.");
        });

    /// <summary>Dữ liệu dùng chung cho các test Y1–Y4 (Data/test_data.json).</summary>
    public static DuLieuChung Chung => Doc<DuLieuChung>("test_data.json");

    /// <summary>Nguồn cho [TestCaseSource] đăng nhập (Data/dang_nhap_cases.json).</summary>
    public static List<CaDangNhap> CaDangNhap => Doc<List<CaDangNhap>>("dang_nhap_cases.json");

    /// <summary>Nguồn cho [TestCaseSource] sắp xếp – Y7 (Data/sort_cases.json).</summary>
    public static List<CaSapXep> CaSapXep => Doc<List<CaSapXep>>("sort_cases.json");

    /// <summary>Nguồn cho [TestCaseSource] thanh toán (Data/checkout_cases.json).</summary>
    public static List<CaThanhToan> CaThanhToan => Doc<List<CaThanhToan>>("checkout_cases.json");
}

public sealed class TaiKhoan
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public sealed class SanPham
{
    public string Ma  { get; set; } = "";   // ghép id nút: add-to-cart-<Ma>
    public string Ten { get; set; } = "";   // tên hiển thị trên trang
}

public sealed class KhachHang
{
    public string Ten        { get; set; } = "";
    public string Ho         { get; set; } = "";
    public string MaBuuChinh { get; set; } = "";
}

public sealed class ThongBaoMongDoi
{
    public string BiKhoa     { get; set; } = "";
    public string SaiMatKhau { get; set; } = "";
    public string HoanTat    { get; set; } = "";
}

public sealed class TrangTaiDong
{
    public string Url    { get; set; } = "";
    public string KetQua { get; set; } = "";
}

public sealed class DuLieuSapXep
{
    public int          SoSanPham  { get; set; }
    public string       MacDinh    { get; set; } = "";
    public List<string> CacLuaChon { get; set; } = new();
    public List<string> TenTheoAZ  { get; set; } = new();
}

public sealed class DuLieuChung
{
    public string          TieuDeTab          { get; set; } = "";
    public string          TieuDeTrangSanPham { get; set; } = "";
    public TaiKhoan        TaiKhoanChuan      { get; set; } = new();
    public TaiKhoan        TaiKhoanCham       { get; set; } = new();
    public TaiKhoan        TaiKhoanBiKhoa     { get; set; } = new();
    public string          MatKhauSai         { get; set; } = "";
    public SanPham         SanPham            { get; set; } = new();
    public KhachHang       KhachHang          { get; set; } = new();
    public ThongBaoMongDoi ThongBao           { get; set; } = new();
    public TrangTaiDong    TrangTaiDong       { get; set; } = new();
    public DuLieuSapXep    SapXep             { get; set; } = new();
}

/// <summary>Một dòng của dang_nhap_cases.json. Loai = Thường / Biên / Lỗi.</summary>
public sealed class CaDangNhap
{
    public string TenCa       { get; set; } = "";
    public string Loai        { get; set; } = "";
    public string Username    { get; set; } = "";
    public string Password    { get; set; } = "";
    public bool   ThanhCong   { get; set; }
    public string ThongBaoLoi { get; set; } = "";
    public override string ToString() => TenCa;
}

/// <summary>Một dòng của checkout_cases.json. Loai = Thường / Biên / Lỗi.</summary>
public sealed class CaThanhToan
{
    public string TenCa       { get; set; } = "";
    public string Loai        { get; set; } = "";
    public string Ten         { get; set; } = "";
    public string Ho          { get; set; } = "";
    public string MaBuuChinh  { get; set; } = "";
    public bool   ThanhCong   { get; set; }
    public string ThongBaoLoi { get; set; } = "";
    public override string ToString() => TenCa;
}

/// <summary>Một dòng của sort_cases.json – Y7. GiaTri = value của ô chọn; ChonTruoc = kiểu chọn trước để trang ĐỔI thứ tự thật.</summary>
public sealed class CaSapXep
{
    public string TenCa     { get; set; } = "";
    public string Loai      { get; set; } = "";
    public string GiaTri    { get; set; } = "";
    public string Nhan      { get; set; } = "";
    public string ChonTruoc { get; set; } = "";
    public string TieuChi   { get; set; } = "";   // "Ten" hoặc "Gia"
    public bool   TangDan   { get; set; }
    public string DauTien   { get; set; } = "";
    public string CuoiCung  { get; set; } = "";
    public override string ToString() => TenCa;
}
