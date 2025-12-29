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
    public partial class uyelikolusuturmaform : Form
    {
        public uyelikolusuturmaform()
        {
            InitializeComponent();
        }

        private void uyelik_label_Click(object sender, EventArgs e)
        {

        }

        

        private void uyelik_geri_Click_1(object sender, EventArgs e)
        {
            roadassist roadassist = new roadassist();
            roadassist.Show();
            this.Hide();
        }
    }
}
