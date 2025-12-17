namespace CinemaManagement
{
    partial class dangKy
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
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            linkLabel1 = new LinkLabel();
            button1 = new Button();
            textBox3 = new TextBox();
            txtFullName = new TextBox();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 85);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.PlaceholderText = "Mật khẩu:";
            textBox2.Size = new Size(373, 27);
            textBox2.TabIndex = 7;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 52);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Tên đăng nhập:";
            textBox1.Size = new Size(373, 27);
            textBox1.TabIndex = 6;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(148, 218);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(237, 20);
            linkLabel1.TabIndex = 5;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Đã có tài khoản? Đăng nhập ngay!";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // button1
            // 
            button1.Location = new Point(12, 186);
            button1.Name = "button1";
            button1.Size = new Size(373, 29);
            button1.TabIndex = 4;
            button1.Text = "ĐĂNG KÝ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(12, 118);
            textBox3.Name = "textBox3";
            textBox3.PasswordChar = '*';
            textBox3.PlaceholderText = "Xác nhận mật khẩu:";
            textBox3.Size = new Size(373, 27);
            textBox3.TabIndex = 14;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(12, 19);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Họ và tên đầy đủ:";
            txtFullName.Size = new Size(373, 27);
            txtFullName.TabIndex = 15;
            // 
            // dangKy
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(403, 280);
            Controls.Add(txtFullName);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(linkLabel1);
            Controls.Add(button1);
            Name = "dangKy";
            Text = "dangKy";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox2;
        private TextBox textBox1;
        private LinkLabel linkLabel1;
        private Button button1;
        private TextBox textBox3;
        private TextBox txtFullName;
    }
}