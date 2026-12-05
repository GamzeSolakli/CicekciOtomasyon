using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CicekciOtomasyon
{
    [Table("Orders")]
    public class Orders
    {
        [Key]

        public int Siparis_ıd { get; set; }
        [Required]

        public int Musteri_ıd { get; set; }
        [Required]

        public int Urun_ıd { get; set; }
        [Required]

        public DateTime SiparisTarihi { get; set; }
        [Required]

        public int Adet { get; set; }
        [Required]

        public decimal ToplamTutar { get; set; }
        [Required]
        [MaxLength(50)]

        public string TeslimDurumu { get; set; }

        public virtual Customers Customers { get; set; }
        public virtual Products Products { get; set; }

        
    }
}
