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
    public partial class Müşteriler : Form
    {
        public Müşteriler()
        {
            InitializeComponent();
        }
        CicekciOtomasyondbcontext db = new CicekciOtomasyondbcontext();
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Musteri_ıd"].Value);
                    Customers Customer = db.Customers.Find(selectedId);

                    if (Customer != null)
                    {
                        db.Customers.Remove(Customer);
                        db.SaveChanges();
                        MessageBox.Show("Başarıyla silindi");

                        btn_listele.PerformClick();
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen silmek için bir kayıt seçin.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }

        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            Customers Customer = new Customers()
            {
                Adsoyad = m_ad_txt.Text,
                Telefon = mtelno_txt.Text,
                Adres = adres_txt.Text,


            };
            db.Customers.Add(Customer);
            db.SaveChanges();
            MessageBox.Show("yeni müşteri eklendi");
            m_ad_txt.Clear();
            adres_txt.Clear();
            mtelno_txt.Clear();


            btn_listele.PerformClick();
        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Customers
     .Select(c => new
     {
         c.Musteri_ıd,
         c.Adsoyad,
         c.Telefon,
         c.Adres
     }).ToList();
            dataGridView1.Columns["Musteri_ıd"].Visible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }



        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                m_ad_txt.Text = dataGridView1.Rows[e.RowIndex].Cells["Adsoyad"].Value.ToString();
                mtelno_txt.Text = dataGridView1.Rows[e.RowIndex].Cells["Telefon"].Value.ToString();
                adres_txt.Text = dataGridView1.Rows[e.RowIndex].Cells["Adres"].Value.ToString();


            }
        }

        private void btn_güncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Musteri_ıd"].Value);
                Customers Customer = db.Customers.Find(selectedId);

                if (Customer != null)
                {
                    Customer.Adsoyad = m_ad_txt.Text;
                    Customer.Telefon = mtelno_txt.Text;
                    Customer.Adres = adres_txt.Text;


                }
                db.SaveChanges();
                MessageBox.Show("başarıyla guncellendi");
                m_ad_txt.Clear();
                mtelno_txt.Clear();
                adres_txt.Clear();


                btn_listele.PerformClick();
            }
        }

        private void btn_geridön1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void mtelno_txt_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
