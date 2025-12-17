using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class dangNhap : Form
    {

        string strConnect = @"Data Source=LAPTOP-S1SOH3BH;Initial Catalog=CinemaDB;Integrated Security=True";

        public dangNhap()
        {
            InitializeComponent();
        }

        // 2. Sự kiện Click LinkLabel "Đăng ký"
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            dangKy frmDK = new dangKy();
            frmDK.Show();
            this.Hide(); // Ẩn form đăng nhập đi
        }

        // 3. Sự kiện Click Button "Đăng nhập"
        private void button1_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập liệu
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên đăng nhập và Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();

                    // Câu lệnh SQL kiểm tra tài khoản
                    string sql = "SELECT UserID, FullName, Role FROM Users WHERE Username = @user AND Password = @pass";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", textBox2.Text.Trim());

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read()) // Nếu tìm thấy dữ liệu
                            {
                                // Lấy thông tin từ Database
                                int userID = Convert.ToInt32(r["UserID"]);
                                string role = r["Role"].ToString();
                                string fullName = r["FullName"].ToString();

                                MessageBox.Show("Đăng nhập thành công!\nXin chào: " + fullName, "Thông báo");

                                // --- PHÂN QUYỀN ---
                                if (role == "Admin")
                                {
                                    // Chuyển đến trang Admin
                                    FormMainAdmin frmAdmin = new FormMainAdmin();
                                    frmAdmin.Show();
                                }
                                else
                                {
                                    // Chuyển đến trang User (Truyền UserID vào để dùng đặt vé)
                                    FormMainUser frmUser = new FormMainUser(userID);
                                    frmUser.Show();
                                }

                                // Ẩn form đăng nhập hiện tại
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void dangNhap_Load(object sender, EventArgs e)
        {
            // Để trống cũng được, hoặc set focus
            textBox1.Focus();
        }

        // Các sự kiện thừa nếu có (để tránh lỗi code thì cứ giữ lại để trống)
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
    }
}