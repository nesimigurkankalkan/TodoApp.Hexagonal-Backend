using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Concretes.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        [Display(Name="Kategori Adı")]
        public string Name { get; set; }
    }
}
