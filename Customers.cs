using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CicekciOtomasyon
{
    [Table("Customers")]
    public class Customers
    {
        [Key]
        public int Musteri_ıd { get; set; }
        [Required]

        public string Adsoyad { get; set; }
        [Required]

        public string Telefon { get; set; }
        [Required]

        public string Adres { get; set; }

        public virtual ICollection<Orders> Orders { get; set; }
    }
}
