using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _31241021982_MaiThiThuyDuyen.Models;

public class ChiTietHoaDon
{
    [Key] public int MaChiTietHoaDon { get; set; }
    [ForeignKey(nameof(HoaDonObj))] public int MaHoaDon { get; set; }
    public virtual HoaDon HoaDonObj { get; set; }
    [ForeignKey(nameof(MovieObj))] public int MaMovie { get; set; }
    public virtual Movie MovieObj { get; set; }
    [Range(1, 99)] public int SoLuong { get; set; }
}
