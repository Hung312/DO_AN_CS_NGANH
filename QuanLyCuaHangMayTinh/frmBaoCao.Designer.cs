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
            btnThoat = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(225, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "BÁO CÁO THỐNG KÊ THEO QUÝ & NĂM";

            lblNam.AutoSize = true;
            lblNam.Font = new Font("Segoe UI", 10F);
            lblNam.Location = new Point(35, 76);
            lblNam.Text = "Năm thống kê:";

            lblTong.AutoSize = true;
            lblTong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTong.Location = new Point(35, 412);
            lblTong.Text = "Tổng doanh thu: 0 VNĐ";

            txtNam.Enabled = false;
            txtNam.Font = new Font("Segoe UI", 10F);
            txtNam.Location = new Point(140, 73);
            txtNam.Size = new Size(80, 25);
            txtNam.Text = "2026";

            chkTatCaNam.AutoSize = true;
            chkTatCaNam.Checked = true;
            chkTatCaNam.CheckState = CheckState.Checked;
            chkTatCaNam.Font = new Font("Segoe UI", 10F);
            chkTatCaNam.Location = new Point(232, 75);
            chkTatCaNam.Text = "Tất cả các năm";
            chkTatCaNam.CheckedChanged += chkTatCaNam_CheckedChanged;

            btnBaoCaoQuy.Font = new Font("Segoe UI", 9.5F);
            btnBaoCaoQuy.Location = new Point(365, 70);
            btnBaoCaoQuy.Size = new Size(155, 32);
            btnBaoCaoQuy.Text = "Báo cáo theo Quý";
            btnBaoCaoQuy.Click += btnBaoCaoQuy_Click;

            btnBaoCaoNam.Font = new Font("Segoe UI", 9.5F);
            btnBaoCaoNam.Location = new Point(528, 70);
            btnBaoCaoNam.Size = new Size(155, 32);
            btnBaoCaoNam.Text = "Báo cáo theo Năm";
            btnBaoCaoNam.Click += btnBaoCaoNam_Click;

            btnInBaoCao.Font = new Font("Segoe UI", 9.5F);
            btnInBaoCao.Location = new Point(691, 70);
            btnInBaoCao.Size = new Size(125, 32);
            btnInBaoCao.Text = "In báo cáo";
            btnInBaoCao.Click += btnInBaoCao_Click;

            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(824, 70);
            btnThoat.Size = new Size(95, 32);
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;

            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(35, 120);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(884, 275);

            ClientSize = new Size(954, 455);
            Controls.Add(lblTong);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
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
