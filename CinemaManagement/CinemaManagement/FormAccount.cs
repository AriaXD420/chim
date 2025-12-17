using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class FormAccount : Form
    {
        // 1. CHUỖI KẾT NỐI 
        string strConnect = @"Data Source=LAPTOP-S1SOH3BH;Initial Catalog=CinemaDB;Integrated Security=True";

        // Biến lưu ID
        private int _userID;

        public FormAccount(int userID)
        {
            InitializeComponent();
            _userID = userID;
        }

        // --- ĐÂY LÀ HÀM QUAN TRỌNG NHẤT ---
        // Nếu bước 2 chưa làm thì hàm này màu xám và không chạy
        private void FormAccount_Load(object sender, EventArgs e)
        {
            // Bước kiểm tra: Nếu dòng này không hiện ra thì bạn chưa làm Bước 2
            // MessageBox.Show("Đang tải dữ liệu cho UserID: " + _userID); 

            LoadUserInfo(); // Lấy tên
            LoadHistory();  // Lấy lịch sử
        }

        private void LoadUserInfo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    // Lấy Username từ bảng Users
                    string sql = "SELECT Username FROM Users WHERE UserID = @uid";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@uid", _userID);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        // Gán vào cái Label ...
                        lblUsername.Text = "Xin chào: " + result.ToString();
                    }
                    else
                    {
                        lblUsername.Text = "Không tìm thấy User!";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy tên: " + ex.Message);
            }
        }

        private void LoadHistory()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    // Lấy lịch sử đặt vé chi tiết
                    string sql = @"
                        SELECT 
                            m.Title AS [Phim],
                            r.RoomName AS [Phòng],
                            s.SeatName AS [Ghế],
                            st.StartTime AS [Suất Chiếu],
                            st.Price AS [Giá Vé],
                            t.BookingTime AS [Ngày Đặt]
                        FROM Tickets t
                        JOIN ShowTimes st ON t.ShowTimeID = st.ShowTimeID
                        JOIN Movies m ON st.MovieID = m.MovieID
                        JOIN Rooms r ON st.RoomID = r.RoomID
                        JOIN Seats s ON t.SeatID = s.SeatID
                        WHERE t.UserID = @uid
                        ORDER BY t.BookingTime DESC";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@uid", _userID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Đổ vào bảng xám
                    dtgvHistory.DataSource = dt;

                    // Format cho đẹp
                    dtgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    if (dtgvHistory.Columns["Giá Vé"] != null)
                        dtgvHistory.Columns["Giá Vé"].DefaultCellStyle.Format = "N0";
                    if (dtgvHistory.Columns["Suất Chiếu"] != null)
                        dtgvHistory.Columns["Suất Chiếu"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy lịch sử: " + ex.Message);
            }
        }
    }
}