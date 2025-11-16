namespace RoadSafetyApp
{
    partial class FormUnpaid
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvUnpaid;
        private Label lblTitle;
        private Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) 
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvUnpaid = new DataGridView();
            this.lblTitle = new Label();
            this.btnRefresh = new Button();

            this.SuspendLayout();

            // ===== FORM =====
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.ForeColor = Color.White;
            this.ClientSize = new Size(900, 500);
            this.Text = "Төленбеген айыппұлдар";

            // ===== TITLE =====
            lblTitle.Text = "Төленбеген айыппұлдар тізімі";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(500, 40);

            // ===== REFRESH BUTTON =====
            btnRefresh.Text = "Жаңарту";
            btnRefresh.BackColor = Color.FromArgb(50, 120, 200);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(20, 65);
            btnRefresh.Size = new Size(120, 35);
            btnRefresh.Click += btnRefresh_Click;

            // ===== DATAGRID =====
            dgvUnpaid.Location = new Point(20, 110);
            dgvUnpaid.Size = new Size(850, 360);
            dgvUnpaid.ReadOnly = true;
            dgvUnpaid.AllowUserToAddRows = false;
            dgvUnpaid.AllowUserToDeleteRows = false;

            dgvUnpaid.BackgroundColor = Color.FromArgb(45, 45, 45);
            dgvUnpaid.GridColor = Color.Gray;
            dgvUnpaid.BorderStyle = BorderStyle.None;

            dgvUnpaid.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
            dgvUnpaid.DefaultCellStyle.ForeColor = Color.White;
            dgvUnpaid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 70);
            dgvUnpaid.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvUnpaid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
            dgvUnpaid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUnpaid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvUnpaid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ===== Контролдар =====
            this.Controls.Add(lblTitle);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgvUnpaid);

            this.ResumeLayout(false);
        }
    }
}
