using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class FormBooking : Form
    {
        string strConnect = @"Data Source=LAPTOP-S1SOH3BH;Initial Catalog=CinemaDB;Integrated Security=True";
        string _showTimeID;
        int _userID; // Lưu ID User
        decimal _price = 0;
        List<Button> _selectedSeats = new List<Button>();

        // CONSTRUCTOR: Nhận 2 tham số
        public FormBooking(string showTimeID, int userID)
        {
            InitializeComponent();
            _showTimeID = showTimeID;
            _userID = userID;
        }

        private void FormBooking_Load(object sender, EventArgs e) { LoadData(); }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    // Lấy giá & Phòng
                    SqlCommand cmd = new SqlCommand("SELECT Price, RoomID FROM ShowTimes WHERE ShowTimeID=" + _showTimeID, conn);
                    SqlDataReader r = cmd.ExecuteReader();
                    int roomID = 0;
                    if (r.Read()) { _price = Convert.ToDecimal(r["Price"]); roomID = (int)r["RoomID"]; }
                    r.Close();

                    // Lấy ghế đã bán
                    List<int> booked = new List<int>();
                    SqlCommand cmdB = new SqlCommand("SELECT SeatID FROM Tickets WHERE ShowTimeID=" + _showTimeID + " AND Status='Booked'", conn);
                    SqlDataReader rb = cmdB.ExecuteReader();
                    while (rb.Read()) booked.Add((int)rb["SeatID"]);
                    rb.Close();

                    // Vẽ ghế
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Seats WHERE RoomID=" + roomID, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    flpSeats.Controls.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        Button btn = new Button() { Size = new Size(50, 50), Text = row["SeatName"].ToString(), Tag = row["SeatID"], Margin = new Padding(5), Font = new Font("Arial", 8, FontStyle.Bold) };
                        if (booked.Contains((int)row["SeatID"])) { btn.BackColor = Color.Red; btn.Enabled = false; btn.ForeColor = Color.White; }
                        else { btn.BackColor = Color.White; btn.Click += BtnSeat_Click; }
                        flpSeats.Controls.Add(btn);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSeat_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn.BackColor == Color.LimeGreen) { btn.BackColor = Color.White; _selectedSeats.Remove(btn); }
            else { btn.BackColor = Color.LimeGreen; _selectedSeats.Add(btn); }

            System.Globalization.CultureInfo c = new System.Globalization.CultureInfo("vi-VN");
            lblPrice.Text = (_selectedSeats.Count * _price).ToString("c0", c);
        }

        // MỞ FORM THANH TOÁN (Truyền đủ thông tin + UserID)
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (_selectedSeats.Count == 0) { MessageBox.Show("Chưa chọn ghế!"); return; }

            List<int> ids = new List<int>();
            List<string> names = new List<string>();
            foreach (var btn in _selectedSeats) { ids.Add((int)btn.Tag); names.Add(btn.Text); }

            string namesStr = string.Join(", ", names);
            decimal total = _selectedSeats.Count * _price;

            this.Hide();
            FormPayment frm = new FormPayment(_showTimeID, ids, total, namesStr, _userID);
            frm.ShowDialog();
            this.Close();
        }
    }
}