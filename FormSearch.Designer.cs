namespace RoadSafetyApp
{
    partial class FormSearch
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvSearchResults;
        private Label lblTitle;
        private Label lblSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtSearch = new TextBox();
            this.btnSearch = new Button();
            this.btnClear = new Button();
            this.dgvSearchResults = new DataGridView();
            this.lblTitle = new Label();
            this.lblSearch = new Label();

            this.SuspendLayout();

            // ====== FORM ======
            this.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.ForeColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Text = "Іздеу жүйесі";

            // ====== TITLE ======
            lblTitle.Text = "Іздеу жүйесі";
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 15);
            lblTitle.Size = new System.Drawing.Size(400, 40);

            // ====== SEARCH LABEL ======
            lblSearch.Text = "Іздеу сөзі:";
            lblSearch.Location = new System.Drawing.Point(20, 70);
            lblSearch.Size = new System.Drawing.Size(100, 25);

            // ====== SEARCH TEXTBOX ======
            txtSearch.Location = new System.Drawing.Point(120, 65);
            txtSearch.Size = new System.Drawing.Size(300, 25);
            txtSearch.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            txtSearch.ForeColor = System.Drawing.Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.KeyPress += txtSearch_KeyPress;

            // ====== SEARCH BUTTON ======
            btnSearch.Text = "Іздеу";
            btnSearch.BackColor = System.Drawing.Color.FromArgb(50, 120, 200);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Location = new System.Drawing.Point(440, 65);
            btnSearch.Size = new System.Drawing.Size(120, 30);
            btnSearch.Click += btnSearch_Click;

            // ====== CLEAR BUTTON ======
            btnClear.Text = "Тазарту";
            btnClear.BackColor = System.Drawing.Color.FromArgb(80, 80, 80);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new System.Drawing.Point(580, 65);
            btnClear.Size = new System.Drawing.Size(120, 30);
            btnClear.Click += btnClear_Click;

            // ====== DATAGRID ======
            dgvSearchResults.Location = new System.Drawing.Point(20, 110);
            dgvSearchResults.Size = new System.Drawing.Size(850, 350);
            dgvSearchResults.ReadOnly = true;
            dgvSearchResults.AllowUserToAddRows = false;
            dgvSearchResults.AllowUserToDeleteRows = false;
            dgvSearchResults.BackgroundColor = System.Drawing.Color.FromArgb(45, 45, 45);
            dgvSearchResults.GridColor = System.Drawing.Color.Gray;
            dgvSearchResults.BorderStyle = BorderStyle.None;
            dgvSearchResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvSearchResults.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            dgvSearchResults.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvSearchResults.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(70, 70, 70);
            dgvSearchResults.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            dgvSearchResults.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            dgvSearchResults.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvSearchResults.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvSearchResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ===== ADD CONTROLS ======
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
            this.Controls.Add(btnClear);
            this.Controls.Add(dgvSearchResults);

            this.ResumeLayout(false);
        }
    }
}