namespace RoadSafetyApp
{
    partial class FormFines
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvFines;
        private Label lblTitle;
        private Button btnRefresh;
        private ComboBox cmbStatusFilter;
        private Label lblFilter;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvFines = new DataGridView();
            this.lblTitle = new Label();
            this.btnRefresh = new Button();
            this.cmbStatusFilter = new ComboBox();
            this.lblFilter = new Label();

            this.SuspendLayout();

            // ====== FORM ======
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.ForeColor = Color.White;
            this.ClientSize = new Size(900, 500);
            this.Text = "Барлық айыппұлдар";

            // ====== TITLE ======
            lblTitle.Text = "Барлық айыппұлдар";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(400, 40);

            // ====== FILTER LABEL ======
            lblFilter.Text = "Статус бойынша сүзгі:";
            lblFilter.Location = new Point(20, 70);
            lblFilter.Size = new Size(200, 25);

            // ====== FILTER COMBO ======
            cmbStatusFilter.Location = new Point(200, 65);
            cmbStatusFilter.Size = new Size(180, 30);
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Items.Add("Барлығы");
            cmbStatusFilter.Items.Add("Күтуде");
            cmbStatusFilter.Items.Add("Төленбеген");
            cmbStatusFilter.Items.Add("Төленді");
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            cmbStatusFilter.SelectedIndex = 0;

            // ====== REFRESH BUTTON ======
            btnRefresh.Text = "Жаңарту";
            btnRefresh.BackColor = Color.FromArgb(50, 120, 200);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(400, 65);
            btnRefresh.Size = new Size(120, 30);
            btnRefresh.Click += btnRefresh_Click;

            // ====== DATAGRID ======
            dgvFines.Location = new Point(20, 110);
            dgvFines.Size = new Size(850, 360);
            dgvFines.ReadOnly = true;
            dgvFines.AllowUserToAddRows = false;
            dgvFines.AllowUserToDeleteRows = false;
            dgvFines.BackgroundColor = Color.FromArgb(45, 45, 45);
            dgvFines.GridColor = Color.Gray;
            dgvFines.BorderStyle = BorderStyle.None;

            dgvFines.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
            dgvFines.DefaultCellStyle.ForeColor = Color.White;
            dgvFines.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 70);
            dgvFines.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvFines.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
            dgvFines.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFines.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvFines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ===== ADD CONTROLS ======
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblFilter);
            this.Controls.Add(cmbStatusFilter);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgvFines);

            this.ResumeLayout(false);
        }
    }
}
