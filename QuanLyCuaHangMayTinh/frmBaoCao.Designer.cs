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
        private Button btnInBaoCao;
        private Button btnXuatPdf;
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
            btnInBaoCao = new Button();
            btnXuatPdf = new Button();
            btnThoat = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(250, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(450, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BÁO CÁO THỐNG KÊ THEO QUÝ & NĂM";
            // 
            // lblNam
            // 
            lblNam.AutoSize = true;
            lblNam.Font = new Font("Segoe UI", 10F);
            lblNam.Location = new Point(30, 76);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(100, 19);
            lblNam.TabIndex = 1;
            lblNam.Text = "Năm thống kê:";
            // 
            // txtNam
            // 
            txtNam.Enabled = false;
            txtNam.Font = new Font("Segoe UI", 10F);
            txtNam.Location = new Point(135, 73);
            txtNam.Name = "txtNam";
            txtNam.Size = new Size(78, 25);
            txtNam.TabIndex = 2;
            txtNam.Text = "2026";
            // 
            // chkTatCaNam
            // 
            chkTatCaNam.AutoSize = true;
            chkTatCaNam.Checked = true;
            chkTatCaNam.CheckState = CheckState.Checked;
            chkTatCaNam.Font = new Font("Segoe UI", 10F);
            chkTatCaNam.Location = new Point(222, 75);
            chkTatCaNam.Name = "chkTatCaNam";
            chkTatCaNam.Size = new Size(118, 23);
            chkTatCaNam.TabIndex = 3;
            chkTatCaNam.Text = "Tất cả các năm";
            chkTatCaNam.CheckedChanged += chkTatCaNam_CheckedChanged;
            // 
            // btnBaoCaoQuy
            // 
            btnBaoCaoQuy.Font = new Font("Segoe UI", 9.5F);
            btnBaoCaoQuy.Location = new Point(352, 70);
            btnBaoCaoQuy.Name = "btnBaoCaoQuy";
            btnBaoCaoQuy.Size = new Size(155, 32);
            btnBaoCaoQuy.TabIndex = 4;
            btnBaoCaoQuy.Text = "Báo cáo theo Quý";
            btnBaoCaoQuy.Click += btnBaoCaoQuy_Click;
            // 
            // btnBaoCaoNam
            // 
            btnBaoCaoNam.Font = new Font("Segoe UI", 9.5F);
            btnBaoCaoNam.Location = new Point(515, 70);
            btnBaoCaoNam.Name = "btnBaoCaoNam";
            btnBaoCaoNam.Size = new Size(155, 32);
            btnBaoCaoNam.TabIndex = 5;
            btnBaoCaoNam.Text = "Báo cáo theo Năm";
            btnBaoCaoNam.Click += btnBaoCaoNam_Click;
            // 
            // btnInBaoCao
            // 
            btnInBaoCao.Font = new Font("Segoe UI", 9.5F);
            btnInBaoCao.Location = new Point(678, 70);
            btnInBaoCao.Name = "btnInBaoCao";
            btnInBaoCao.Size = new Size(125, 32);
            btnInBaoCao.TabIndex = 6;
            btnInBaoCao.Text = "In báo cáo";
            btnInBaoCao.Click += btnInBaoCao_Click;
            // 
            // btnXuatPdf
            // 
            btnXuatPdf.Font = new Font("Segoe UI", 9.5F);
            btnXuatPdf.Location = new Point(811, 70);
            btnXuatPdf.Name = "btnXuatPdf";
            btnXuatPdf.Size = new Size(110, 32);
            btnXuatPdf.TabIndex = 7;
            btnXuatPdf.Text = "Tải PDF";
            btnXuatPdf.Click += btnXuatPdf_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(929, 70);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(90, 32);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(30, 120);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(989, 290);
            gridView.TabIndex = 9;
            // 
            // lblTong
            // 
            lblTong.AutoSize = true;
            lblTong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTong.Location = new Point(30, 426);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(175, 20);
            lblTong.TabIndex = 10;
            lblTong.Text = "Tổng doanh thu: 0 VNĐ";
            // 
            // frmBaoCao
            // 
            ClientSize = new Size(1049, 468);
            Controls.Add(lblTong);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnXuatPdf);
            Controls.Add(btnInBaoCao);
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
