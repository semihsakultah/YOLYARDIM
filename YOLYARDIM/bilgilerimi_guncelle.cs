using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YOLYARDIM
{
    public partial class bilgilerimi_guncelle : Form
    {
        public bilgilerimi_guncelle()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }



        private void parola_button_Click(object sender, EventArgs e)
        {
            sifredegis_panel.Visible = true;
            telno_panel.Visible = false;
        }

        private void telno_buton_Click(object sender, EventArgs e)
        {
            sifredegis_panel.Visible = false;
            telno_panel.Visible = true;
        }

       

        private void backbutton_Click(object sender, EventArgs e)
        {
            anasayfa anasayfa = new anasayfa();
            anasayfa.Show();
            this.Close ();
        }
    }
}
