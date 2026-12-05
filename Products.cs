using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CicekciOtomasyon
{
    [Table("Products")]
    public class Products
    {
        [Key]
       
        public int Urun_ıd { get; set; }
        [Required]
        [MaxLength(50)]

        public string Urunad { get; set; }
        [Required]


        public decimal Fiyat { get; set; }

        public virtual ICollection<Orders> Orders { get; set; }
    }
}
