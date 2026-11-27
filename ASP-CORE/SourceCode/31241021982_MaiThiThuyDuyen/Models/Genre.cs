using System.ComponentModel.DataAnnotations;

namespace _31241021982_MaiThiThuyDuyen.Models;

public class Genre
{
    public int ID { get; set; }

    [Display(Name = "Tên thể loại"), Required, StringLength(100)]
    public string Name { get; set; }

    public virtual IList<Movie> Movies { get; set; } = new List<Movie>();
}
