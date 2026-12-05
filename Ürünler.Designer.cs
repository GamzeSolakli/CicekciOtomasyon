namespace CicekciOtomasyon
{
    partial class Ürünler
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ürünler));
            this.btn_güncelle2 = new System.Windows.Forms.Button();
            this.btn_sil2 = new System.Windows.Forms.Button();
            this.btn_ekle2 = new System.Windows.Forms.Button();
            this.btn_geridön2 = new System.Windows.Forms.Button();
            this.btn_listele2 = new System.Windows.Forms.Button();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.urunad_txt = new System.Windows.Forms.TextBox();
            this.fiyat_txt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_güncelle2
            // 
            this.btn_güncelle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_güncelle2.Location = new System.Drawing.Point(128, 284);
            this.btn_güncelle2.Name = "btn_güncelle2";
            this.btn_güncelle2.Size = new System.Drawing.Size(97, 47);
            this.btn_güncelle2.TabIndex = 0;
            this.btn_güncelle2.Text = "Güncelle";
            this.btn_güncelle2.UseVisualStyleBackColor = true;
            this.btn_güncelle2.Click += new System.EventHandler(this.btn_güncelle2_Click);
            // 
            // btn_sil2
            // 
            this.btn_sil2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_sil2.Location = new System.Drawing.Point(346, 284);
            this.btn_sil2.Name = "btn_sil2";
            this.btn_sil2.Size = new System.Drawing.Size(97, 47);
            this.btn_sil2.TabIndex = 1;
            this.btn_sil2.Text = "Sil";
            this.btn_sil2.UseVisualStyleBackColor = true;
            this.btn_sil2.Click += new System.EventHandler(this.btn_sil2_Click);
            // 
            // btn_ekle2
            // 
            this.btn_ekle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ekle2.Location = new System.Drawing.Point(18, 284);
            this.btn_ekle2.Name = "btn_ekle2";
            this.btn_ekle2.Size = new System.Drawing.Size(97, 47);
            this.btn_ekle2.TabIndex = 2;
            this.btn_ekle2.Text = "Ekle";
            this.btn_ekle2.UseVisualStyleBackColor = true;
            this.btn_ekle2.Click += new System.EventHandler(this.btn_ekle2_Click);
            // 
            // btn_geridön2
            // 
            this.btn_geridön2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_geridön2.Location = new System.Drawing.Point(459, 284);
            this.btn_geridön2.Name = "btn_geridön2";
            this.btn_geridön2.Size = new System.Drawing.Size(97, 47);
            this.btn_geridön2.TabIndex = 3;
            this.btn_geridön2.Text = "Geri Dön";
            this.btn_geridön2.UseVisualStyleBackColor = true;
            this.btn_geridön2.Click += new System.EventHandler(this.btn_geridön2_Click);
            // 
            // btn_listele2
            // 
            this.btn_listele2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_listele2.Location = new System.Drawing.Point(235, 284);
            this.btn_listele2.Name = "btn_listele2";
            this.btn_listele2.Size = new System.Drawing.Size(97, 47);
            this.btn_listele2.TabIndex = 4;
            this.btn_listele2.Text = "Listele";
            this.btn_listele2.UseVisualStyleBackColor = true;
            this.btn_listele2.Click += new System.EventHandler(this.btn_listele2_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(219, 26);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(373, 227);
            this.dataGridView2.TabIndex = 5;
            this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Ürün Ad";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // urunad_txt
            // 
            this.urunad_txt.Location = new System.Drawing.Point(19, 50);
            this.urunad_txt.Name = "urunad_txt";
            this.urunad_txt.Size = new System.Drawing.Size(100, 22);
            this.urunad_txt.TabIndex = 8;
            // 
            // fiyat_txt
            // 
            this.fiyat_txt.Location = new System.Drawing.Point(19, 108);
            this.fiyat_txt.Name = "fiyat_txt";
            this.fiyat_txt.Size = new System.Drawing.Size(100, 22);
            this.fiyat_txt.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 16);
            this.label2.TabIndex = 10;
            this.label2.Text = "Fiyat";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.fiyat_txt);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.urunad_txt);
            this.groupBox1.Location = new System.Drawing.Point(12, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(153, 150);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Kayıt";
            // 
            // Ürünler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(645, 404);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.btn_listele2);
            this.Controls.Add(this.btn_geridön2);
            this.Controls.Add(this.btn_ekle2);
            this.Controls.Add(this.btn_sil2);
            this.Controls.Add(this.btn_güncelle2);
            this.Name = "Ürünler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ürünler";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_güncelle2;
        private System.Windows.Forms.Button btn_sil2;
        private System.Windows.Forms.Button btn_ekle2;
        private System.Windows.Forms.Button btn_geridön2;
        private System.Windows.Forms.Button btn_listele2;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox urunad_txt;
        private System.Windows.Forms.TextBox fiyat_txt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}