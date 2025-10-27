namespace RecipeApplication
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtBaslik = new System.Windows.Forms.TextBox();
            this.TARİFBASLIGI = new System.Windows.Forms.Label();
            this.txtMalzemeler = new System.Windows.Forms.TextBox();
            this.MALZEMELER = new System.Windows.Forms.Label();
            this.TARİFEKLEBUTON = new System.Windows.Forms.Button();
            this.lstTarifler = new System.Windows.Forms.ListBox();
            this.ALISVERISLİSTESİBUTON = new System.Windows.Forms.Button();
            this.lstAlisverisListesi = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtBaslik
            // 
            this.txtBaslik.BackColor = System.Drawing.Color.LightGray;
            this.txtBaslik.Location = new System.Drawing.Point(164, 12);
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new System.Drawing.Size(439, 22);
            this.txtBaslik.TabIndex = 0;
            // 
            // TARİFBASLIGI
            // 
            this.TARİFBASLIGI.AutoSize = true;
            this.TARİFBASLIGI.BackColor = System.Drawing.Color.DarkTurquoise;
            this.TARİFBASLIGI.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TARİFBASLIGI.Location = new System.Drawing.Point(38, 15);
            this.TARİFBASLIGI.Name = "TARİFBASLIGI";
            this.TARİFBASLIGI.Size = new System.Drawing.Size(120, 16);
            this.TARİFBASLIGI.TabIndex = 1;
            this.TARİFBASLIGI.Text = "TARİF BAŞLIĞI :";
            // 
            // txtMalzemeler
            // 
            this.txtMalzemeler.BackColor = System.Drawing.Color.LightGray;
            this.txtMalzemeler.Location = new System.Drawing.Point(164, 55);
            this.txtMalzemeler.Multiline = true;
            this.txtMalzemeler.Name = "txtMalzemeler";
            this.txtMalzemeler.Size = new System.Drawing.Size(439, 22);
            this.txtMalzemeler.TabIndex = 2;
            // 
            // MALZEMELER
            // 
            this.MALZEMELER.AutoSize = true;
            this.MALZEMELER.BackColor = System.Drawing.Color.DarkTurquoise;
            this.MALZEMELER.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MALZEMELER.Location = new System.Drawing.Point(47, 58);
            this.MALZEMELER.Name = "MALZEMELER";
            this.MALZEMELER.Size = new System.Drawing.Size(111, 16);
            this.MALZEMELER.TabIndex = 3;
            this.MALZEMELER.Text = "MALZEMELER:";
            this.MALZEMELER.Click += new System.EventHandler(this.label2_Click);
            // 
            // TARİFEKLEBUTON
            // 
            this.TARİFEKLEBUTON.BackColor = System.Drawing.Color.Teal;
            this.TARİFEKLEBUTON.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TARİFEKLEBUTON.Location = new System.Drawing.Point(639, 26);
            this.TARİFEKLEBUTON.Name = "TARİFEKLEBUTON";
            this.TARİFEKLEBUTON.Size = new System.Drawing.Size(149, 48);
            this.TARİFEKLEBUTON.TabIndex = 4;
            this.TARİFEKLEBUTON.Text = "TARİF EKLE";
            this.TARİFEKLEBUTON.UseVisualStyleBackColor = false;
            this.TARİFEKLEBUTON.Click += new System.EventHandler(this.TARİFEKLEBUTON_Click);
            // 
            // lstTarifler
            // 
            this.lstTarifler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lstTarifler.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstTarifler.FormattingEnabled = true;
            this.lstTarifler.ItemHeight = 16;
            this.lstTarifler.Location = new System.Drawing.Point(41, 103);
            this.lstTarifler.Name = "lstTarifler";
            this.lstTarifler.Size = new System.Drawing.Size(562, 132);
            this.lstTarifler.TabIndex = 5;
            // 
            // ALISVERISLİSTESİBUTON
            // 
            this.ALISVERISLİSTESİBUTON.BackColor = System.Drawing.Color.Teal;
            this.ALISVERISLİSTESİBUTON.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ALISVERISLİSTESİBUTON.Location = new System.Drawing.Point(12, 274);
            this.ALISVERISLİSTESİBUTON.Name = "ALISVERISLİSTESİBUTON";
            this.ALISVERISLİSTESİBUTON.Size = new System.Drawing.Size(149, 49);
            this.ALISVERISLİSTESİBUTON.TabIndex = 6;
            this.ALISVERISLİSTESİBUTON.Text = "ALIŞVERİŞ LİSTESİ 🛒";
            this.ALISVERISLİSTESİBUTON.UseVisualStyleBackColor = false;
            this.ALISVERISLİSTESİBUTON.Click += new System.EventHandler(this.ALISVERISLİSTESİBUTON_Click);
            // 
            // lstAlisverisListesi
            // 
            this.lstAlisverisListesi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lstAlisverisListesi.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstAlisverisListesi.FormattingEnabled = true;
            this.lstAlisverisListesi.ItemHeight = 16;
            this.lstAlisverisListesi.Location = new System.Drawing.Point(196, 274);
            this.lstAlisverisListesi.Name = "lstAlisverisListesi";
            this.lstAlisverisListesi.Size = new System.Drawing.Size(200, 164);
            this.lstAlisverisListesi.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Silver;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(636, 133);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 58);
            this.label1.TabIndex = 8;
            this.label1.Text = "Örnek: yumurta:1, süt:2 şeklinde karakter girişi yapınız.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(639, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "⚠️DİKKAT⚠️";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstAlisverisListesi);
            this.Controls.Add(this.ALISVERISLİSTESİBUTON);
            this.Controls.Add(this.lstTarifler);
            this.Controls.Add(this.TARİFEKLEBUTON);
            this.Controls.Add(this.MALZEMELER);
            this.Controls.Add(this.txtMalzemeler);
            this.Controls.Add(this.TARİFBASLIGI);
            this.Controls.Add(this.txtBaslik);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.Label TARİFBASLIGI;
        private System.Windows.Forms.TextBox txtMalzemeler;
        private System.Windows.Forms.Label MALZEMELER;
        private System.Windows.Forms.Button TARİFEKLEBUTON;
        private System.Windows.Forms.ListBox lstTarifler;
        private System.Windows.Forms.Button ALISVERISLİSTESİBUTON;
        private System.Windows.Forms.ListBox lstAlisverisListesi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

