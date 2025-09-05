using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Apotek
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            // "Already have an account?" → balik ke login
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRegUser.Text) || string.IsNullOrWhiteSpace(txtRegPassword.Text))
            {
                MessageBox.Show("Lengkapi data registrasi!");
                return;
            }

            // Simpan data ke local storage (contoh pakai Settings)
            Properties.Settings.Default.Username = txtRegUser.Text;
            Properties.Settings.Default.Password = txtRegPassword.Text;
            Properties.Settings.Default.Save();

            MessageBox.Show("Registrasi berhasil! Silakan login.");

            // Arahkan balik ke Form1 (Login)
            Form1 login = new Form1();
            login.Show();
            this.Close(); // tutup Form Register
        }


    }
}
