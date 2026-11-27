using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _31241021982_MaiThiThuyDuyen.Models;

public class HoaDon
{
    public HoaDon() { ChiTietHoaDons = new List<ChiTietHoaDon>(); }
    [Key] public int MaHoaDon { get; set; }
    public IList<ChiTietHoaDon> ChiTietHoaDons { get; set; } 
    [Column(TypeName = "decimal(18,2)")] public decimal TongTien { get; set; }
    public DateTime NgayLap { get; set; }
    public string TenKhachHang { get; set; }
    public string Email { get; set; }
}
