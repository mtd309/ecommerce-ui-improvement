using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _31241021982_MaiThiThuyDuyen.Models;

public class Movie
{
    public int ID { get; set; }

    [Display(Name = "Tên sản phẩm"), Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; set; }

    [Display(Name = "Mô tả"), StringLength(2000, MinimumLength = 3)]
    public string Summary { get; set; }

    [Display(Name = "Ngày phát hành"), DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime ReleaseDate { get; set; }

    [Display(Name = "Thể loại"), Required]
    public int? GenreID { get; set; }
    [ForeignKey(nameof(GenreID))]
    public virtual Genre GenreObj { get; set; }

    [Display(Name = "Giá"), Range(5000, 100000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Xếp hạng"), Range(1, 5)]
    public double Rated { get; set; }

    public string PicturePath { get; set; } = "/images/no-image.jpg";

    [NotMapped, Display(Name = "Hình ảnh")]
    public IFormFile PictureUpload { get; set; }
}
