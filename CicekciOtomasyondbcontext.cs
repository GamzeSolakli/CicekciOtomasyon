using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CicekciOtomasyon
{
    internal class CicekciOtomasyondbcontext: DbContext
    {
        public CicekciOtomasyondbcontext() : base("name=Cıcekcıdbcontext")
        {

        }
        public DbSet<Customers> Customers { get; set; }

        public DbSet<Products> Products { get; set; }

        public DbSet<Orders> Orders { get; set; }
       
    }
}
