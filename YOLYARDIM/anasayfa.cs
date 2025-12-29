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
    public partial class anasayfa : Form
    {
        public anasayfa()
        {
            InitializeComponent();
        }


        private void sikayet_durumu_Click(object sender, EventArgs e)
        {

        }

        private void sikayetolusturma_button_Click(object sender, EventArgs e)
        {
            sikayet_olusturma sikayet_Olusturma = new sikayet_olusturma();
            sikayet_Olusturma.Show();
            this.Close();
        }



        private void bilgilerimiguncellebutton_Click(object sender, EventArgs e)
        {
            bilgilerimi_guncelle bilgilerimi_Guncelle = new bilgilerimi_guncelle();
            bilgilerimi_Guncelle.Show();
            this.Close();
        }

        private void fiyat_listesibutton_Click(object sender, EventArgs e)
        {
            fiyat_listesi fiyat_Listesi = new fiyat_listesi();
            fiyat_Listesi.Show();
            this.Close();
        }

        private void ansayfa_cikis_buton_Click(object sender, EventArgs e)
        {
            roadassist roadassist = new roadassist();
            roadassist.Show();
            this.Hide();
        }
    }
}
