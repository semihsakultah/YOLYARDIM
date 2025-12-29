namespace YOLYARDIM
{
    partial class roadassist
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(roadassist));
            girisyap_buton = new Button();
            uyeol_buton = new Button();
            kullaniciadi_label = new Label();
            şifre_label = new Label();
            kullaniciaditxt = new TextBox();
            sifretxt = new TextBox();
            anasayfaadi_label = new Label();
            anasayfa_resim = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)anasayfa_resim).BeginInit();
            SuspendLayout();
            // 
            // girisyap_buton
            // 
            girisyap_buton.BackColor = Color.Azure;
            girisyap_buton.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            girisyap_buton.ForeColor = SystemColors.ActiveCaption;
            girisyap_buton.Location = new Point(448, 275);
            girisyap_buton.Name = "girisyap_buton";
            girisyap_buton.Size = new Size(127, 52);
            girisyap_buton.TabIndex = 0;
            girisyap_buton.Text = "GİRİŞ YAP";
            girisyap_buton.UseVisualStyleBackColor = false;
            girisyap_buton.Click += girisyap_buton_Click;
            // 
            // uyeol_buton
            // 
            uyeol_buton.BackColor = Color.Azure;
            uyeol_buton.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uyeol_buton.ForeColor = SystemColors.ActiveCaption;
            uyeol_buton.Location = new Point(468, 340);
            uyeol_buton.Name = "uyeol_buton";
            uyeol_buton.Size = new Size(85, 26);
            uyeol_buton.TabIndex = 1;
            uyeol_buton.Text = "ÜYE OL";
            uyeol_buton.UseVisualStyleBackColor = false;
            uyeol_buton.Click += uyeol_buton_Click;
            // 
            // kullaniciadi_label
            // 
            kullaniciadi_label.AutoSize = true;
            kullaniciadi_label.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            kullaniciadi_label.ForeColor = SystemColors.ActiveCaption;
            kullaniciadi_label.Location = new Point(265, 136);
            kullaniciadi_label.Name = "kullaniciadi_label";
            kullaniciadi_label.Size = new Size(142, 23);
            kullaniciadi_label.TabIndex = 2;
            kullaniciadi_label.Text = "KULLANICI ADI :";
            // 
            // şifre_label
            // 
            şifre_label.AutoSize = true;
            şifre_label.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            şifre_label.ForeColor = SystemColors.ActiveCaption;
            şifre_label.Location = new Point(329, 209);
            şifre_label.Name = "şifre_label";
            şifre_label.Size = new Size(64, 23);
            şifre_label.TabIndex = 3;
            şifre_label.Text = "ŞİFRE :";
            // 
            // kullaniciaditxt
            // 
            kullaniciaditxt.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            kullaniciaditxt.Location = new Point(413, 129);
            kullaniciaditxt.Name = "kullaniciaditxt";
            kullaniciaditxt.Size = new Size(255, 30);
            kullaniciaditxt.TabIndex = 4;
            // 
            // sifretxt
            // 
            sifretxt.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            sifretxt.Location = new Point(413, 202);
            sifretxt.Name = "sifretxt";
            sifretxt.Size = new Size(255, 30);
            sifretxt.TabIndex = 5;
            // 
            // anasayfaadi_label
            // 
            anasayfaadi_label.AutoSize = true;
            anasayfaadi_label.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            anasayfaadi_label.ForeColor = SystemColors.ActiveCaption;
            anasayfaadi_label.Location = new Point(388, 41);
            anasayfaadi_label.Name = "anasayfaadi_label";
            anasayfaadi_label.Size = new Size(241, 23);
            anasayfaadi_label.TabIndex = 6;
            anasayfaadi_label.Text = "ROAD ASSİST - YOL YARDIM";
            anasayfaadi_label.Click += anasayfaadi_label_Click;
            // 
            // anasayfa_resim
            // 
            anasayfa_resim.Image = (Image)resources.GetObject("anasayfa_resim.Image");
            anasayfa_resim.Location = new Point(-76, -1);
            anasayfa_resim.Name = "anasayfa_resim";
            anasayfa_resim.Size = new Size(419, 396);
            anasayfa_resim.SizeMode = PictureBoxSizeMode.StretchImage;
            anasayfa_resim.TabIndex = 7;
            anasayfa_resim.TabStop = false;
            // 
            // roadassist
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(779, 407);
            Controls.Add(anasayfaadi_label);
            Controls.Add(sifretxt);
            Controls.Add(kullaniciaditxt);
            Controls.Add(şifre_label);
            Controls.Add(kullaniciadi_label);
            Controls.Add(uyeol_buton);
            Controls.Add(girisyap_buton);
            Controls.Add(anasayfa_resim);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "roadassist";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ROAD ASSİTS";
            ((System.ComponentModel.ISupportInitialize)anasayfa_resim).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button girisyap_buton;
        private Button uyeol_buton;
        private Label kullaniciadi_label;
        private Label şifre_label;
        private TextBox kullaniciaditxt;
        private TextBox sifretxt;
        private Label anasayfaadi_label;
        private PictureBox anasayfa_resim;
    }
}
