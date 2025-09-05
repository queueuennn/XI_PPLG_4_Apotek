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
    public partial class Form3 : Form
    {
      
        public Form3()
        {
            InitializeComponent();
            this.Load += Form3_Load;
            this.nudJumlah1.ValueChanged += nudJumlah1_ValueChanged;
            this.nudJumlah2.ValueChanged += nudJumlah2_ValueChanged;
            this.nudJumlah3.ValueChanged += nudJumlah3_ValueChanged;
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        // mapping obat → (dosis, harga)
        private Dictionary<string, List<(string dosis, int harga)>> obatMap =
     new Dictionary<string, List<(string, int)>>()
 {
    { "Paracetamol", new List<(string, int)> { ("500 mg", 2000), ("250 mg", 1500) } },
    { "Paracetamol Sirup", new List<(string, int)> { ("250 mg/5ml (60ml)", 15000) } },
    { "Ibuprofen", new List<(string, int)> { ("400 mg", 3500) } },
    { "Vitamin C", new List<(string, int)> { ("500 mg", 1500) } },
    { "Vitamin A", new List<(string, int)> { ("200.000 IU", 4000) } },
    { "Oralit", new List<(string, int)> { ("1 sachet (27,9 g)", 3000) } },
    { "Zinc Tablet", new List<(string, int)> { ("20 mg", 2500) } },
    { "Obat Batuk Sirup", new List<(string, int)> { ("100 ml", 18000) } },
    { "Amoxicillin", new List<(string, int)> { ("500 mg tablet", 5000) } },
    { "Cefadroxil", new List<(string, int)> { ("500 mg kapsul", 7000) } },
    { "Multivitamin", new List<(string, int)> { ("1 kaplet", 2500) } },
    { "Antihistamin", new List<(string, int)> { ("10 mg", 5000) } },
    { "Salbutamol", new List<(string, int)> { ("2 mg", 6000) } },
    { "Ambroxol", new List<(string, int)> { ("30 mg", 4000) } }
 };


        // isi comboBox Obat saat form load
        private void Form3_Load(object sender, EventArgs e)
        {
            cmbObat1.Items.AddRange(obatMap.Keys.ToArray());
            cmbObat2.Items.AddRange(obatMap.Keys.ToArray());
            cmbObat3.Items.AddRange(obatMap.Keys.ToArray());

            // default jumlah = 1
            nudJumlah1.Minimum = 1;
            nudJumlah2.Minimum = 1;
            nudJumlah3.Minimum = 1;

            nudJumlah1.Value = 1;
            nudJumlah2.Value = 1;
            nudJumlah3.Value = 1;

            HitungTotal(); // tampilkan nilai awal
        }


        // kalau pilih obat → isi dosis
        private void cmbObat1_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDosis1.Items.Clear();
            if (obatMap.ContainsKey(cmbObat1.Text))
            {
                foreach (var item in obatMap[cmbObat1.Text])
                    cmbDosis1.Items.Add(item.dosis);

                if (cmbDosis1.Items.Count > 0)
                    cmbDosis1.SelectedIndex = 0; // auto pilih dosis pertama
            }
            HitungTotal();
        }

        private void cmbObat2_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDosis2.Items.Clear();
            if (obatMap.ContainsKey(cmbObat1.Text))
            {
                foreach (var item in obatMap[cmbObat1.Text])
                    cmbDosis1.Items.Add(item.dosis);

                if (cmbDosis1.Items.Count > 0)
                    cmbDosis1.SelectedIndex = 0; // auto pilih dosis pertama
            }
            HitungTotal();
        }

        private void cmbObat3_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDosis3.Items.Clear();
            if (obatMap.ContainsKey(cmbObat1.Text))
            {
                foreach (var item in obatMap[cmbObat1.Text])
                    cmbDosis1.Items.Add(item.dosis);

                if (cmbDosis1.Items.Count > 0)
                    cmbDosis1.SelectedIndex = 0; // auto pilih dosis pertama
            }
            HitungTotal();
        }

        // tombol process → hitung total dan grand total
        private void btnProcess_Click(object sender, EventArgs e)
        {
            // hitung total per obat
            int total1 = HitungTotal(cmbObat1.Text, cmbDosis1.Text, (int)nudJumlah1.Value);
            int total2 = HitungTotal(cmbObat2.Text, cmbDosis2.Text, (int)nudJumlah2.Value);
            int total3 = HitungTotal(cmbObat3.Text, cmbDosis3.Text, (int)nudJumlah3.Value);

            // tampilkan total per item
            txtTotal1.Text = total1.ToString();
            txtTotal2.Text = total2.ToString();
            txtTotal3.Text = total3.ToString();

            // hitung grand total
            int grand = total1 + total2 + total3;
            txtGrand.Text = grand.ToString();

            // ambil nominal bayar
            int bayar = int.TryParse(txtBayar.Text, out int b) ? b : 0;
            int kembali = bayar - grand;
            txtKembali.Text = kembali.ToString();

            // simpan pesanan ke list
            var pesanan = new List<(string obat, string dosis, int jumlah, int total)>();
            if (!string.IsNullOrEmpty(cmbObat1.Text))
                pesanan.Add((cmbObat1.Text, cmbDosis1.Text, (int)nudJumlah1.Value, total1));
            if (!string.IsNullOrEmpty(cmbObat2.Text))
                pesanan.Add((cmbObat2.Text, cmbDosis2.Text, (int)nudJumlah2.Value, total2));
            if (!string.IsNullOrEmpty(cmbObat3.Text))
                pesanan.Add((cmbObat3.Text, cmbDosis3.Text, (int)nudJumlah3.Value, total3));

            // buka Form6 dan kirim data
            Form6 f6 = new Form6(pesanan, grand, bayar, kembali);
            f6.Show();
            this.Hide(); // sembunyikan Form3
        }


        // fungsi hitung total
        private int HitungTotal(string obat, string dosis, int jumlah)
        {
            if (string.IsNullOrEmpty(obat) || string.IsNullOrEmpty(dosis) || jumlah == 0) return 0;

            if (obatMap.ContainsKey(obat))
            {
                var harga = obatMap[obat].FirstOrDefault(x => x.dosis == dosis).harga;
                return harga * jumlah;
            }
            return 0;
        }

        private void HitungTotal()
        {
            int total1 = HitungTotal(cmbObat1.Text, cmbDosis1.Text, (int)nudJumlah1.Value);
            int total2 = HitungTotal(cmbObat2.Text, cmbDosis2.Text, (int)nudJumlah2.Value);
            int total3 = HitungTotal(cmbObat3.Text, cmbDosis3.Text, (int)nudJumlah3.Value);

            txtTotal1.Text = total1 > 0 ? total1.ToString() : "";
            txtTotal2.Text = total2 > 0 ? total2.ToString() : "";
            txtTotal3.Text = total3 > 0 ? total3.ToString() : "";

            txtGrand.Text = (total1 + total2 + total3).ToString();
        }


        private void nudJumlah1_ValueChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void nudJumlah2_ValueChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void nudJumlah3_ValueChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }


        // simpan rekomendasi yang dikirim dari Form5
        private List<(string obat, string dosis, int harga)> rekomendasiObat = new List<(string, string, int)>();
        public Form3(List<(string obat, string dosis, int harga)> rekomendasi) : this()
        {
            rekomendasiObat = rekomendasi ?? new List<(string, string, int)>();

            // isi otomatis rekomendasi ke form (jika ada)
            if (rekomendasiObat.Count > 0)
            {
                cmbObat1.Text = rekomendasiObat[0].obat;
                cmbDosis1.Items.Clear();
                if (obatMap.ContainsKey(rekomendasiObat[0].obat))
                    foreach (var it in obatMap[rekomendasiObat[0].obat]) cmbDosis1.Items.Add(it.dosis);
                cmbDosis1.Text = rekomendasiObat[0].dosis;
                nudJumlah1.Value = 1;
            }
            if (rekomendasiObat.Count > 1)
            {
                cmbObat2.Text = rekomendasiObat[1].obat;
                cmbDosis2.Items.Clear();
                if (obatMap.ContainsKey(rekomendasiObat[1].obat))
                    foreach (var it in obatMap[rekomendasiObat[1].obat]) cmbDosis2.Items.Add(it.dosis);
                cmbDosis2.Text = rekomendasiObat[1].dosis;
                nudJumlah2.Value = 1;
            }
            if (rekomendasiObat.Count > 2)
            {
                cmbObat3.Text = rekomendasiObat[2].obat;
                cmbDosis3.Items.Clear();
                if (obatMap.ContainsKey(rekomendasiObat[2].obat))
                    foreach (var it in obatMap[rekomendasiObat[2].obat]) cmbDosis3.Items.Add(it.dosis);
                cmbDosis3.Text = rekomendasiObat[2].dosis;
                nudJumlah3.Value = 1;
            }

            HitungTotal();
        }
        private int GetHargaSelected(string obat, string dosis)
{
    if (string.IsNullOrWhiteSpace(obat)) return 0;
    if (!obatMap.ContainsKey(obat)) return 0;
    var list = obatMap[obat];
    // cari dosis yang cocok; kalau tidak ditemukan pakai dosis pertama (fallback)
    var found = list.FirstOrDefault(x => x.dosis == dosis);
    if (found != default) return found.harga;
    return list.Count > 0 ? list[0].harga : 0;
}

        private void txtBayar_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtBayar.Text, out int bayar) &&
                int.TryParse(txtGrand.Text, out int grandTotal))
            {
                int kembali = bayar - grandTotal;
                if (kembali < 0) kembali = 0; // biar tidak minus
                txtKembali.Text = kembali.ToString();
            }
            else
            {
                txtKembali.Text = "";
            }
        }
        private void cmbDosis1_SelectedIndexChanged(object sender, EventArgs e)
        {
            MessageBox.Show($"Dosis di ComboBox: '{cmbDosis1.Text}'");
           
            HitungTotal();
        }
        private void cmbDosis2_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            HitungTotal();
        }

        private void cmbDosis3_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            HitungTotal();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // kembali ke form keluhan (Form4)
            Form4 f4 = new Form4();
            f4.Show();
            this.Close(); // atau this.Hide();
        }



    }
}
