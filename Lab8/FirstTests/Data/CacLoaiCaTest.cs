namespace FirstTests.Data;

/// <summary>Một dòng của users.json. Tên thuộc tính PHẢI khớp khóa JSON (phân biệt hoa/thường).</summary>
public sealed class UserData
{
    public string Username    { get; set; } = "";
    public string Password    { get; set; } = "";
    public bool   ThanhCong   { get; set; }
    public string ThongBaoLoi { get; set; } = "";
    public string GhiChu      { get; set; } = "";
}

/// <summary>Một dòng của sort_cases.json.</summary>
public sealed class SortCase
{
    public string TenCa   { get; set; } = "";
    public string GiaTri  { get; set; } = "";   // az | za | lohi | hilo (value của dropdown)
    public string TieuChi { get; set; } = "";   // "Gia" hoặc "Ten"
    public bool   TangDan { get; set; }
    public string GhiChu  { get; set; } = "";
}

/// <summary>Một dòng của checkout_cases.json.</summary>
public sealed class CheckoutCase
{
    public string TenCa            { get; set; } = "";
    public string Ten              { get; set; } = "";
    public string Ho               { get; set; } = "";
    public string MaBuuChinh       { get; set; } = "";
    public bool   MongDoiThanhCong { get; set; }
    public string ThongBaoLoi      { get; set; } = "";

    public override string ToString() => TenCa;
}
