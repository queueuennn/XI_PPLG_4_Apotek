namespace Apotek
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtLogUser = new TextBox();
            txtLogPassword = new TextBox();
            btnLogin = new Button();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 20F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(543, 34);
            label1.Name = "label1";
            label1.Size = new Size(256, 40);
            label1.TabIndex = 0;
            label1.Text = "Apotek Medica";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(627, 121);
            label2.Name = "label2";
            label2.Size = new Size(91, 33);
            label2.TabIndex = 1;
            label2.Text = "Login";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 14F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(470, 213);
            label3.Name = "label3";
            label3.Size = new Size(122, 27);
            label3.TabIndex = 2;
            label3.Text = "Username";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 14F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(470, 357);
            label4.Name = "label4";
            label4.Size = new Size(117, 27);
            label4.TabIndex = 3;
            label4.Text = "Password";
            // 
            // txtLogUser
            // 
            txtLogUser.BackColor = SystemColors.InactiveCaption;
            txtLogUser.Location = new Point(470, 243);
            txtLogUser.Multiline = true;
            txtLogUser.Name = "txtLogUser";
            txtLogUser.Size = new Size(413, 63);
            txtLogUser.TabIndex = 4;
            // 
            // txtLogPassword
            // 
            txtLogPassword.BackColor = SystemColors.InactiveCaption;
            txtLogPassword.Location = new Point(470, 387);
            txtLogPassword.Multiline = true;
            txtLogPassword.Name = "txtLogPassword";
            txtLogPassword.Size = new Size(413, 63);
            txtLogPassword.TabIndex = 5;
            txtLogPassword.TextChanged += textBox1_TextChanged;
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.SteelBlue;
            btnLogin.Location = new Point(575, 534);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(210, 43);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Cursor = Cursors.Hand;
            label5.Font = new Font("Arial", 10F);
            label5.ForeColor = Color.MidnightBlue;
            label5.Location = new Point(584, 154);
            label5.Name = "label5";
            label5.Size = new Size(180, 19);
            label5.TabIndex = 7;
            label5.Text = "Don't have an account?";
            label5.Click += label5_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1317, 646);
            Controls.Add(label5);
            Controls.Add(btnLogin);
            Controls.Add(txtLogPassword);
            Controls.Add(txtLogUser);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtLogUser;
        private TextBox txtLogPassword;
        private Button btnLogin;
        private Label label5;
    }
}
