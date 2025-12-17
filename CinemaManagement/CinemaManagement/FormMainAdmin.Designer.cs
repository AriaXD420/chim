namespace CinemaManagement
{
    partial class FormMainAdmin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMainAdmin));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dtgvMovies = new DataGridView();
            groupBox1 = new GroupBox();
            btnShow = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            dtpReleaseDate = new DateTimePicker();
            txtDuration = new TextBox();
            txtGenre = new TextBox();
            txtTitle = new TextBox();
            txtMovieID = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            dtgvShowtimes = new DataGridView();
            groupBox2 = new GroupBox();
            btnAddShow = new Button();
            btnDeleteShow = new Button();
            btnShowShow = new Button();
            txtPrice = new TextBox();
            label9 = new Label();
            dtpShowDate = new DateTimePicker();
            label8 = new Label();
            cboPhong = new ComboBox();
            label7 = new Label();
            cboPhim = new ComboBox();
            label6 = new Label();
            tabPage3 = new TabPage();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            txtTotalRevenue = new TextBox();
            dtgvRevenue = new DataGridView();
            label10 = new Label();
            btnViewRevenue = new Button();
            dtpToDate = new DateTimePicker();
            dtpFromDate = new DateTimePicker();
            tabPage4 = new TabPage();
            dtgvUser = new DataGridView();
            groupBox3 = new GroupBox();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            btnShowUser = new Button();
            btnDeleteUser = new Button();
            btnUpdateUser = new Button();
            btnInsertUser = new Button();
            cboRole = new ComboBox();
            txtUserPass = new TextBox();
            txtUsername = new TextBox();
            txtUserFullName = new TextBox();
            txtUserID = new TextBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvMovies).BeginInit();
            groupBox1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvShowtimes).BeginInit();
            groupBox2.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvRevenue).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvUser).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1238, 649);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dtgvMovies);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1230, 616);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Phim";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dtgvMovies
            // 
            dtgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgvMovies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgvMovies.Location = new Point(274, 6);
            dtgvMovies.Name = "dtgvMovies";
            dtgvMovies.RowHeadersWidth = 51;
            dtgvMovies.Size = new Size(950, 604);
            dtgvMovies.TabIndex = 1;
            dtgvMovies.CellContentClick += dtgvMovies_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Silver;
            groupBox1.Controls.Add(btnShow);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnEdit);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(dtpReleaseDate);
            groupBox1.Controls.Add(txtDuration);
            groupBox1.Controls.Add(txtGenre);
            groupBox1.Controls.Add(txtTitle);
            groupBox1.Controls.Add(txtMovieID);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(6, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(262, 604);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "THÔNG TIN PHIM";
            // 
            // btnShow
            // 
            btnShow.Location = new Point(6, 431);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(250, 29);
            btnShow.TabIndex = 13;
            btnShow.Text = "LÀM MỚI";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(6, 396);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(250, 29);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "XOÁ";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(6, 361);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(250, 29);
            btnEdit.TabIndex = 11;
            btnEdit.Text = "SỬA";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(6, 326);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(250, 29);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "THÊM";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button1_Click;
            // 
            // dtpReleaseDate
            // 
            dtpReleaseDate.Format = DateTimePickerFormat.Custom;
            dtpReleaseDate.Location = new Point(6, 258);
            dtpReleaseDate.Name = "dtpReleaseDate";
            dtpReleaseDate.Size = new Size(250, 27);
            dtpReleaseDate.TabIndex = 9;
            dtpReleaseDate.ValueChanged += dtpReleaseDate_ValueChanged;
            // 
            // txtDuration
            // 
            txtDuration.Location = new Point(6, 205);
            txtDuration.Name = "txtDuration";
            txtDuration.Size = new Size(250, 27);
            txtDuration.TabIndex = 8;
            txtDuration.TextChanged += txtDuration_TextChanged;
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(6, 152);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(250, 27);
            txtGenre.TabIndex = 7;
            txtGenre.TextChanged += txtGenre_TextChanged;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(6, 99);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(250, 27);
            txtTitle.TabIndex = 6;
            txtTitle.TextChanged += txtTitle_TextChanged;
            // 
            // txtMovieID
            // 
            txtMovieID.Location = new Point(6, 46);
            txtMovieID.Name = "txtMovieID";
            txtMovieID.Size = new Size(250, 27);
            txtMovieID.TabIndex = 5;
            txtMovieID.TextChanged += txtMovieID_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 235);
            label5.Name = "label5";
            label5.Size = new Size(118, 20);
            label5.TabIndex = 4;
            label5.Text = "Ngày khởi chiếu:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 182);
            label4.Name = "label4";
            label4.Size = new Size(128, 20);
            label4.TabIndex = 3;
            label4.Text = "thời lượng (Phút): ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 129);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 2;
            label3.Text = "Thể loại:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 76);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên phim:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã phim:";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dtgvShowtimes);
            tabPage2.Controls.Add(groupBox2);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1230, 616);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Lịch chiếu";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dtgvShowtimes
            // 
            dtgvShowtimes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgvShowtimes.Location = new Point(274, 6);
            dtgvShowtimes.Name = "dtgvShowtimes";
            dtgvShowtimes.RowHeadersWidth = 51;
            dtgvShowtimes.Size = new Size(950, 604);
            dtgvShowtimes.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Silver;
            groupBox2.Controls.Add(btnAddShow);
            groupBox2.Controls.Add(btnDeleteShow);
            groupBox2.Controls.Add(btnShowShow);
            groupBox2.Controls.Add(txtPrice);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(dtpShowDate);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(cboPhong);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(cboPhim);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(6, 6);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(262, 608);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "SẮP XẾP LỊCH";
            // 
            // btnAddShow
            // 
            btnAddShow.Location = new Point(6, 310);
            btnAddShow.Name = "btnAddShow";
            btnAddShow.Size = new Size(250, 29);
            btnAddShow.TabIndex = 10;
            btnAddShow.Text = "TẠO LỊCH";
            btnAddShow.UseVisualStyleBackColor = true;
            btnAddShow.Click += btnAddShow_Click;
            // 
            // btnDeleteShow
            // 
            btnDeleteShow.Location = new Point(6, 345);
            btnDeleteShow.Name = "btnDeleteShow";
            btnDeleteShow.Size = new Size(250, 29);
            btnDeleteShow.TabIndex = 9;
            btnDeleteShow.Text = "XOÁ LỊCH";
            btnDeleteShow.UseVisualStyleBackColor = true;
            btnDeleteShow.Click += btnDeleteShow_Click;
            // 
            // btnShowShow
            // 
            btnShowShow.Location = new Point(6, 380);
            btnShowShow.Name = "btnShowShow";
            btnShowShow.Size = new Size(250, 29);
            btnShowShow.TabIndex = 8;
            btnShowShow.Text = "XEM LỊCH";
            btnShowShow.UseVisualStyleBackColor = true;
            btnShowShow.Click += btnAddShow_Click;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(6, 207);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(250, 27);
            txtPrice.TabIndex = 7;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 184);
            label9.Name = "label9";
            label9.Size = new Size(53, 20);
            label9.TabIndex = 6;
            label9.Text = "Giá vé:";
            label9.Click += label9_Click;
            // 
            // dtpShowDate
            // 
            dtpShowDate.Format = DateTimePickerFormat.Custom;
            dtpShowDate.Location = new Point(6, 154);
            dtpShowDate.Name = "dtpShowDate";
            dtpShowDate.Size = new Size(250, 27);
            dtpShowDate.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 131);
            label8.Name = "label8";
            label8.Size = new Size(113, 20);
            label8.TabIndex = 4;
            label8.Text = "Thời gian chiếu:";
            // 
            // cboPhong
            // 
            cboPhong.FormattingEnabled = true;
            cboPhong.Location = new Point(6, 100);
            cboPhong.Name = "cboPhong";
            cboPhong.Size = new Size(250, 28);
            cboPhong.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 77);
            label7.Name = "label7";
            label7.Size = new Size(132, 20);
            label7.TabIndex = 2;
            label7.Text = "Chọn phòng chiếu:";
            // 
            // cboPhim
            // 
            cboPhim.FormattingEnabled = true;
            cboPhim.Location = new Point(6, 46);
            cboPhim.Name = "cboPhim";
            cboPhim.Size = new Size(250, 28);
            cboPhim.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 23);
            label6.Name = "label6";
            label6.Size = new Size(84, 20);
            label6.TabIndex = 0;
            label6.Text = "Chọn phim:";
            label6.Click += label6_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(label13);
            tabPage3.Controls.Add(label12);
            tabPage3.Controls.Add(label11);
            tabPage3.Controls.Add(txtTotalRevenue);
            tabPage3.Controls.Add(dtgvRevenue);
            tabPage3.Controls.Add(label10);
            tabPage3.Controls.Add(btnViewRevenue);
            tabPage3.Controls.Add(dtpToDate);
            tabPage3.Controls.Add(dtpFromDate);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1230, 616);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Doanh thu";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(888, 208);
            label13.Name = "label13";
            label13.Size = new Size(143, 20);
            label13.TabIndex = 8;
            label13.Text = "TỔNG DOANH THU:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(283, 171);
            label12.Name = "label12";
            label12.Size = new Size(79, 20);
            label12.TabIndex = 7;
            label12.Text = "Đến ngày: ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(293, 138);
            label11.Name = "label11";
            label11.Size = new Size(69, 20);
            label11.TabIndex = 6;
            label11.Text = "Từ ngày: ";
            // 
            // txtTotalRevenue
            // 
            txtTotalRevenue.Location = new Point(1037, 204);
            txtTotalRevenue.Name = "txtTotalRevenue";
            txtTotalRevenue.Size = new Size(143, 27);
            txtTotalRevenue.TabIndex = 5;
            // 
            // dtgvRevenue
            // 
            dtgvRevenue.BackgroundColor = SystemColors.ButtonHighlight;
            dtgvRevenue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgvRevenue.Location = new Point(6, 332);
            dtgvRevenue.Name = "dtgvRevenue";
            dtgvRevenue.RowHeadersWidth = 51;
            dtgvRevenue.Size = new Size(1218, 278);
            dtgvRevenue.TabIndex = 4;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 267);
            label10.Name = "label10";
            label10.Size = new Size(1215, 20);
            label10.TabIndex = 3;
            label10.Text = resources.GetString("label10.Text");
            label10.Click += label10_Click;
            // 
            // btnViewRevenue
            // 
            btnViewRevenue.Location = new Point(368, 204);
            btnViewRevenue.Name = "btnViewRevenue";
            btnViewRevenue.Size = new Size(259, 29);
            btnViewRevenue.TabIndex = 2;
            btnViewRevenue.Text = "THỐNG KÊ";
            btnViewRevenue.UseVisualStyleBackColor = true;
            btnViewRevenue.Click += btnViewRevenue_Click;
            // 
            // dtpToDate
            // 
            dtpToDate.Location = new Point(368, 171);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(259, 27);
            dtpToDate.TabIndex = 1;
            // 
            // dtpFromDate
            // 
            dtpFromDate.Location = new Point(368, 138);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(259, 27);
            dtpFromDate.TabIndex = 0;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(dtgvUser);
            tabPage4.Controls.Add(groupBox3);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(1230, 616);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Thành viên";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // dtgvUser
            // 
            dtgvUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgvUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgvUser.Location = new Point(271, 6);
            dtgvUser.Name = "dtgvUser";
            dtgvUser.RowHeadersWidth = 51;
            dtgvUser.Size = new Size(953, 604);
            dtgvUser.TabIndex = 1;
            dtgvUser.CellClick += dtgvUser_CellClick;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Silver;
            groupBox3.Controls.Add(label18);
            groupBox3.Controls.Add(label17);
            groupBox3.Controls.Add(label16);
            groupBox3.Controls.Add(label15);
            groupBox3.Controls.Add(label14);
            groupBox3.Controls.Add(btnShowUser);
            groupBox3.Controls.Add(btnDeleteUser);
            groupBox3.Controls.Add(btnUpdateUser);
            groupBox3.Controls.Add(btnInsertUser);
            groupBox3.Controls.Add(cboRole);
            groupBox3.Controls.Add(txtUserPass);
            groupBox3.Controls.Add(txtUsername);
            groupBox3.Controls.Add(txtUserFullName);
            groupBox3.Controls.Add(txtUserID);
            groupBox3.Dock = DockStyle.Left;
            groupBox3.Location = new Point(3, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(262, 610);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "THÔNG TIN";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(6, 235);
            label18.Name = "label18";
            label18.Size = new Size(42, 20);
            label18.TabIndex = 13;
            label18.Text = "Role:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(6, 182);
            label17.Name = "label17";
            label17.Size = new Size(73, 20);
            label17.TabIndex = 12;
            label17.Text = "Mật khẩu:";
            label17.Click += label17_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(6, 129);
            label16.Name = "label16";
            label16.Size = new Size(84, 20);
            label16.TabIndex = 11;
            label16.Text = "Tên đầy đủ:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(6, 76);
            label15.Name = "label15";
            label15.Size = new Size(110, 20);
            label15.TabIndex = 10;
            label15.Text = "Tên đăng nhập:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(6, 23);
            label14.Name = "label14";
            label14.Size = new Size(60, 20);
            label14.TabIndex = 9;
            label14.Text = "User ID:";
            label14.Click += label14_Click;
            // 
            // btnShowUser
            // 
            btnShowUser.Location = new Point(141, 327);
            btnShowUser.Name = "btnShowUser";
            btnShowUser.Size = new Size(115, 29);
            btnShowUser.TabIndex = 8;
            btnShowUser.Text = "LÀM MỚI";
            btnShowUser.UseVisualStyleBackColor = true;
            btnShowUser.Click += btnShowUser_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.Location = new Point(6, 327);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(115, 29);
            btnDeleteUser.TabIndex = 7;
            btnDeleteUser.Text = "XOÁ";
            btnDeleteUser.UseVisualStyleBackColor = true;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // btnUpdateUser
            // 
            btnUpdateUser.Location = new Point(141, 292);
            btnUpdateUser.Name = "btnUpdateUser";
            btnUpdateUser.Size = new Size(115, 29);
            btnUpdateUser.TabIndex = 6;
            btnUpdateUser.Text = "SỬA";
            btnUpdateUser.UseVisualStyleBackColor = true;
            btnUpdateUser.Click += btnUpdateUser_Click;
            // 
            // btnInsertUser
            // 
            btnInsertUser.Location = new Point(6, 292);
            btnInsertUser.Name = "btnInsertUser";
            btnInsertUser.Size = new Size(115, 29);
            btnInsertUser.TabIndex = 5;
            btnInsertUser.Text = "THÊM";
            btnInsertUser.UseVisualStyleBackColor = true;
            btnInsertUser.Click += btnInsertUser_Click;
            // 
            // cboRole
            // 
            cboRole.FormattingEnabled = true;
            cboRole.Items.AddRange(new object[] { "Admin", "", "User" });
            cboRole.Location = new Point(6, 258);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(250, 28);
            cboRole.TabIndex = 4;
            // 
            // txtUserPass
            // 
            txtUserPass.Location = new Point(6, 205);
            txtUserPass.Name = "txtUserPass";
            txtUserPass.Size = new Size(250, 27);
            txtUserPass.TabIndex = 3;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(6, 99);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(250, 27);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // txtUserFullName
            // 
            txtUserFullName.Location = new Point(6, 152);
            txtUserFullName.Name = "txtUserFullName";
            txtUserFullName.Size = new Size(250, 27);
            txtUserFullName.TabIndex = 1;
            // 
            // txtUserID
            // 
            txtUserID.BackColor = SystemColors.Window;
            txtUserID.Location = new Point(6, 46);
            txtUserID.Name = "txtUserID";
            txtUserID.ReadOnly = true;
            txtUserID.Size = new Size(250, 27);
            txtUserID.TabIndex = 0;
            // 
            // FormMainAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 673);
            Controls.Add(tabControl1);
            Name = "FormMainAdmin";
            Text = "FormMainAdmin";
            Load += FormMainAdmin_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgvMovies).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgvShowtimes).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvRevenue).EndInit();
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgvUser).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private GroupBox groupBox1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private DataGridView dtgvMovies;
        private Button btnShow;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private DateTimePicker dtpReleaseDate;
        private TextBox txtDuration;
        private TextBox txtGenre;
        private TextBox txtTitle;
        private TextBox txtMovieID;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private TextBox txtPrice;
        private Label label9;
        private DateTimePicker dtpShowDate;
        private Label label8;
        private ComboBox cboPhong;
        private Label label7;
        private ComboBox cboPhim;
        private Label label6;
        private Button btnAddShow;
        private Button btnDeleteShow;
        private Button btnShowShow;
        private DataGridView dtgvShowtimes;
        private Label label10;
        private Button btnViewRevenue;
        private DateTimePicker dtpToDate;
        private DateTimePicker dtpFromDate;
        private TextBox txtTotalRevenue;
        private DataGridView dtgvRevenue;
        private Label label12;
        private Label label11;
        private Label label13;
        private TabPage tabPage4;
        private GroupBox groupBox3;
        private Button btnShowUser;
        private Button btnDeleteUser;
        private Button btnUpdateUser;
        private Button btnInsertUser;
        private ComboBox cboRole;
        private TextBox txtUserPass;
        private TextBox txtUsername;
        private TextBox txtUserFullName;
        private TextBox txtUserID;
        private Label label15;
        private Label label14;
        private Label label18;
        private Label label17;
        private Label label16;
        private DataGridView dtgvUser;
    }
}