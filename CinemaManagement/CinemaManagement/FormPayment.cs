using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class FormPayment : Form
    {
        string strConnect = @"Data Source=LAPTOP-S1SOH3BH;Initial Catalog=CinemaDB;Integrated Security=True";
        string _stID;
        List<int> _seats;
        decimal _total;
        string _names;
        int _userID; // ID người mua

        // CONSTRUCTOR: Nhận 5 tham số
        public FormPayment(string stID, List<int> seats, decimal total, string names, int userID)
        {
            InitializeComponent();
            _stID = stID; _seats = seats; _total = total; _names = names; _userID = userID;
        }

        private void FormPayment_Load(object sender, EventArgs e)
        {
            System.Globalization.CultureInfo c = new System.Globalization.CultureInfo("vi-VN");
            lblTotal.Text = _total.ToString("c0", c);
            lblSeatName.Text = _names;

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = @"SELECT m.Title, r.RoomName, st.StartTime FROM ShowTimes st 
                                   JOIN Movies m ON st.MovieID=m.MovieID JOIN Rooms r ON st.RoomID=r.RoomID WHERE st.ShowTimeID=" + _stID;
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader r = cmd.ExecuteReader();
                    if (r.Read())
                    {
                        lblMovieName.Text = r["Title"].ToString();
                        lblRoom.Text = r["RoomName"].ToString();
                        lblShowTime.Text = Convert.ToDateTime(r["StartTime"]).ToString("HH:mm (dd/MM/yyyy)");
                    }
                }
            }
            catch { }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            string method = rdoMomo.Checked ? "Ví MoMo" : (rdoBank.Checked ? "Ngân Hàng" : "Tiền mặt");
            if (MessageBox.Show($"Thanh toán {_total:N0} đ qua {method}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(strConnect))
                    {
                        conn.Open();
                        foreach (int seatID in _seats)
                        {
                            string sql = "INSERT INTO Tickets (ShowTimeID, SeatID, UserID, BookingTime, Status) VALUES (@st, @s, @u, GETDATE(), 'Booked')";
                            SqlCommand cmd = new SqlCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@st", _stID);
                            cmd.Parameters.AddWithValue("@s", seatID);

                            // LƯU ĐÚNG NGƯỜI DÙNG
                            cmd.Parameters.AddWithValue("@u", _userID);

                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Thanh toán thành công!");
                    this.Close();
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) { if (MessageBox.Show("Hủy vé?", "Hủy", MessageBoxButtons.YesNo) == DialogResult.Yes) this.Close(); }
    }
}