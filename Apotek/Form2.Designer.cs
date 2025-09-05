namespace Apotek
{
    partial class Form2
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
            label5 = new Label();
            btnRegister = new Button();
            txtRegPassword = new TextBox();
            txtRegUser = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            rbPria = new RadioButton();
            rbWanita = new RadioButton();
            txtNama = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Cursor = Cursors.Hand;
            label5.Font = new Font("Arial", 10F);
            label5.ForeColor = Color.MidnightBlue;
            label5.Location = new Point(601, 153);
            label5.Name = "label5";
            label5.Size = new Size(199, 19);
            label5.TabIndex = 15;
            label5.Text = "Already have an account?";
            label5.Click += label5_Click;
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.SteelBlue;
            btnRegister.Location = new Point(595, 639);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(210, 43);
            btnRegister.TabIndex = 14;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtRegPassword
            // 
            txtRegPassword.BackColor = SystemColors.InactiveCaption;
            txtRegPassword.Location = new Point(490, 492);
            txtRegPassword.Multiline = true;
            txtRegPassword.Name = "txtRegPassword";
            txtRegPassword.Size = new Size(413, 63);
            txtRegPassword.TabIndex = 13;
            // 
            // txtRegUser
            // 
            txtRegUser.BackColor = SystemColors.InactiveCaption;
            txtRegUser.Location = new Point(490, 348);
            txtRegUser.Multiline = true;
            txtRegUser.Name = "txtRegUser";
            txtRegUser.Size = new Size(413, 63);
            txtRegUser.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 14F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(490, 462);
            label4.Name = "label4";
            label4.Size = new Size(117, 27);
            label4.TabIndex = 11;
            label4.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 14F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(490, 318);
            label3.Name = "label3";
            label3.Size = new Size(122, 27);
            label3.TabIndex = 10;
            label3.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(636, 120);
            label2.Name = "label2";
            label2.Size = new Size(127, 33);
            label2.TabIndex = 9;
            label2.Text = "Register";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 20F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(569, 33);
            label1.Name = "label1";
            label1.Size = new Size(256, 40);
            label1.TabIndex = 8;
            label1.Text = "Apotek Medica";
            // 
            // rbPria
            // 
            rbPria.AutoSize = true;
            rbPria.Location = new Point(495, 589);
            rbPria.Name = "rbPria";
            rbPria.Size = new Size(55, 24);
            rbPria.TabIndex = 16;
            rbPria.TabStop = true;
            rbPria.Text = "Pria";
            rbPria.UseVisualStyleBackColor = true;
            // 
            // rbWanita
            // 
            rbWanita.AutoSize = true;
            rbWanita.Location = new Point(668, 589);
            rbWanita.Name = "rbWanita";
            rbWanita.Size = new Size(76, 24);
            rbWanita.TabIndex = 17;
            rbWanita.TabStop = true;
            rbWanita.Text = "Wanita";
            rbWanita.UseVisualStyleBackColor = true;
            // 
            // txtNama
            // 
            txtNama.BackColor = SystemColors.InactiveCaption;
            txtNama.Location = new Point(490, 225);
            txtNama.Multiline = true;
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(413, 63);
            txtNama.TabIndex = 19;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial", 14F);
            label6.ForeColor = Color.White;
            label6.Location = new Point(490, 195);
            label6.Name = "label6";
            label6.Size = new Size(175, 27);
            label6.TabIndex = 18;
            label6.Text = "Nama Lengkap";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1404, 732);
            Controls.Add(txtNama);
            Controls.Add(label6);
            Controls.Add(rbWanita);
            Controls.Add(rbPria);
            Controls.Add(label5);
            Controls.Add(btnRegister);
            Controls.Add(txtRegPassword);
            Controls.Add(txtRegUser);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Button btnRegister;
        private TextBox txtRegPassword;
        private TextBox txtRegUser;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private RadioButton rbPria;
        private RadioButton rbWanita;
        private TextBox txtNama;
        private Label label6;
    }
}