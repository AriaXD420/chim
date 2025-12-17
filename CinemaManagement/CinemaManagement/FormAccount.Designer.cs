namespace CinemaManagement
{
    partial class FormAccount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAccount));
            lblUsername = new Label();
            dtgvHistory = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblFullName = new Label();
            ((System.ComponentModel.ISupportInitialize)dtgvHistory).BeginInit();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(143, 82);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(30, 20);
            lblUsername.TabIndex = 0;
            lblUsername.Text = ". . . ";
            // 
            // dtgvHistory
            // 
            dtgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgvHistory.Location = new Point(12, 311);
            dtgvHistory.Name = "dtgvHistory";
            dtgvHistory.ReadOnly = true;
            dtgvHistory.RowHeadersWidth = 51;
            dtgvHistory.Size = new Size(516, 208);
            dtgvHistory.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Britannic Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(143, 39);
            label1.Name = "label1";
            label1.Size = new Size(311, 33);
            label1.TabIndex = 3;
            label1.Text = "THÔNG TIN TÀI KHOẢN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(-13, 226);
            label2.Name = "label2";
            label2.Size = new Size(1239, 20);
            label2.TabIndex = 4;
            label2.Text = resources.GetString("label2.Text");
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 288);
            label3.Name = "label3";
            label3.Size = new Size(117, 20);
            label3.TabIndex = 5;
            label3.Text = "LỊCH SỬ ĐẶT VÉ";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(143, 102);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(26, 20);
            lblFullName.TabIndex = 6;
            lblFullName.Text = ". . .";
            // 
            // FormAccount
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 531);
            Controls.Add(lblFullName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtgvHistory);
            Controls.Add(lblUsername);
            Name = "FormAccount";
            Text = "FormAccount";
            Load += FormAccount_Load;
            ((System.ComponentModel.ISupportInitialize)dtgvHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsername;
        private DataGridView dtgvHistory;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblFullName;
    }
}