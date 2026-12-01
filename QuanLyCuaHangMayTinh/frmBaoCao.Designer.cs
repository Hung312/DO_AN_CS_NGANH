namespace QuanLyCuaHangMayTinh
{
    partial class frmBaoCao
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblNam;
        private Label lblTong;
        private TextBox txtNam;
        private CheckBox chkTatCaNam;
        private Button btnBaoCaoQuy;
        private Button btnBaoCaoNam;
        private Button btnThoat;
        private DataGridView gridView;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblNam = new Label();
            lblTong = new Label();
            txtNam = new TextBox();
            chkTatCaNam = new CheckBox();
            btnBaoCaoQuy = new Button();
            btnBaoCaoNam = new Button();
            btnThoat = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(155, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(450, 32);
            lblTitle.TabIndex = 8;
            lblTitle.Text = "BÁO CÁO THỐNG KÊ THEO QUÝ & NĂM";
            // 
            // lblNam
            // 
            lblNam.AutoSize = true;
            lblNam.Font = new Font("Segoe UI", 10F);
            lblNam.Location = new Point(35, 76);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(100, 19);
            lblNam.TabIndex = 7;
            lblNam.Text = "Năm thống kê:";
            // 
            // lblTong
            // 
            lblTong.AutoSize = true;
            lblTong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTong.Location = new Point(35, 408);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(175, 20);
            lblTong.TabIndex = 0;
            lblTong.Text = "Tổng doanh thu: 0 VNĐ";
            // 
            // txtNam
            // 
            txtNam.Enabled = false;
            txtNam.Font = new Font("Segoe UI", 10F);
            txtNam.Location = new Point(140, 73);
            txtNam.Name = "txtNam";
            txtNam.Size = new Size(90, 25);
            txtNam.TabIndex = 6;
            txtNam.Text = "2026";
            // 
            // chkTatCaNam
            // 
            chkTatCaNam.AutoSize = true;
            chkTatCaNam.Checked = true;
            chkTatCaNam.CheckState = CheckState.Checked;
            chkTatCaNam.Font = new Font("Segoe UI", 10F);
            chkTatCaNam.Location = new Point(245, 75);
            chkTatCaNam.Name = "chkTatCaNam";
            chkTatCaNam.Size = new Size(118, 23);
            chkTatCaNam.TabIndex = 5;
            chkTatCaNam.Text = "Tất cả các năm";
            chkTatCaNam.CheckedChanged += chkTatCaNam_CheckedChanged;
            // 
            // btnBaoCaoQuy
            // 
            btnBaoCaoQuy.Font = new Font("Segoe UI", 9.5F);
            btnBaoCaoQuy.Location = new Point(385, 70);
            btnBaoCaoQuy.Name = "btnBaoCaoQuy";
            btnBaoCaoQuy.Size = new Size(135, 32);
            btnBaoCaoQuy.TabIndex = 4;
            btnBaoCaoQuy.Text = "Báo cáo theo Quý";
            btnBaoCaoQuy.Click += btnBaoCaoQuy_Click;
            // 
            // btnBaoCaoNam
            // 
            btnBaoCaoNam.Font = new Font("Segoe UI", 9.5F);
            btnBaoCaoNam.Location = new Point(530, 70);
            btnBaoCaoNam.Name = "btnBaoCaoNam";
            btnBaoCaoNam.Size = new Size(135, 32);
            btnBaoCaoNam.TabIndex = 3;
            btnBaoCaoNam.Text = "Báo cáo theo Năm";
            btnBaoCaoNam.Click += btnBaoCaoNam_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(675, 70);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(85, 32);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(35, 120);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(725, 270);
            gridView.TabIndex = 1;
            // 
            // frmBaoCao
            // 
            ClientSize = new Size(795, 450);
            Controls.Add(lblTong);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnBaoCaoNam);
            Controls.Add(btnBaoCaoQuy);
            Controls.Add(chkTatCaNam);
            Controls.Add(txtNam);
            Controls.Add(lblNam);
            Controls.Add(lblTitle);
            Name = "frmBaoCao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Báo cáo thống kê";
            Load += frmBaoCao_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
