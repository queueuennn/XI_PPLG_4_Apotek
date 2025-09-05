namespace Apotek
{
    partial class Form6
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
            label3 = new Label();
            gbNota = new GroupBox();
            btnHome = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(614, 123);
            label2.Name = "label2";
            label2.Size = new Size(200, 33);
            label2.TabIndex = 5;
            label2.Text = "Terima Kasih!";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 20F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(586, 38);
            label1.Name = "label1";
            label1.Size = new Size(256, 40);
            label1.TabIndex = 4;
            label1.Text = "Apotek Medica";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(237, 180);
            label3.Name = "label3";
            label3.Size = new Size(914, 21);
            label3.TabIndex = 6;
            label3.Text = "Terima kasih atas pembelian Anda. Anda dapat mengambil obat Anda di cabang Apotek Medica terdekat.";
            // 
            // gbNota
            // 
            gbNota.Location = new Point(423, 227);
            gbNota.Name = "gbNota";
            gbNota.Size = new Size(565, 387);
            gbNota.TabIndex = 7;
            gbNota.TabStop = false;
            gbNota.Text = "Nota";
            // 
            // btnHome
            // 
            btnHome.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.SteelBlue;
            btnHome.Location = new Point(778, 632);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(210, 43);
            btnHome.TabIndex = 24;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);

            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1417, 697);
            Controls.Add(btnHome);
            Controls.Add(gbNota);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form6";
            Text = "Form6";
            Load += Form6_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Label label3;
        private GroupBox gbNota;
        private Button btnHome;
    }
}