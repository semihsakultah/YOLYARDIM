using System.Data.SQLite;


namespace YOLYARDIM
{
    public partial class roadassist : Form
    {
        public roadassist()
        {
            InitializeComponent();
        }

        private void anasayfaadi_label_Click(object sender, EventArgs e)
        {

        }
        
        private void girisyap_buton_Click(object sender, EventArgs e)
        {
            
            anasayfa anasayfa = new anasayfa();
            anasayfa.Show();
            this.Hide();
        }

        private void uyeol_buton_Click(object sender, EventArgs e)
        {
            uyelikolusuturmaform uyelikolusuturmaform = new uyelikolusuturmaform(); 
            uyelikolusuturmaform.Show();
            this.Hide();    
        }
    }
}
