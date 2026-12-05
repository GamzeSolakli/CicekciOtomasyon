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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Müşteriler müşteriler = new Müşteriler();
            müşteriler.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Ürünler müşteriler = new Ürünler();
            müşteriler.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            q müşteriler = new q();
            müşteriler.Show();
            this.Hide();
        }
    }
}
