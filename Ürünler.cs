using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CicekciOtomasyon
{
    public partial class Ürünler : Form
    {
        public Ürünler()
        {
            InitializeComponent();
        }
        CicekciOtomasyondbcontext db = new CicekciOtomasyondbcontext();
        private void btn_ekle2_Click(object sender, EventArgs e)
        {
            Products product = new Products()
            {
                Urunad = urunad_txt.Text,
                Fiyat = decimal.Parse(fiyat_txt.Text),

            };
            db.Products.Add(product);
            db.SaveChanges();
            MessageBox.Show("Yeni Çiçek eklendi");
            urunad_txt.Clear();
            fiyat_txt.Clear();



            btn_listele2.PerformClick();
        }

        private void btn_listele2_Click(object sender, EventArgs e)
        {
            dataGridView2.DataSource = db.Products
                .Select(p => new
                {
                    p.Urunad,
                    p.Fiyat
                })
    .ToList();
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                urunad_txt.Text = dataGridView2.Rows[e.RowIndex].Cells["Urunad"].Value.ToString();
                fiyat_txt.Text = dataGridView2.Rows[e.RowIndex].Cells["Fiyat"].Value.ToString();



            }
        }

        private void btn_güncelle2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                int selectedId = Convert.ToInt32(dataGridView2.CurrentRow.Cells["Urun_ıd"].Value);
                Products product = db.Products.Find(selectedId);

                if (product != null)
                {
                    product.Urunad = urunad_txt.Text;
                    product.Fiyat = decimal.Parse(fiyat_txt.Text);



                }
                db.SaveChanges();
                MessageBox.Show("başarıyla guncellendi");
                urunad_txt.Clear();
                fiyat_txt.Clear();



                btn_listele2.PerformClick();
            }
        }

        private void btn_sil2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                int selectedId = Convert.ToInt32(dataGridView2.CurrentRow.Cells["Urun_ıd"].Value);
                Products Product = db.Products.Find(selectedId);

                if (Product != null)
                {
                    db.Products.Remove(Product);

                    db.SaveChanges();
                    MessageBox.Show("başarıyla silindi");

                    btn_listele2.PerformClick();
                }
            }
        }

        private void btn_geridön2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
