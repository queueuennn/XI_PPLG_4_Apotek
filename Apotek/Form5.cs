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
    public partial class Form5 : Form
    {
        private string _hasil;

        public class InfoPenyakit
        {
            public string Kelas { get; set; }
            public string Himbauan { get; set; }
            public List<(string obat, string dosis, int harga)> RekomendasiObat { get; set; }
        }

        private Dictionary<string, InfoPenyakit> infoPenyakit =
            new Dictionary<string, InfoPenyakit>(StringComparer.OrdinalIgnoreCase)
        {
    { "Demam Berdarah (DBD)", new InfoPenyakit {
        Kelas = "Gawat",
        Himbauan = "Segera ke rumah sakit, jangan menunda.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Paracetamol", "500 mg", 2000),
            ("Oralit", "1 sachet", 3000),
            ("Zinc Tablet", "20 mg", 2500)
        }
    }},
    { "Influenza Berat", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Banyak istirahat, minum air hangat, segera ke dokter bila parah.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Paracetamol", "500 mg", 2000),
            ("Vitamin C", "500 mg", 1500),
            ("Obat Batuk Sirup", "100 ml", 18000)
        }
    }},
    { "Tifus", new InfoPenyakit {
        Kelas = "Gawat",
        Himbauan = "Periksakan diri ke dokter, hindari makanan berat/pedas.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Cefadroxil", "500 mg kapsul", 7000),
            ("Paracetamol", "500 mg", 2000),
            ("Oralit", "1 sachet", 3000)
        }
    }},
    { "Campak", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Isolasi diri, konsumsi vitamin A.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Vitamin A", "200.000 IU", 4000),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Pneumonia", new InfoPenyakit {
        Kelas = "Gawat",
        Himbauan = "Segera konsultasi ke dokter, perhatikan pernapasan.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Amoxicillin", "500 mg tablet", 5000),
            ("Paracetamol", "500 mg", 2000),
            ("Obat Batuk Sirup", "100 ml", 18000)
        }
    }},
    { "Infeksi Virus Umum", new InfoPenyakit {
        Kelas = "Ringan",
        Himbauan = "Cukupkan istirahat dan konsumsi cairan.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Vitamin C", "500 mg", 1500),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Campak / DBD ringan", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Awasi kondisi, bila parah segera ke RS.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Vitamin A", "200.000 IU", 4000),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Bronkitis Akut", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Gunakan masker, hindari rokok.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Ambroxol", "30 mg", 4000),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Gastroenteritis", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Minum cairan cukup, makan makanan lunak.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Oralit", "1 sachet", 3000),
            ("Zinc Tablet", "20 mg", 2500),
            ("Paracetamol Sirup", "250 mg/5ml (60ml)", 15000)
        }
    }},
    { "ISPA", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Gunakan masker, banyak istirahat.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Paracetamol", "500 mg", 2000),
            ("Obat Batuk Sirup", "100 ml", 18000),
            ("Vitamin C", "500 mg", 1500)
        }
    }},
    { "Bronkitis", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Gunakan masker, istirahat cukup.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Ambroxol", "30 mg", 4000),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Infeksi Virus", new InfoPenyakit {
        Kelas = "Ringan",
        Himbauan = "Perbanyak cairan, konsumsi vitamin.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Vitamin C", "500 mg", 1500),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Flu", new InfoPenyakit {
        Kelas = "Ringan",
        Himbauan = "Istirahat cukup, minum air hangat.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Paracetamol", "500 mg", 2000),
            ("Vitamin C", "500 mg", 1500),
            ("Obat Batuk Sirup", "100 ml", 18000)
        }
    }},
    { "Pneumonia Ringan", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Segera periksa bila makin parah.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Amoxicillin", "500 mg tablet", 5000),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Flu Disertai Gangguan Pencernaan", new InfoPenyakit {
        Kelas = "Ringan",
        Himbauan = "Istirahat, cukup minum cairan.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Paracetamol", "500 mg", 2000),
            ("Oralit", "1 sachet", 3000)
        }
    }},
    { "Flu dengan Reaksi Alergi", new InfoPenyakit {
        Kelas = "Ringan",
        Himbauan = "Hindari alergen, cukup istirahat.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Antihistamin", "10 mg", 5000),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Asma / Bronkitis", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Gunakan inhaler bila diresepkan, hindari debu.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Salbutamol", "2 mg", 6000),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Infeksi Virus (Flu Perut)", new InfoPenyakit {
        Kelas = "Ringan",
        Himbauan = "Minum cairan cukup, istirahat.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Oralit", "1 sachet", 3000),
            ("Zinc Tablet", "20 mg", 2500)
        }
    }},
    { "Sinusitis + Komplikasi", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Gunakan uap hangat, periksa ke THT.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Antihistamin", "10 mg", 5000),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Migrain dengan Dehidrasi", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Perbanyak minum air, hindari stres.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Ibuprofen", "400 mg", 3500),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Sinusitis Alergi", new InfoPenyakit {
        Kelas = "Ringan",
        Himbauan = "Hindari debu dan alergen.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Antihistamin", "10 mg", 5000),
            ("Vitamin C", "500 mg", 1500)
        }
    }},
    { "Sinusitis Kronis", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Periksa ke THT, konsumsi obat sesuai resep.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Antihistamin", "10 mg", 5000),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Infeksi Virus Ringan", new InfoPenyakit {
        Kelas = "Ringan",
        Himbauan = "Cukup istirahat, minum vitamin.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Vitamin C", "500 mg", 1500),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Migrain dengan Reaksi Kulit", new InfoPenyakit {
        Kelas = "Ringan",
        Himbauan = "Kurangi stres, tidur cukup.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Ibuprofen", "400 mg", 3500),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Migrain dengan Komplikasi Pernapasan", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Segera ke dokter bila sulit bernapas.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Ibuprofen", "400 mg", 3500),
            ("Paracetamol", "500 mg", 2000)
        }
    }},
    { "Keracunan Makanan", new InfoPenyakit {
        Kelas = "Sedang",
        Himbauan = "Minum air cukup, segera ke RS bila parah.",
        RekomendasiObat = new List<(string, string, int)> {
            ("Oralit", "1 sachet", 3000),
            ("Zinc Tablet", "20 mg", 2500)
        }
    }},
        };


        public Form5(string hasil)
        {
            InitializeComponent();
            _hasil = hasil;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            gbHasil.Controls.Clear();

            // Judul penyakit
            Label lblPenyakit = new Label();
            lblPenyakit.Text = "Penyakit: " + _hasil;
            lblPenyakit.AutoSize = true;
            lblPenyakit.ForeColor = Color.White;
            lblPenyakit.Font = new Font("Arial", 12, FontStyle.Bold);
            lblPenyakit.Top = 20;
            lblPenyakit.Left = 20;
            gbHasil.Controls.Add(lblPenyakit);

            if (infoPenyakit.ContainsKey(_hasil))
            {
                var info = infoPenyakit[_hasil];

                Label lblKelas = new Label();
                lblKelas.Text = "Kelas: " + info.Kelas;
                lblKelas.AutoSize = true;
                lblKelas.ForeColor = Color.White;
                lblKelas.Font = new Font("Arial", 12);
                lblKelas.Top = 50;
                lblKelas.Left = 20;
                gbHasil.Controls.Add(lblKelas);

                Label lblHimbauan = new Label();
                lblHimbauan.Text = "Himbauan: " + info.Himbauan;
                lblHimbauan.AutoSize = true;
                lblHimbauan.ForeColor = Color.White;
                lblHimbauan.Font = new Font("Arial", 12);
                lblHimbauan.Top = 80;
                lblHimbauan.Left = 20;
                gbHasil.Controls.Add(lblHimbauan);

                int y = 110;
                foreach (var obat in info.RekomendasiObat)
                {
                    Label lblObat = new Label();
                    lblObat.Text = $"- {obat.obat} ({obat.dosis}) - Rp {obat.harga}";
                    lblObat.AutoSize = true;
                    lblObat.ForeColor = Color.White;
                    lblObat.Font = new Font("Arial", 12);
                    lblObat.Top = y;
                    lblObat.Left = 40;
                    gbHasil.Controls.Add(lblObat);
                    y += 30;
                }
            }
            else
            {
                Label lblUnknown = new Label();
                lblUnknown.Text = "Kelas: Tidak diketahui\nHimbauan: Perlu pemeriksaan lebih lanjut.";
                lblUnknown.AutoSize = true;
                lblUnknown.ForeColor = Color.White;
                lblUnknown.Font = new Font("Arial", 12);
                lblUnknown.Top = 50;
                lblUnknown.Left = 20;
                gbHasil.Controls.Add(lblUnknown);
            }
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            // kembali ke Form4
            Form4 f4 = new Form4();
            f4.Show();
            this.Close(); // tutup Form5
        }
        private void btnNextToPembelian_Click(object sender, EventArgs e)
        {
            if (infoPenyakit.ContainsKey(_hasil))
            {
                var rekomendasi = infoPenyakit[_hasil].RekomendasiObat;
                Form3 formPembelian = new Form3(rekomendasi);
                formPembelian.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Tidak ada rekomendasi obat untuk penyakit ini.");
            }
        }
        private void btnBeli_Click(object sender, EventArgs e)
        {
            if (infoPenyakit.ContainsKey(_hasil))
            {
                var rekomendasi = infoPenyakit[_hasil].RekomendasiObat;

                // buka Form3 sambil bawa data rekomendasi
                Form3 formPembelian = new Form3(rekomendasi);
                formPembelian.Show();
                this.Hide();  // sembunyikan Form5
            }
            else
            {
                MessageBox.Show("Tidak ada rekomendasi obat untuk penyakit ini.");
            }
        }

    };
        
    }   
