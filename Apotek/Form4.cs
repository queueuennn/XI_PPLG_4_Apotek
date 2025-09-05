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
    using System.Collections.Generic;
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private Dictionary<(string, string, string), string> penyakitMap = new Dictionary<(string, string, string), string>
        {
            { ("Demam", "Nyeri Otot / Sendi", "Kemerahan pada Kulit / Ruam"), "Demam Berdarah (DBD)" },
            { ("Demam", "Nyeri Otot / Sendi", "Sesak Napas"), "Influenza Berat" },
            { ("Demam", "Nyeri Otot / Sendi", "Diare"), "Tifus" },
            { ("Demam", "Hidung Tersumbat / Pilek", "Kemerahan pada Kulit / Ruam"), "Campak" },
            { ("Demam", "Hidung Tersumbat / Pilek", "Sesak Napas"), "Pneumonia" },
            { ("Demam", "Hidung Tersumbat / Pilek", "Diare"), "Infeksi Virus Umum" },
            { ("Demam", "Mual / Muntah", "Kemerahan pada Kulit / Ruam"), "Campak / DBD ringan" },
            { ("Demam", "Mual / Muntah", "Sesak Napas"), "Bronkitis Akut" },
            { ("Demam", "Mual / Muntah", "Diare"), "Gastroenteritis" },
            { ("Batuk", "Nyeri Otot / Sendi", "Kemerahan pada Kulit / Ruam"), "ISPA" },
            { ("Batuk", "Nyeri Otot / Sendi", "Sesak Napas"), "Bronkitis" },
            { ("Batuk", "Nyeri Otot / Sendi", "Diare"), "Infeksi Virus" },
            { ("Batuk", "Hidung Tersumbat / Pilek", "Kemerahan pada Kulit / Ruam"), "Flu" },
            { ("Batuk", "Hidung Tersumbat / Pilek", "Sesak Napas"), "Pneumonia Ringan" },
            { ("Batuk", "Hidung Tersumbat / Pilek", "Diare"), "Flu Disertai Gangguan Pencernaan" },
            { ("Batuk", "Mual / Muntah", "Kemerahan pada Kulit / Ruam"), "Flu dengan Reaksi Alergi" },
            { ("Batuk", "Mual / Muntah", "Sesak Napas"), "Asma / Bronkitis" },
            { ("Batuk", "Mual / Muntah", "Diare"), "Infeksi Virus (Flu Perut)" },
            { ("Sakit Kepala", "Nyeri Otot / Sendi", "Kemerahan pada Kulit / Ruam"), "Campak" },
            { ("Sakit Kepala", "Nyeri Otot / Sendi", "Sesak Napas"), "Sinusitis + Komplikasi" },
            { ("Sakit Kepala", "Nyeri Otot / Sendi", "Diare"), "Migrain dengan Dehidrasi" },
            { ("Sakit Kepala", "Hidung Tersumbat / Pilek", "Kemerahan pada Kulit / Ruam"), "Sinusitis Alergi" },
            { ("Sakit Kepala", "Hidung Tersumbat / Pilek", "Sesak Napas"), "Sinusitis Kronis" },
            { ("Sakit Kepala", "Hidung Tersumbat / Pilek", "Diare"), "Infeksi Virus Ringan" },
            { ("Sakit Kepala", "Mual / Muntah", "Kemerahan pada Kulit / Ruam"), "Migrain dengan Reaksi Kulit" },
            { ("Sakit Kepala", "Mual / Muntah", "Sesak Napas"), "Migrain dengan Komplikasi Pernapasan" },
            { ("Sakit Kepala", "Mual / Muntah", "Diare"), "Keracunan Makanan" }
        };

        private void btnNext_Click(object sender, EventArgs e)
        {
            string g1 = cmbKeluhan1.SelectedItem?.ToString();
            string g2 = cmbKeluhan2.SelectedItem?.ToString();
            string g3 = cmbKeluhan3.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(g1) || string.IsNullOrEmpty(g2) || string.IsNullOrEmpty(g3))
            {
                MessageBox.Show("Harap pilih semua gejala terlebih dahulu!",
                                "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // hentikan proses supaya tidak lanjut ke Form5
            }

            // 🔹 DEBUG: cek apakah input sesuai
            MessageBox.Show($"DEBUG:\ng1={g1}\ng2={g2}\ng3={g3}");
              
            string penyakit;

            if (g1 != null && g2 != null && g3 != null &&
                penyakitMap.TryGetValue((g1, g2, g3), out penyakit))
            {
                // Ditemukan di mapping
            }
            else
            {
                penyakit = "Tidak dikenali / perlu pemeriksaan lebih lanjut";
            }

            Form5 hasilForm = new Form5(penyakit);
            hasilForm.Show();
            this.Hide();
        }


        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbKeluhan1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbKeluhan2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
