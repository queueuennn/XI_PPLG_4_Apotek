namespace Apotek
{
    partial class Form5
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
            gbHasil = new GroupBox();
            btnBeli = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(658, 127);
            label2.Name = "label2";
            label2.Size = new Size(82, 33);
            label2.TabIndex = 7;
            label2.Text = "Hasil";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 20F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(569, 43);
            label1.Name = "label1";
            label1.Size = new Size(256, 40);
            label1.TabIndex = 6;
            label1.Text = "Apotek Medica";
            // 
            // gbHasil
            // 
            gbHasil.Location = new Point(425, 194);
            gbHasil.Name = "gbHasil";
            gbHasil.Size = new Size(543, 368);
            gbHasil.TabIndex = 8;
            gbHasil.TabStop = false;
            gbHasil.Text = "Hasil";
            // 
            // btnBeli
            // 
            btnBeli.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBeli.ForeColor = Color.SteelBlue;
            btnBeli.Location = new Point(758, 596);
            btnBeli.Name = "btnBeli";
            btnBeli.Size = new Size(210, 43);
            btnBeli.TabIndex = 7;
            btnBeli.Text = "Beli Obat";
            btnBeli.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.SteelBlue;
            btnCancel.Location = new Point(530, 596);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(210, 43);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1396, 694);
            Controls.Add(btnCancel);
            Controls.Add(btnBeli);
            Controls.Add(gbHasil);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form5";
            Text = "Form5";
            Load += Form5_Load;
            ResumeLayout(false);
            PerformLayout();
            this.Load += new System.EventHandler(this.Form5_Load);
            btnBeli.Click += btnBeli_Click;
        }

        #endregion

        private Label label2;
        private Label label1;
        private GroupBox gbHasil;
        private Button btnBeli;
        private Button btnCancel;
    }
}