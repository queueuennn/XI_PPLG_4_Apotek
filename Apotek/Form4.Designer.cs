namespace Apotek
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label2 = new Label();
            label1 = new Label();
            groupBox1 = new GroupBox();
            label3 = new Label();
            cmbKeluhan3 = new ComboBox();
            cmbKeluhan2 = new ComboBox();
            cmbKeluhan1 = new ComboBox();
            btnNext = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(619, 117);
            label2.Name = "label2";
            label2.Size = new Size(126, 33);
            label2.TabIndex = 5;
            label2.Text = "Keluhan";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 20F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(553, 40);
            label1.Name = "label1";
            label1.Size = new Size(256, 40);
            label1.TabIndex = 4;
            label1.Text = "Apotek Medica";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cmbKeluhan3);
            groupBox1.Controls.Add(cmbKeluhan2);
            groupBox1.Controls.Add(cmbKeluhan1);
            groupBox1.Location = new Point(224, 228);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(919, 251);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Keluhan";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 10.8F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(278, 23);
            label3.Name = "label3";
            label3.Size = new Size(370, 21);
            label3.TabIndex = 3;
            label3.Text = "Apa Keluhan Penyakit yang Kamu Rasai?";
            // 
            // cmbKeluhan3
            // 
            cmbKeluhan3.FormattingEnabled = true;
            cmbKeluhan3.Items.AddRange(new object[] { "Kemerahan pada Kulit / Ruam", "Sesak Napas", "Diare" });
            cmbKeluhan3.Location = new Point(265, 188);
            cmbKeluhan3.Name = "cmbKeluhan3";
            cmbKeluhan3.Size = new Size(392, 28);
            cmbKeluhan3.TabIndex = 2;
            cmbKeluhan3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
            // 
            // cmbKeluhan2
            // 
            cmbKeluhan2.FormattingEnabled = true;
            cmbKeluhan2.Items.AddRange(new object[] { "Nyeri Otot / Sendi", "Hidung Tersumbat / Pilek", "Mual / Muntah" });
            cmbKeluhan2.Location = new Point(265, 131);
            cmbKeluhan2.Name = "cmbKeluhan2";
            cmbKeluhan2.Size = new Size(392, 28);
            cmbKeluhan2.TabIndex = 1;
            // 
            // cmbKeluhan1
            // 
            cmbKeluhan1.FormattingEnabled = true;
            cmbKeluhan1.Items.AddRange(new object[] { "Demam", "Batuk", "Sakit Kepala" });
            cmbKeluhan1.Location = new Point(265, 74);
            cmbKeluhan1.Name = "cmbKeluhan1";
            cmbKeluhan1.Size = new Size(392, 28);
            cmbKeluhan1.TabIndex = 0;
            cmbKeluhan1.SelectedIndexChanged += cmbKeluhan1_SelectedIndexChanged;
            // 
            // btnNext
            // 
            btnNext.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNext.ForeColor = Color.SteelBlue;
            btnNext.Location = new Point(933, 537);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(210, 43);
            btnNext.TabIndex = 8;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1360, 730);
            Controls.Add(btnNext);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form4";
            Text = "Form4";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private GroupBox groupBox1;
        private ComboBox cmbKeluhan3;
        private ComboBox cmbKeluhan2;
        private ComboBox cmbKeluhan1;
        private Button btnNext;
        private Label label3;
    }
}