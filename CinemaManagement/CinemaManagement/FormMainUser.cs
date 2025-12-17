using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class FormMainUser : Form
    {
        // 1. Kết nối SQL
        string strConnect = @"Data Source=LAPTOP-S1SOH3BH;Initial Catalog=CinemaDB;Integrated Security=True";
        SqlConnection conn = null;

        // THÊM BIẾN LƯU USER ID ---------------------------
        int _userID;
        // --------------------------------------------------

        // SỬA CONSTRUCTOR: NHẬN userID
        public FormMainUser(int userID)
        {
            InitializeComponent();
            conn = new SqlConnection(strConnect);
            _userID = userID;   // GÁN GIÁ TRỊ
        }

        private void FormMainUser_Load(object sender, EventArgs e)
        {
            LoadMoviesToUI("");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            LoadMoviesToUI(keyword);
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            // SỬA: phải truyền userID
            FormAccount frm = new FormAccount(_userID);
            frm.ShowDialog();
        }

        private void LoadMoviesToUI(string keyword = "")
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string sql = "SELECT * FROM Movies";

                if (!string.IsNullOrEmpty(keyword))
                {
                    sql += " WHERE Title LIKE N'%" + keyword + "%'";
                }

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                conn.Close();

                flpMovies.Controls.Clear();

                if (dt.Rows.Count == 0)
                {
                    Label lblNoData = new Label();
                    lblNoData.Text = "Không tìm thấy phim nào phù hợp!";
                    lblNoData.AutoSize = true;
                    lblNoData.Font = new Font("Arial", 12, FontStyle.Italic);
                    lblNoData.ForeColor = Color.Red;
                    flpMovies.Controls.Add(lblNoData);
                    return;
                }

                foreach (DataRow row in dt.Rows)
                {
                    Panel pnl = new Panel();
                    pnl.Size = new Size(230, 350);
                    pnl.BackColor = Color.WhiteSmoke;
                    pnl.Margin = new Padding(10);
                    pnl.BorderStyle = BorderStyle.FixedSingle;

                    Label lblName = new Label();
                    lblName.Text = row["Title"].ToString();
                    lblName.Font = new Font("Arial", 11, FontStyle.Bold);
                    lblName.ForeColor = Color.Navy;
                    lblName.AutoSize = false;
                    lblName.Size = new Size(210, 50);
                    lblName.Location = new Point(10, 10);
                    lblName.TextAlign = ContentAlignment.TopCenter;

                    Label lblGenre = new Label();
                    lblGenre.Text = "Thể loại: " + row["Genre"].ToString();
                    lblGenre.ForeColor = Color.Gray;
                    lblGenre.Location = new Point(10, 65);
                    lblGenre.AutoSize = true;

                    Label lblTime = new Label();
                    lblTime.Text = "Thời lượng: " + row["Duration"].ToString() + " phút";
                    lblTime.Location = new Point(10, 90);
                    lblTime.AutoSize = true;

                    Label lblDate = new Label();
                    if (row["ReleaseDate"] != DBNull.Value)
                    {
                        DateTime d = Convert.ToDateTime(row["ReleaseDate"]);
                        lblDate.Text = "Khởi chiếu: " + d.ToString("dd/MM/yyyy");
                    }
                    lblDate.Font = new Font("Arial", 9, FontStyle.Italic);
                    lblDate.Location = new Point(10, 115);
                    lblDate.AutoSize = true;

                    Button btn = new Button();
                    btn.Text = "XEM & ĐẶT VÉ";
                    btn.Size = new Size(200, 40);
                    btn.Location = new Point(13, 290);
                    btn.BackColor = Color.OrangeRed;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.Cursor = Cursors.Hand;

                    btn.Tag = row["MovieID"];
                    btn.Click += Btn_Click;

                    pnl.Controls.Add(lblName);
                    pnl.Controls.Add(lblGenre);
                    pnl.Controls.Add(lblTime);
                    pnl.Controls.Add(lblDate);
                    pnl.Controls.Add(btn);

                    flpMovies.Controls.Add(pnl);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string movieID = btn.Tag.ToString();

            // SỬA: truyền đủ 2 tham số
            FormMovieDetail frm = new FormMovieDetail(movieID, _userID);
            frm.ShowDialog();
        }

        private void FormMainUser_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            dangNhap login = new dangNhap();
            login.Show();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
    }
}
