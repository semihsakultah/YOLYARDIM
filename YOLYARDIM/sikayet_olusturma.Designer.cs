namespace YOLYARDIM
{
    partial class sikayet_olusturma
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sikayet_olusturma));
            sikayetturu_label = new Label();
            fotoyukle_label = new Label();
            konum_label = new Label();
            aciklama_label = new Label();
            comboBox_sikayet = new ComboBox();
            richTextBox1 = new RichTextBox();
            sikayetkaydet_botton = new Button();
            fotoekle_buton = new Button();
            konumekle_buton = new Button();
            sikayetise_label = new Label();
            pictureBox1 = new PictureBox();
            backbutton3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)backbutton3).BeginInit();
            SuspendLayout();
            // 
            // sikayetturu_label
            // 
            sikayetturu_label.AutoSize = true;
            sikayetturu_label.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            sikayetturu_label.ForeColor = SystemColors.ActiveCaption;
            sikayetturu_label.Location = new Point(236, 115);
            sikayetturu_label.Name = "sikayetturu_label";
            sikayetturu_label.Size = new Size(159, 28);
            sikayetturu_label.TabIndex = 0;
            sikayetturu_label.Text = "ŞİKAYET TÜRÜ :";
            // 
            // fotoyukle_label
            // 
            fotoyukle_label.AutoSize = true;
            fotoyukle_label.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            fotoyukle_label.ForeColor = SystemColors.ActiveCaption;
            fotoyukle_label.Location = new Point(175, 203);
            fotoyukle_label.Name = "fotoyukle_label";
            fotoyukle_label.Size = new Size(220, 28);
            fotoyukle_label.TabIndex = 1;
            fotoyukle_label.Text = "FOTOĞRAF YÜKLEME :";
            // 
            // konum_label
            // 
            konum_label.AutoSize = true;
            konum_label.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            konum_label.ForeColor = SystemColors.ActiveCaption;
            konum_label.Location = new Point(296, 157);
            konum_label.Name = "konum_label";
            konum_label.Size = new Size(99, 28);
            konum_label.TabIndex = 2;
            konum_label.Text = "KONUM :";
            // 
            // aciklama_label
            // 
            aciklama_label.AutoSize = true;
            aciklama_label.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            aciklama_label.ForeColor = SystemColors.ActiveCaption;
            aciklama_label.Location = new Point(191, 240);
            aciklama_label.Name = "aciklama_label";
            aciklama_label.Size = new Size(204, 28);
            aciklama_label.TabIndex = 3;
            aciklama_label.Text = "AÇIKLAMA GİRİNİZ :";
            // 
            // comboBox_sikayet
            // 
            comboBox_sikayet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            comboBox_sikayet.ForeColor = SystemColors.ActiveCaption;
            comboBox_sikayet.FormattingEnabled = true;
            comboBox_sikayet.Items.AddRange(new object[] { "Araç çalışmıyor", "Lastik patladı", "Yakıt bitti", "Akü bitti", "Diğer" });
            comboBox_sikayet.Location = new Point(401, 112);
            comboBox_sikayet.Name = "comboBox_sikayet";
            comboBox_sikayet.Size = new Size(151, 36);
            comboBox_sikayet.TabIndex = 4;
            comboBox_sikayet.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            richTextBox1.ForeColor = SystemColors.ActiveCaption;
            richTextBox1.Location = new Point(401, 251);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(259, 120);
            richTextBox1.TabIndex = 5;
            richTextBox1.Text = "";
            // 
            // sikayetkaydet_botton
            // 
            sikayetkaydet_botton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            sikayetkaydet_botton.ForeColor = SystemColors.ActiveCaption;
            sikayetkaydet_botton.Location = new Point(401, 388);
            sikayetkaydet_botton.Name = "sikayetkaydet_botton";
            sikayetkaydet_botton.Size = new Size(117, 39);
            sikayetkaydet_botton.TabIndex = 6;
            sikayetkaydet_botton.Text = "KAYDET";
            sikayetkaydet_botton.UseVisualStyleBackColor = true;
            sikayetkaydet_botton.Click += sikayetkaydet_botton_Click;
            // 
            // fotoekle_buton
            // 
            fotoekle_buton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            fotoekle_buton.ForeColor = SystemColors.ActiveCaption;
            fotoekle_buton.Location = new Point(401, 202);
            fotoekle_buton.Name = "fotoekle_buton";
            fotoekle_buton.Size = new Size(146, 29);
            fotoekle_buton.TabIndex = 7;
            fotoekle_buton.UseVisualStyleBackColor = true;
            // 
            // konumekle_buton
            // 
            konumekle_buton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            konumekle_buton.ForeColor = SystemColors.ActiveCaption;
            konumekle_buton.Location = new Point(401, 157);
            konumekle_buton.Name = "konumekle_buton";
            konumekle_buton.Size = new Size(146, 29);
            konumekle_buton.TabIndex = 8;
            konumekle_buton.UseVisualStyleBackColor = true;
            // 
            // sikayetise_label
            // 
            sikayetise_label.AutoSize = true;
            sikayetise_label.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            sikayetise_label.ForeColor = SystemColors.ActiveCaption;
            sikayetise_label.Location = new Point(374, 43);
            sikayetise_label.Name = "sikayetise_label";
            sikayetise_label.Size = new Size(214, 28);
            sikayetise_label.TabIndex = 9;
            sikayetise_label.Text = "ŞİKAYETİNİZİ GİRİNİZ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(264, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(104, 79);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // backbutton3
            // 
            backbutton3.Image = (Image)resources.GetObject("backbutton3.Image");
            backbutton3.Location = new Point(12, 12);
            backbutton3.Name = "backbutton3";
            backbutton3.Size = new Size(42, 41);
            backbutton3.SizeMode = PictureBoxSizeMode.StretchImage;
            backbutton3.TabIndex = 14;
            backbutton3.TabStop = false;
            backbutton3.Click += backbutton_Click;
            // 
            // sikayet_olusturma
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(872, 478);
            Controls.Add(backbutton3);
            Controls.Add(sikayetise_label);
            Controls.Add(konumekle_buton);
            Controls.Add(fotoekle_buton);
            Controls.Add(sikayetkaydet_botton);
            Controls.Add(richTextBox1);
            Controls.Add(comboBox_sikayet);
            Controls.Add(aciklama_label);
            Controls.Add(konum_label);
            Controls.Add(fotoyukle_label);
            Controls.Add(sikayetturu_label);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "sikayet_olusturma";
            Text = "ŞİKAYET OLUŞTURMA";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)backbutton3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label sikayetturu_label;
        private Label fotoyukle_label;
        private Label konum_label;
        private Label aciklama_label;
        private ComboBox comboBox_sikayet;
        private RichTextBox richTextBox1;
        private Button sikayetkaydet_botton;
        private Button fotoekle_buton;
        private Button konumekle_buton;
        private Label sikayetise_label;
        private PictureBox pictureBox1;
        private PictureBox backbutton3;
    }
}