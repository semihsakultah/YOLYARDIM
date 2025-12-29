namespace YOLYARDIM
{
    partial class bilgilerimi_guncelle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(bilgilerimi_guncelle));
            eskisifre_label = new Label();
            yenisifretekrar_label = new Label();
            yenisifre_label = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            kaydetsifre_buton = new Button();
            sifredegis_panel = new Panel();
            telno_panel = new Panel();
            button1 = new Button();
            textBox5 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            parola_button = new Button();
            telno_buton = new Button();
            backbutton = new PictureBox();
            sifredegis_panel.SuspendLayout();
            telno_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)backbutton).BeginInit();
            SuspendLayout();
            // 
            // eskisifre_label
            // 
            eskisifre_label.AutoSize = true;
            eskisifre_label.Location = new Point(52, 19);
            eskisifre_label.Name = "eskisifre_label";
            eskisifre_label.Size = new Size(85, 20);
            eskisifre_label.TabIndex = 0;
            eskisifre_label.Text = "ESKİ ŞİFRE :";
            // 
            // yenisifretekrar_label
            // 
            yenisifretekrar_label.AutoSize = true;
            yenisifretekrar_label.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            yenisifretekrar_label.Location = new Point(12, 110);
            yenisifretekrar_label.Name = "yenisifretekrar_label";
            yenisifretekrar_label.Size = new Size(127, 17);
            yenisifretekrar_label.TabIndex = 1;
            yenisifretekrar_label.Text = "YENİ ŞİFRE TEKRAR :";
            // 
            // yenisifre_label
            // 
            yenisifre_label.AutoSize = true;
            yenisifre_label.Location = new Point(52, 63);
            yenisifre_label.Name = "yenisifre_label";
            yenisifre_label.Size = new Size(87, 20);
            yenisifre_label.TabIndex = 2;
            yenisifre_label.Text = "YENİ ŞİFRE :";
            yenisifre_label.Click += label3_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(169, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(169, 105);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 4;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(169, 56);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 5;
            // 
            // kaydetsifre_buton
            // 
            kaydetsifre_buton.Location = new Point(115, 151);
            kaydetsifre_buton.Name = "kaydetsifre_buton";
            kaydetsifre_buton.Size = new Size(94, 29);
            kaydetsifre_buton.TabIndex = 6;
            kaydetsifre_buton.Text = "Değiştir";
            kaydetsifre_buton.UseVisualStyleBackColor = true;
            // 
            // sifredegis_panel
            // 
            sifredegis_panel.Controls.Add(textBox1);
            sifredegis_panel.Controls.Add(kaydetsifre_buton);
            sifredegis_panel.Controls.Add(textBox3);
            sifredegis_panel.Controls.Add(yenisifretekrar_label);
            sifredegis_panel.Controls.Add(yenisifre_label);
            sifredegis_panel.Controls.Add(textBox2);
            sifredegis_panel.Controls.Add(eskisifre_label);
            sifredegis_panel.Location = new Point(128, 12);
            sifredegis_panel.Name = "sifredegis_panel";
            sifredegis_panel.Size = new Size(310, 195);
            sifredegis_panel.TabIndex = 9;
            sifredegis_panel.Visible = false;
            // 
            // telno_panel
            // 
            telno_panel.Controls.Add(button1);
            telno_panel.Controls.Add(textBox5);
            telno_panel.Controls.Add(label1);
            telno_panel.Controls.Add(label2);
            telno_panel.Location = new Point(128, 12);
            telno_panel.Name = "telno_panel";
            telno_panel.Size = new Size(310, 195);
            telno_panel.TabIndex = 10;
            telno_panel.Visible = false;
            // 
            // button1
            // 
            button1.ForeColor = SystemColors.ActiveCaption;
            button1.Location = new Point(115, 138);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 6;
            button1.Text = "Değiştir";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Segoe UI", 12F);
            textBox5.Location = new Point(132, 80);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(156, 34);
            textBox5.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.ForeColor = SystemColors.ActiveCaption;
            label1.Location = new Point(30, 12);
            label1.Name = "label1";
            label1.Size = new Size(258, 35);
            label1.TabIndex = 1;
            label1.Text = "TEL NO GÜNCELLEME";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.ForeColor = SystemColors.ActiveCaption;
            label2.Location = new Point(30, 80);
            label2.Name = "label2";
            label2.Size = new Size(96, 30);
            label2.TabIndex = 2;
            label2.Text = "TEL NO :";
            // 
            // parola_button
            // 
            parola_button.Font = new Font("Segoe UI", 11F);
            parola_button.ForeColor = SystemColors.ActiveCaption;
            parola_button.Location = new Point(12, 69);
            parola_button.Name = "parola_button";
            parola_button.Size = new Size(94, 29);
            parola_button.TabIndex = 11;
            parola_button.Text = "PAROLA";
            parola_button.UseVisualStyleBackColor = true;
            parola_button.Click += parola_button_Click;
            // 
            // telno_buton
            // 
            telno_buton.Font = new Font("Segoe UI", 11F);
            telno_buton.ForeColor = SystemColors.ActiveCaption;
            telno_buton.Location = new Point(12, 117);
            telno_buton.Name = "telno_buton";
            telno_buton.Size = new Size(94, 29);
            telno_buton.TabIndex = 12;
            telno_buton.Text = "TEL NO";
            telno_buton.UseVisualStyleBackColor = true;
            telno_buton.Click += telno_buton_Click;
            // 
            // backbutton
            // 
            backbutton.Image = (Image)resources.GetObject("backbutton.Image");
            backbutton.Location = new Point(12, 12);
            backbutton.Name = "backbutton";
            backbutton.Size = new Size(42, 41);
            backbutton.SizeMode = PictureBoxSizeMode.StretchImage;
            backbutton.TabIndex = 13;
            backbutton.TabStop = false;
            backbutton.Click += backbutton_Click;
            // 
            // bilgilerimi_guncelle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(462, 240);
            Controls.Add(backbutton);
            Controls.Add(telno_buton);
            Controls.Add(parola_button);
            Controls.Add(telno_panel);
            Controls.Add(sifredegis_panel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "bilgilerimi_guncelle";
            Text = "BİLGİLERİMİ GÜNCELLE";
            sifredegis_panel.ResumeLayout(false);
            sifredegis_panel.PerformLayout();
            telno_panel.ResumeLayout(false);
            telno_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)backbutton).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label eskisifre_label;
        private Label yenisifretekrar_label;
        private Label yenisifre_label;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button kaydetsifre_buton;
        private Panel sifredegis_panel;
        private Panel telno_panel;
        private Button button1;
        private TextBox textBox5;
        private Label label1;
        private Label label2;
        private Button parola_button;
        private Button telno_buton;
        private PictureBox backbutton;
    }
}