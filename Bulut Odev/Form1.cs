namespace Bulut_Odev
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string KullaniciAdi = textBox1.Text;
            string Sifre = textBox2.Text;

            if (KullaniciAdi == "Volkan" && Sifre == "123")
            {
                MessageBox.Show("Hoşgeldin,"+KullaniciAdi+"!");
                Form2 form2 = new Form2();
                form2.Show();
                
            }
            else
            {
                MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre!");
            }

        }
    }
}
