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
    public partial class Form6 : Form
    {
        private List<(string obat, string dosis, int jumlah, int total)> pesanan;
        private int grandTotal;
        private int bayar;
        private int kembali;

        public Form6(List<(string obat, string dosis, int jumlah, int total)> pesanan, int grandTotal, int bayar, int kembali)
        {
            InitializeComponent();
            this.pesanan = pesanan;
            this.grandTotal = grandTotal;
            this.bayar = bayar;
            this.kembali = kembali;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // contoh tampilan di GroupBox gbNota
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== NOTA PEMBELIAN ===\n");

            foreach (var item in pesanan)
            {
                sb.AppendLine($"{item.obat} ({item.dosis}) x{item.jumlah} = Rp {item.total}");
            }

            sb.AppendLine($"\nGrand Total: Rp {grandTotal}");
            sb.AppendLine($"Bayar      : Rp {bayar}");
            sb.AppendLine($"Kembali    : Rp {kembali}");

            // misalnya pakai Label atau TextBox multiline di dalam gbNota
            Label lblNota = new Label();
            lblNota.AutoSize = true;
            lblNota.Text = sb.ToString();
            lblNota.Font = new Font("Arial", 10, FontStyle.Bold);
            lblNota.ForeColor = Color.White;
            lblNota.Location = new Point(20, 30);

            gbNota.Controls.Clear();
            gbNota.Controls.Add(lblNota);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.Show();
            this.Close();
        }
    }
}
