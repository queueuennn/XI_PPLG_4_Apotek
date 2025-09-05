namespace Apotek
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form2 reg = new Form2();
            reg.Show();
            this.Hide();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string savedUser = Properties.Settings.Default.Username;
            string savedPass = Properties.Settings.Default.Password;

            if (string.IsNullOrEmpty(savedUser) || string.IsNullOrEmpty(savedPass))
            {
                MessageBox.Show("Belum ada akun. Silakan registrasi dulu.");
                Form2 reg = new Form2();
                reg.Show();
                this.Hide();
            }
            else if (txtLogUser.Text == savedUser && txtLogPassword.Text == savedPass)
            {
                MessageBox.Show("Login berhasil!");
                Form4 keluhan = new Form4();
                keluhan.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau Password salah!");
            }
        }
    }
}
