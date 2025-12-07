using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Core.Concretes.DTOs
{
    public class TodoDto
    {
        public int Id { get; set; }
        [Required, StringLength(200), Display(Name ="Görev Başlığı")]
        public string Title { get; set; }
        [StringLength(200), Display(Name = "Görev Başlığı")]
        public string Description { get; set; }
        [Display(Name = "Tamamlandı mı?")]
        public bool IsCompleted { get; set; }
        [Display(Name = "OluşturulmaTarihi")]
        public DateTime CreatedAt { get; set; }
        [Display(Name = "Tamamlanma Tarihi")]
        public DateTime? CompletedDate { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Display(Name = "Kategori Adı")]
        public string CategoryName { get; set; }
    }
}
