using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class FormMovieDetail : Form
    {
        string _movieID;
        int _userID; // Lưu ID User
        string strConnect = @"Data Source=LAPTOP-S1SOH3BH;Initial Catalog=CinemaDB;Integrated Security=True";

        // CONSTRUCTOR: Nhận 2 tham số
        public FormMovieDetail(string movieID, int userID)
        {
            InitializeComponent();
            _movieID = movieID;
            _userID = userID;

            LoadMovieInfo();
            LoadSchedule();
        }

        private void LoadMovieInfo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Title, Genre, Duration FROM Movies WHERE MovieID=" + _movieID, conn);
                    SqlDataReader r = cmd.ExecuteReader();
                    if (r.Read())
                    {
                        lblTitle.Text = r["Title"].ToString().ToUpper();
                        lblInfo.Text = $"TL: {r["Genre"]} | {r["Duration"]} phút";
                    }
                }
            }
            catch { }
        }

        private void LoadSchedule()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = @"SELECT s.ShowTimeID, r.RoomName AS 'Phòng', s.StartTime AS 'Giờ Chiếu', s.Price AS 'Giá Vé'
                                   FROM ShowTimes s JOIN Rooms r ON s.RoomID = r.RoomID
                                   WHERE s.MovieID = @id ORDER BY s.StartTime DESC";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@id", _movieID);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dtgvShowtimes.DataSource = dt;
                    dtgvShowtimes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    if (dtgvShowtimes.Columns["ShowTimeID"] != null) dtgvShowtimes.Columns["ShowTimeID"].Visible = false;
                }
            }
            catch { }
        }

        // MỞ FORM BOOKING (Truyền ShowTimeID + UserID)
        private void btnBook_Click(object sender, EventArgs e)
        {
            if (dtgvShowtimes.SelectedRows.Count > 0)
            {
                string stID = dtgvShowtimes.SelectedRows[0].Cells["ShowTimeID"].Value.ToString();
                this.Hide();
                FormBooking frm = new FormBooking(stID, _userID);
                frm.ShowDialog();
                this.Close();
            }
            else MessageBox.Show("Vui lòng chọn suất chiếu!");
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
    }
}