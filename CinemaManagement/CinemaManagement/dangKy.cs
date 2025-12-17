using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class dangKy : Form
    {
        // Chuỗi kết nối
        string strConnect = @"Data Source=LAPTOP-S1SOH3BH;Initial Catalog=CinemaDB;Integrated Security=True";

        public dangKy()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            dangNhap frmDN = new dangNhap();
            frmDN.Show();
            this.Close();
        }

        // NÚT ĐĂNG KÝ
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) ||
                string.IsNullOrEmpty(textBox2.Text) ||
                string.IsNullOrEmpty(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ: Tên đăng nhập, Họ tên và Mật khẩu!", "Thiếu thông tin");
                return;
            }

            // 2. Kiểm tra xác nhận mật khẩu
            if (textBox2.Text != textBox3.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }

            // 3. Thực hiện Đăng ký
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    // Câu lệnh SQL chèn đủ 3 thông tin: Username, Password, FullName
                    string sqlQuery = "INSERT INTO Users (Username, Password, FullName, Role) VALUES (@user, @pass, @name, 'User')";

                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        // textBox1: Tên đăng nhập
                        cmd.Parameters.AddWithValue("@user", textBox1.Text.Trim());

                        // textBox2: Mật khẩu
                        cmd.Parameters.AddWithValue("@pass", textBox2.Text.Trim());

                        // txtFullName: Họ tên đầy đủ (Cái mới thêm)
                        cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            DialogResult result = MessageBox.Show(
                                "ĐĂNG KÝ THÀNH CÔNG!\nBạn có muốn đăng nhập ngay không?",
                                "Thông báo",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Information
                            );

                            if (result == DialogResult.Yes)
                            {
                                dangNhap loginForm = new dangNhap();
                                loginForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                // Nếu chọn No thì xóa trắng các ô để nhập tiếp
                                textBox1.Clear();
                                textBox2.Clear();
                                textBox3.Clear();
                                txtFullName.Clear();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Đăng ký thất bại.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    // Mã lỗi 2627 là trùng khóa chính (Trùng tên đăng nhập)
                    if (ex.Number == 2627)
                        MessageBox.Show("Tên đăng nhập này đã có người dùng!\nVui lòng chọn tên khác.", "Trùng lặp");
                    else
                        MessageBox.Show("Lỗi kết nối: " + ex.Message);
                }
            }
        }

        // Các sự kiện thừa (giữ lại để không bị lỗi designer)
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
    }
}