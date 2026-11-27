using System.ComponentModel.DataAnnotations;

namespace _31241021982_MaiThiThuyDuyen.Models;

public class ShippingDetail
{
    public int ID { get; set; }
    [Display(Name = "Họ tên"), Required] public string Name { get; set; }
    [Display(Name = "Địa chỉ"), Required] public string Address { get; set; }
    [Display(Name = "Email"), Required, EmailAddress] public string Email { get; set; }
    [Display(Name = "Điện thoại"), Required, Phone] public string Mobile { get; set; }
    [Display(Name = "Ngày giao"), DataType(DataType.Date)] public DateTime ReleaseDate { get; set; } = DateTime.Today.AddDays(3);
}
