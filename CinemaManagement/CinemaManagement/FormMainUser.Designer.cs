namespace CinemaManagement
{
    partial class FormMainUser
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
            panel1 = new Panel();
            btnAccount = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnLogout = new Button();
            lblWelcome = new Label();
            flpMovies = new FlowLayoutPanel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(btnAccount);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(lblWelcome);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1420, 80);
            panel1.TabIndex = 0;
            // 
            // btnAccount
            // 
            btnAccount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAccount.Location = new Point(1182, 44);
            btnAccount.Name = "btnAccount";
            btnAccount.Size = new Size(110, 29);
            btnAccount.TabIndex = 4;
            btnAccount.Text = "Tài khoản";
            btnAccount.UseVisualStyleBackColor = true;
            btnAccount.Click += btnAccount_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(14, 46);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập tên phim:";
            txtSearch.Size = new Size(372, 27);
            txtSearch.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(392, 45);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "TÌM KIẾM";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(1298, 44);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 29);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "ĐĂNG XUẤT";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(14, 9);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(299, 38);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Xin chào khách hàng!";
            // 
            // flpMovies
            // 
            flpMovies.AutoScroll = true;
            flpMovies.Dock = DockStyle.Fill;
            flpMovies.Location = new Point(0, 80);
            flpMovies.Name = "flpMovies";
            flpMovies.Padding = new Padding(10);
            flpMovies.Size = new Size(1420, 593);
            flpMovies.TabIndex = 1;
            flpMovies.Paint += flowLayoutPanel1_Paint;
            // 
            // FormMainUser
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1420, 673);
            Controls.Add(flpMovies);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Black", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FormMainUser";
            Text = "FormMainUser";
            Load += FormMainUser_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblWelcome;
        private Button btnLogout;
        private FlowLayoutPanel flpMovies;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnAccount;
    }
}