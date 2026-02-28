namespace QuanLyQuanNet.Forms
{
    partial class FrmMayTinh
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
            panelMain = new Panel();
            panel3 = new Panel();
            lblWelcome = new Label();
            panelMenu = new Panel();
            btnTaiKhoan = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            dgvMayTinh = new DataGridView();
            panelTop = new Panel();
            btnDangXuat = new Button();
            panel2 = new Panel();
            label5 = new Label();
            panelContent = new Panel();
            btnXoa = new Button();
            btnThem = new Button();
            panelRight = new Panel();
            btnHuy = new Button();
            btnLuu = new Button();
            groupBox1 = new GroupBox();
            label4 = new Label();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnSua = new Button();
            panelMain.SuspendLayout();
            panel3.SuspendLayout();
            panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMayTinh).BeginInit();
            panelTop.SuspendLayout();
            panelContent.SuspendLayout();
            panelRight.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(panel3);
            panelMain.Controls.Add(panelMenu);
            panelMain.Controls.Add(dgvMayTinh);
            panelMain.Controls.Add(panelTop);
            panelMain.Controls.Add(panelContent);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(941, 441);
            panelMain.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightGray;
            panel3.Controls.Add(lblWelcome);
            panel3.Location = new Point(142, 51);
            panel3.Name = "panel3";
            panel3.Size = new Size(787, 65);
            panel3.TabIndex = 7;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = SystemColors.ButtonHighlight;
            lblWelcome.Location = new Point(193, 19);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(342, 25);
            lblWelcome.TabIndex = 8;
            lblWelcome.Text = "CHÀO MỪNG BẠN ĐÃ TRỞ LẠI (TÊN)";
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(35, 69, 133);
            panelMenu.Controls.Add(btnTaiKhoan);
            panelMenu.Controls.Add(button5);
            panelMenu.Controls.Add(button4);
            panelMenu.Controls.Add(button3);
            panelMenu.Controls.Add(button2);
            panelMenu.Controls.Add(button1);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 45);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(130, 396);
            panelMenu.TabIndex = 6;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.BackColor = Color.FromArgb(31, 58, 110);
            btnTaiKhoan.FlatStyle = FlatStyle.Popup;
            btnTaiKhoan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTaiKhoan.ForeColor = Color.White;
            btnTaiKhoan.Location = new Point(12, 300);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(107, 35);
            btnTaiKhoan.TabIndex = 13;
            btnTaiKhoan.Text = "Tài khoản";
            btnTaiKhoan.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(31, 58, 110);
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(12, 242);
            button5.Name = "button5";
            button5.Size = new Size(107, 35);
            button5.TabIndex = 12;
            button5.Text = "Hoá đơn";
            button5.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(31, 58, 110);
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(12, 189);
            button4.Name = "button4";
            button4.Size = new Size(107, 35);
            button4.TabIndex = 11;
            button4.Text = "Phiên chơi";
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(31, 58, 110);
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(12, 133);
            button3.Name = "button3";
            button3.Size = new Size(107, 35);
            button3.TabIndex = 10;
            button3.Text = "Khách hàng";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(31, 58, 110);
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(12, 80);
            button2.Name = "button2";
            button2.Size = new Size(107, 35);
            button2.TabIndex = 9;
            button2.Text = "Khu vực";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(31, 58, 110);
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(12, 25);
            button1.Name = "button1";
            button1.Size = new Size(107, 35);
            button1.TabIndex = 8;
            button1.Text = "Máy tính";
            button1.UseVisualStyleBackColor = false;
            // 
            // dgvMayTinh
            // 
            dgvMayTinh.AllowUserToAddRows = false;
            dgvMayTinh.AllowUserToDeleteRows = false;
            dgvMayTinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMayTinh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMayTinh.Location = new Point(142, 164);
            dgvMayTinh.MultiSelect = false;
            dgvMayTinh.Name = "dgvMayTinh";
            dgvMayTinh.Size = new Size(522, 262);
            dgvMayTinh.TabIndex = 1;
            dgvMayTinh.CellContentClick += dgvMayTinh_CellContentClick;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(46, 94, 170);
            panelTop.Controls.Add(btnDangXuat);
            panelTop.Controls.Add(panel2);
            panelTop.Controls.Add(label5);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(941, 45);
            panelTop.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(218, 218, 217);
            btnDangXuat.FlatStyle = FlatStyle.Popup;
            btnDangXuat.Location = new Point(840, 8);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(89, 31);
            btnDangXuat.TabIndex = 14;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 192, 192);
            panel2.Location = new Point(142, 51);
            panel2.Name = "panel2";
            panel2.Size = new Size(704, 68);
            panel2.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(12, 9);
            label5.Name = "label5";
            label5.Size = new Size(196, 25);
            label5.TabIndex = 0;
            label5.Text = "QUẢN LÝ QUÁN NET";
            // 
            // panelContent
            // 
            panelContent.Controls.Add(btnXoa);
            panelContent.Controls.Add(btnThem);
            panelContent.Controls.Add(panelRight);
            panelContent.Controls.Add(btnSua);
            panelContent.Location = new Point(136, 45);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(811, 408);
            panelContent.TabIndex = 0;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(218, 218, 217);
            btnXoa.FlatStyle = FlatStyle.Popup;
            btnXoa.Location = new Point(199, 86);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(218, 218, 217);
            btnThem.FlatStyle = FlatStyle.Popup;
            btnThem.Location = new Point(6, 86);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(btnHuy);
            panelRight.Controls.Add(btnLuu);
            panelRight.Controls.Add(groupBox1);
            panelRight.Location = new Point(534, 86);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(259, 295);
            panelRight.TabIndex = 2;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(218, 218, 217);
            btnHuy.FlatStyle = FlatStyle.Popup;
            btnHuy.Location = new Point(141, 261);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(88, 23);
            btnHuy.TabIndex = 7;
            btnHuy.Text = "Huỷ";
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(218, 218, 217);
            btnLuu.FlatStyle = FlatStyle.Popup;
            btnLuu.Location = new Point(26, 261);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(91, 23);
            btnLuu.TabIndex = 6;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.MenuHighlight;
            groupBox1.Location = new Point(7, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(243, 240);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin máy";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(5, 185);
            label4.Name = "label4";
            label4.Size = new Size(69, 17);
            label4.TabIndex = 13;
            label4.Text = "Trạng thái:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(80, 182);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(153, 25);
            comboBox2.TabIndex = 12;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(80, 133);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(153, 25);
            comboBox1.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(80, 88);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(153, 25);
            textBox2.TabIndex = 10;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(81, 44);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(153, 25);
            textBox1.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(5, 136);
            label3.Name = "label3";
            label3.Size = new Size(57, 17);
            label3.TabIndex = 8;
            label3.Text = "Khu vực:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(5, 91);
            label2.Name = "label2";
            label2.Size = new Size(59, 17);
            label2.TabIndex = 7;
            label2.Text = "Tên máy:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(6, 47);
            label1.Name = "label1";
            label1.Size = new Size(58, 17);
            label1.TabIndex = 6;
            label1.Text = "Mã máy:";
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(218, 218, 217);
            btnSua.FlatStyle = FlatStyle.Popup;
            btnSua.Location = new Point(103, 86);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 23);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // FrmMayTinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(941, 441);
            Controls.Add(panelMain);
            Name = "FrmMayTinh";
            Text = "QuanLyMayTinh";
            Load += FrmMayTinh_Load;
            panelMain.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMayTinh).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelContent.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private DataGridView dgvMayTinh;
        private Panel panelTop;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Panel panelRight;
        private GroupBox groupBox1;
        private Label label1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private Label label4;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private Button btnHuy;
        private Button btnLuu;
        private Label label5;
        private Panel panel2;
        private Panel panel3;
        private Label lblWelcome;
        private Panel panelContent;
        private Button button1;
        private Button btnTaiKhoan;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Panel panelMenu;
        private Button btnDangXuat;
    }
}