using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class FormMainAdmin : Form
    {
        // 1. CHUỖI KẾT NỐI
        string strConnect = @"Data Source=LAPTOP-S1SOH3BH;Initial Catalog=CinemaDB;Integrated Security=True";
        SqlConnection conn = null;

        public FormMainAdmin()
        {
            InitializeComponent();
            conn = new SqlConnection(strConnect);
        }

        private void FormMainAdmin_Load(object sender, EventArgs e)
        {
            // Cấu hình bảng
            dtgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgvShowtimes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Kiểm tra null để tránh lỗi nếu chưa kịp đặt tên bảng User
            if (dtgvUser != null) dtgvUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadMovies();
            LoadShowTimes();
            LoadUsers();
            LoadComboBoxes();
        }

        // =================================================================
        // PHẦN 1: QUẢN LÝ PHIM
        // =================================================================
        private void LoadMovies()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Movies", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dtgvMovies.DataSource = dt;
                conn.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dtgvMovies_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgvMovies.Rows[e.RowIndex];
                txtMovieID.Text = row.Cells["MovieID"].Value.ToString();
                txtTitle.Text = row.Cells["Title"].Value.ToString();
                txtGenre.Text = row.Cells["Genre"].Value.ToString();
                txtDuration.Text = row.Cells["Duration"].Value.ToString();
                if (row.Cells["ReleaseDate"].Value != DBNull.Value)
                    dtpReleaseDate.Value = Convert.ToDateTime(row.Cells["ReleaseDate"].Value);
            }
        }

        private void button1_Click(object sender, EventArgs e) // THÊM PHIM
        {
            if (string.IsNullOrEmpty(txtTitle.Text)) return;
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "INSERT INTO Movies (Title, Genre, Duration, ReleaseDate) VALUES (@t, @g, @d, @r)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@t", txtTitle.Text);
                cmd.Parameters.AddWithValue("@g", txtGenre.Text);
                cmd.Parameters.AddWithValue("@d", int.Parse(txtDuration.Text));
                cmd.Parameters.AddWithValue("@r", dtpReleaseDate.Value);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadMovies(); LoadComboBoxes();
                MessageBox.Show("Thêm phim thành công!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnEdit_Click(object sender, EventArgs e) // SỬA PHIM
        {
            if (string.IsNullOrEmpty(txtMovieID.Text)) return;
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "UPDATE Movies SET Title=@t, Genre=@g, Duration=@d, ReleaseDate=@r WHERE MovieID=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", txtMovieID.Text);
                cmd.Parameters.AddWithValue("@t", txtTitle.Text);
                cmd.Parameters.AddWithValue("@g", txtGenre.Text);
                cmd.Parameters.AddWithValue("@d", int.Parse(txtDuration.Text));
                cmd.Parameters.AddWithValue("@r", dtpReleaseDate.Value);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadMovies();
                MessageBox.Show("Sửa thành công!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e) // XÓA PHIM
        {
            if (string.IsNullOrEmpty(txtMovieID.Text)) return;
            if (MessageBox.Show("Bạn chắc chắn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Movies WHERE MovieID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", txtMovieID.Text);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    LoadMovies(); LoadComboBoxes();
                    txtMovieID.Clear(); txtTitle.Clear();
                    MessageBox.Show("Đã xóa!");
                }
                catch { MessageBox.Show("Không thể xóa phim này (đang có lịch chiếu)!"); }
            }
        }

        private void btnShow_Click(object sender, EventArgs e) // RESET PHIM
        {
            LoadMovies();
            txtMovieID.Clear(); txtTitle.Clear(); txtGenre.Clear(); txtDuration.Clear();
        }

        // =================================================================
        // PHẦN 2: QUẢN LÝ LỊCH CHIẾU
        // =================================================================
        private void LoadComboBoxes()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlDataAdapter daPhim = new SqlDataAdapter("SELECT MovieID, Title FROM Movies", conn);
                DataTable dtPhim = new DataTable();
                daPhim.Fill(dtPhim);
                cboPhim.DataSource = dtPhim;
                cboPhim.DisplayMember = "Title"; cboPhim.ValueMember = "MovieID";

                SqlDataAdapter daPhong = new SqlDataAdapter("SELECT RoomID, RoomName FROM Rooms", conn);
                DataTable dtPhong = new DataTable();
                daPhong.Fill(dtPhong);
                cboPhong.DataSource = dtPhong;
                cboPhong.DisplayMember = "RoomName"; cboPhong.ValueMember = "RoomID";

                cboPhim.SelectedIndex = -1; cboPhong.SelectedIndex = -1;
                conn.Close();
            }
            catch { }
        }

        private void LoadShowTimes()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = @"SELECT s.ShowTimeID, m.Title AS 'Tên Phim', r.RoomName AS 'Phòng', s.StartTime AS 'Giờ Chiếu', s.Price AS 'Giá'
                               FROM ShowTimes s JOIN Movies m ON s.MovieID = m.MovieID JOIN Rooms r ON s.RoomID = r.RoomID";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dtgvShowtimes.DataSource = dt;
                conn.Close();
            }
            catch { }
        }

        private void btnAddShow_Click(object sender, EventArgs e)
        {
            if (cboPhim.SelectedIndex == -1 || cboPhong.SelectedIndex == -1) return;
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "INSERT INTO ShowTimes (MovieID, RoomID, StartTime, Price) VALUES (@m, @r, @t, @p)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@m", cboPhim.SelectedValue);
                cmd.Parameters.AddWithValue("@r", cboPhong.SelectedValue);
                cmd.Parameters.AddWithValue("@t", dtpShowDate.Value);
                decimal price = 0; decimal.TryParse(txtPrice.Text, out price);
                cmd.Parameters.AddWithValue("@p", price);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadShowTimes();
                MessageBox.Show("Thêm lịch thành công!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteShow_Click(object sender, EventArgs e)
        {
            if (dtgvShowtimes.SelectedRows.Count == 0 && dtgvShowtimes.CurrentRow == null) return;
            try
            {
                string id = dtgvShowtimes.CurrentRow.Cells[0].Value.ToString();
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM ShowTimes WHERE ShowTimeID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadShowTimes();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnShowShow_Click(object sender, EventArgs e)
        {
            LoadShowTimes();
        }

        // =================================================================
        // PHẦN 3: DOANH THU
        // =================================================================
        private void btnViewRevenue_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = @"SELECT m.Title, st.Price, t.BookingTime, u.FullName 
                               FROM Tickets t JOIN ShowTimes st ON t.ShowTimeID = st.ShowTimeID 
                               JOIN Movies m ON st.MovieID = m.MovieID JOIN Users u ON t.UserID = u.UserID
                               WHERE t.Status = 'Booked' AND t.BookingTime >= @from AND t.BookingTime <= @to";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", dtpFromDate.Value.Date);
                cmd.Parameters.AddWithValue("@to", dtpToDate.Value.Date.AddDays(1).AddSeconds(-1));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dtgvRevenue.DataSource = dt;

                decimal total = 0;
                foreach (DataRow row in dt.Rows) total += Convert.ToDecimal(row["Price"]);

                System.Globalization.CultureInfo c = new System.Globalization.CultureInfo("vi-VN");
                txtTotalRevenue.Text = total.ToString("c", c);
                conn.Close();
            }
            catch { }
        }

        // =================================================================
        // PHẦN 4: QUẢN LÝ THÀNH VIÊN
        // =================================================================
        private void LoadUsers()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "SELECT UserID, Username, FullName, Role, Password FROM Users";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                // Kiểm tra null để tránh lỗi khi Designer chưa load xong
                if (dtgvUser != null) dtgvUser.DataSource = dt;
                conn.Close();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi User: " + ex.Message); }
        }

        private void dtgvUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dtgvUser != null)
            {
                DataGridViewRow row = dtgvUser.Rows[e.RowIndex];
                if (txtUserID != null) txtUserID.Text = row.Cells["UserID"].Value.ToString();
                if (txtUsername != null) txtUsername.Text = row.Cells["Username"].Value.ToString();

                // ĐÂY LÀ CHỖ BỊ LỖI NẾU BẠN CHƯA ĐỔI TÊN TEXTBOX THÀNH txtUserFullName
                if (txtUserFullName != null) txtUserFullName.Text = row.Cells["FullName"].Value.ToString();

                if (txtUserPass != null) txtUserPass.Text = row.Cells["Password"].Value.ToString();
                if (cboRole != null) cboRole.Text = row.Cells["Role"].Value.ToString();
            }
        }

        private void btnInsertUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtUserPass.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên đăng nhập và Mật khẩu");
                return;
            }
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "INSERT INTO Users (Username, Password, FullName, Role) VALUES (@u, @p, @n, @r)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", txtUserPass.Text);

                // ĐÂY LÀ CHỖ DÙNG txtUserFullName
                cmd.Parameters.AddWithValue("@n", txtUserFullName.Text);

                cmd.Parameters.AddWithValue("@r", string.IsNullOrEmpty(cboRole.Text) ? "User" : cboRole.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadUsers();
                MessageBox.Show("Thêm thành viên thành công!");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) MessageBox.Show("Tên đăng nhập đã tồn tại!");
                else MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserID.Text)) return;
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "UPDATE Users SET Password=@p, FullName=@n, Role=@r WHERE UserID=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", txtUserID.Text);
                cmd.Parameters.AddWithValue("@p", txtUserPass.Text);
                cmd.Parameters.AddWithValue("@n", txtUserFullName.Text);
                cmd.Parameters.AddWithValue("@r", cboRole.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadUsers();
                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserID.Text)) return;
            if (MessageBox.Show("Xóa tài khoản này?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    string sql = "DELETE FROM Users WHERE UserID=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", txtUserID.Text);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    LoadUsers();
                    txtUserID.Clear(); txtUsername.Clear(); txtUserFullName.Clear(); txtUserPass.Clear();
                    MessageBox.Show("Đã xóa!");
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xóa (Có thể User này đã mua vé): " + ex.Message); }
            }
        }

        private void btnShowUser_Click(object sender, EventArgs e)
        {
            LoadUsers();
            txtUserID.Clear(); txtUsername.Clear(); txtUserFullName.Clear(); txtUserPass.Clear();
        }

        private void FormMainAdmin_FormClosed(object sender, FormClosedEventArgs e) { Application.Exit(); }

        // =================================================================
        // PHẦN 5: CÁC HÀM "RỖNG" ĐỂ SỬA LỖI DESIGNER (ĐỪNG XÓA)
        // =================================================================
        private void txtMovieID_TextChanged(object sender, EventArgs e) { }
        private void txtTitle_TextChanged(object sender, EventArgs e) { }
        private void txtGenre_TextChanged(object sender, EventArgs e) { }
        private void txtDuration_TextChanged(object sender, EventArgs e) { }
        private void dtpReleaseDate_ValueChanged(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }

        // --- CÁC HÀM BẠN ĐANG BỊ LỖI ---
        private void label17_Click(object sender, EventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
    }
}