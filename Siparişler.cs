using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace CicekciOtomasyon
{
    public partial class q : Form
    {
        public q()
        {
            InitializeComponent();
        }
        CicekciOtomasyondbcontext db = new CicekciOtomasyondbcontext();

        private void btn_ekle3_Click(object sender, EventArgs e)
        {
            int selectedMuteri_Id = (int)combomüsteri.SelectedValue;
            int selectedUrun_Id = (int)combourun.SelectedValue;
            int Adet = int.Parse(adet_txt.Text);

            var urun = db.Products.FirstOrDefault(u => u.Urun_ıd == selectedUrun_Id);

            if (urun == null)
            {
                MessageBox.Show("Seçilen ürün bulunamadı!");
                return;
            }

            decimal toplamTutar = urun.Fiyat * Adet;
            toplam_txt.Text = toplamTutar.ToString("C2");



            Orders orders = new Orders
            {
                Musteri_ıd = selectedMuteri_Id,
                Urun_ıd = selectedUrun_Id,
                Adet = int.Parse(adet_txt.Text),

                SiparisTarihi = dateTimePicker1.Value,

                ToplamTutar = toplamTutar,
                TeslimDurumu = combo_teslimat.Text
            };

            db.Orders.Add(orders);
            db.SaveChanges();

            MessageBox.Show(" Sipariş eklendi.");

            combomüsteri.SelectedIndex = -1;
            combourun.SelectedIndex = -1;
            combo_teslimat.SelectedIndex = -1;

            adet_txt.Clear();
            toplam_txt.Clear();
        }

        private void q_Load(object sender, EventArgs e)
        {
            try
            {
                combomüsteri.DataSource = db.Customers
                 .OrderBy(c => c.Adsoyad)
                 .Select(c => new
                 {
                     c.Musteri_ıd,
                     FullName = c.Adsoyad,
                 })

            .ToList();
                combomüsteri.DisplayMember = "FullName";
                combomüsteri.ValueMember = "Musteri_ıd";
                combourun.DataSource = db.Products
               .OrderBy(C => C.Urunad + "" + C.Fiyat)
               .Select(C => new
               {
                   C.Urun_ıd,
                   FullName = C.Urunad + "" + C.Fiyat,
               })

               .ToList();
                combourun.DisplayMember = "FullName";
                combourun.ValueMember = "Urun_ıd";



                combomüsteri.SelectedIndex = -1;
                combourun.SelectedIndex = -1;
                label7.Visible = false;
                label8.Visible = false;
            }
            catch (Exception ex)
            {
            }
        }

        private void btn_listele3_Click(object sender, EventArgs e)
        {
            var Orders = db.Orders.ToList();
            dataGridView3.DataSource = db.Orders
        .Include(r => r.Customers)
        .Include(r => r.Products)

        .Select(r => new
        {   
            r.Urun_ıd,
            r.Musteri_ıd,
            r.Siparis_ıd,
            Adsoyad = r.Customers.Adsoyad,
            Urunad = r.Products.Urunad,
            r.SiparisTarihi,
            r.Adet,
            r.ToplamTutar,
            r.TeslimDurumu

        })
        .ToList();
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView3.Columns["Siparis_ıd"].Visible = false;
            dataGridView3.Columns["Musteri_ıd"].Visible = false;
            dataGridView3.Columns["Urun_ıd"].Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult sonuc = MessageBox.Show("silmek istediğinize emin misiniz?", "silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (sonuc == DialogResult.Yes)
                {
                    if (dataGridView3.CurrentRow != null)
                    {
                        int selectedId = Convert.ToInt32(dataGridView3.CurrentRow.Cells["Siparis_ıd"].Value);
                        Orders Orders = db.Orders.Find(selectedId);

                        if (Orders != null)
                        {
                            db.Orders.Remove(Orders);

                            db.SaveChanges();
                            MessageBox.Show("başarıyla silindi");
                            combomüsteri.SelectedIndex = -1;
                            combourun.SelectedIndex = -1;
                            combo_teslimat.SelectedIndex = -1;
                            adet_txt.Clear();
                            toplam_txt.Clear();

                            btn_listele3.PerformClick();
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void adet_txt_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(combourun.SelectedValue?.ToString(), out int selectedUrun_Id))
            {
                var urun = db.Products.FirstOrDefault(u => u.Urun_ıd == selectedUrun_Id);

                if (urun == null)
                {
                    MessageBox.Show("Seçilen ürün bulunamadı.");
                    return;
                }

                if (int.TryParse(adet_txt.Text, out int adet))
                {
                    decimal toplamTutar = urun.Fiyat * adet;
                    toplam_txt.Text = toplamTutar.ToString("C2");
                }
                else
                {
                    toplam_txt.Text = "";
                }
            }
            else
            {
                toplam_txt.Text = "";
            }
        }

        

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radioButton1.Checked)
                {
                    var result = db.Orders
                    .GroupBy(s => new
                    {
                        s.Customers.Musteri_ıd,
                        s.Customers.Adsoyad,
                    })
                    .Select(t => new
                    {
                        FullName = t.Key.Adsoyad,
                        TotalCount = t.Count()
                    })
                    .OrderByDescending(x => x.TotalCount)
                    .FirstOrDefault();

                    if (result != null)
                    {
                        label7.Text = $"{result.FullName} {result.TotalCount} ürün almış";
                        label7.Visible = true; 
                    }
                    else
                    {
                        label7.Text = "Kayıt bulunamadı.";
                        label7.Visible = true;
                    }
                }
                else
                {
                    label7.Visible = false; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radioButton2.Checked)
                {
                    var result = db.Orders
                    .GroupBy(mu => new
                    {
                        mu.Customers.Musteri_ıd,
                        mu.Customers.Adsoyad,
                    })
                    .Select(g => new
                    {
                        AdSoyad = g.Key.Adsoyad,
                        deger = g.Sum(mu => mu.ToplamTutar)
                    })
                    .OrderByDescending(x => x.deger)
                    .FirstOrDefault();

                    if (result != null)
                    {
                        label8.Text = $"{result.AdSoyad} {result.deger} TL";
                        label8.Visible = true; 
                    }
                    else
                    {
                        label8.Text = "Kayıt bulunamadı.";
                        label8.Visible = true;
                    }
                }
                else
                {
                    label8.Visible = false; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata = {ex.Message}");
            }
        }

       

        private void btn_geridön3_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();

        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                combomüsteri.SelectedValue = Convert.ToInt32(dataGridView3.Rows[e.RowIndex].Cells["Musteri_ıd"].Value);
                combourun.SelectedValue = Convert.ToInt32(dataGridView3.Rows[e.RowIndex].Cells["Urun_ıd"].Value);

                adet_txt.Text =dataGridView3.Rows[e.RowIndex].Cells["Adet"].Value.ToString();
                toplam_txt.Text = dataGridView3.Rows[e.RowIndex].Cells["ToplamTutar"].Value.ToString();
                dateTimePicker1.Text = dataGridView3.Rows[e.RowIndex].Cells["SiparisTarihi"].Value.ToString();
                combo_teslimat.Text= dataGridView3.Rows[e.RowIndex].Cells["TeslimDurumu"].Value.ToString();



            }
        }
    }
}

    
    

