namespace YOLYARDIM
{
    partial class anasayfa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(anasayfa));
            faturagor_button = new Button();
            pictureBox_anasayfa = new PictureBox();
            sikayet_durumu = new Button();
            fiyat_listesibutton = new Button();
            sikayetolusturma_button = new Button();
            bilgilerimiguncellebutton = new Button();
            ansayfa_cikis_buton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox_anasayfa).BeginInit();
            SuspendLayout();
            // 
            // faturagor_button
            // 
            faturagor_button.BackColor = SystemColors.ButtonFace;
            faturagor_button.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            faturagor_button.ForeColor = SystemColors.ActiveCaption;
            faturagor_button.Location = new Point(108, 453);
            faturagor_button.Name = "faturagor_button";
            faturagor_button.Size = new Size(229, 93);
            faturagor_button.TabIndex = 4;
            faturagor_button.Text = "FATURALARIMI GÖR";
            faturagor_button.UseVisualStyleBackColor = false;
            // 
            // pictureBox_anasayfa
            // 
            pictureBox_anasayfa.Image = (Image)resources.GetObject("pictureBox_anasayfa.Image");
            pictureBox_anasayfa.Location = new Point(-24, -11);
            pictureBox_anasayfa.Name = "pictureBox_anasayfa";
            pictureBox_anasayfa.Size = new Size(161, 111);
            pictureBox_anasayfa.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox_anasayfa.TabIndex = 6;
            pictureBox_anasayfa.TabStop = false;
            // 
            // sikayet_durumu
            // 
            sikayet_durumu.BackColor = SystemColors.ButtonFace;
            sikayet_durumu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            sikayet_durumu.ForeColor = SystemColors.ActiveCaption;
            sikayet_durumu.Location = new Point(106, 571);
            sikayet_durumu.Name = "sikayet_durumu";
            sikayet_durumu.Size = new Size(229, 93);
            sikayet_durumu.TabIndex = 7;
            sikayet_durumu.Text = "ŞİKAYET DURUMU GÖR";
            sikayet_durumu.UseVisualStyleBackColor = false;
            sikayet_durumu.Click += sikayet_durumu_Click;
            // 
            // fiyat_listesibutton
            // 
            fiyat_listesibutton.BackColor = SystemColors.ButtonFace;
            fiyat_listesibutton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            fiyat_listesibutton.ForeColor = SystemColors.ActiveCaption;
            fiyat_listesibutton.Location = new Point(108, 323);
            fiyat_listesibutton.Name = "fiyat_listesibutton";
            fiyat_listesibutton.Size = new Size(229, 93);
            fiyat_listesibutton.TabIndex = 8;
            fiyat_listesibutton.Text = "FİYAT LİSTESİ";
            fiyat_listesibutton.UseVisualStyleBackColor = false;
            fiyat_listesibutton.Click += fiyat_listesibutton_Click;
            // 
            // sikayetolusturma_button
            // 
            sikayetolusturma_button.BackColor = SystemColors.ButtonFace;
            sikayetolusturma_button.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            sikayetolusturma_button.ForeColor = SystemColors.ActiveCaption;
            sikayetolusturma_button.Location = new Point(108, 75);
            sikayetolusturma_button.Name = "sikayetolusturma_button";
            sikayetolusturma_button.Size = new Size(229, 93);
            sikayetolusturma_button.TabIndex = 9;
            sikayetolusturma_button.Text = "ŞİKAYET OLUŞTURMA";
            sikayetolusturma_button.UseVisualStyleBackColor = false;
            sikayetolusturma_button.Click += sikayetolusturma_button_Click;
            // 
            // bilgilerimiguncellebutton
            // 
            bilgilerimiguncellebutton.BackColor = SystemColors.ButtonFace;
            bilgilerimiguncellebutton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            bilgilerimiguncellebutton.ForeColor = SystemColors.ActiveCaption;
            bilgilerimiguncellebutton.Location = new Point(108, 197);
            bilgilerimiguncellebutton.Name = "bilgilerimiguncellebutton";
            bilgilerimiguncellebutton.Size = new Size(229, 93);
            bilgilerimiguncellebutton.TabIndex = 10;
            bilgilerimiguncellebutton.Text = "BİLGİLERİMİ GÜNCELLE";
            bilgilerimiguncellebutton.UseVisualStyleBackColor = false;
            bilgilerimiguncellebutton.Click += bilgilerimiguncellebutton_Click;
            // 
            // ansayfa_cikis_buton
            // 
            ansayfa_cikis_buton.Location = new Point(376, 697);
            ansayfa_cikis_buton.Name = "ansayfa_cikis_buton";
            ansayfa_cikis_buton.Size = new Size(94, 29);
            ansayfa_cikis_buton.TabIndex = 11;
            ansayfa_cikis_buton.Text = "Çıkış Yap";
            ansayfa_cikis_buton.UseVisualStyleBackColor = true;
            ansayfa_cikis_buton.Click += ansayfa_cikis_buton_Click;
            // 
            // anasayfa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(482, 738);
            Controls.Add(ansayfa_cikis_buton);
            Controls.Add(bilgilerimiguncellebutton);
            Controls.Add(sikayetolusturma_button);
            Controls.Add(fiyat_listesibutton);
            Controls.Add(sikayet_durumu);
            Controls.Add(faturagor_button);
            Controls.Add(pictureBox_anasayfa);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "anasayfa";
            Text = "ANA SAYFA";
            ((System.ComponentModel.ISupportInitialize)pictureBox_anasayfa).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button faturagor_button;
        private PictureBox pictureBox_anasayfa;
        private Button sikayet_durumu;
        private Button fiyat_listesibutton;
        private Button sikayetolusturma_button;
        private Button bilgilerimiguncellebutton;
        private Button ansayfa_cikis_buton;
    }
}