namespace RoadSafetyApp
{
    partial class FormDrivers
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvDrivers;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvDrivers = new DataGridView();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();

            this.SuspendLayout();

            // Таблица – Тёмный стиль МВД
            this.dgvDrivers.BackgroundColor = Color.FromArgb(30, 30, 30);
            this.dgvDrivers.BorderStyle = BorderStyle.None;
            this.dgvDrivers.GridColor = Color.Gray;
            this.dgvDrivers.EnableHeadersVisualStyles = false;

            this.dgvDrivers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            this.dgvDrivers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvDrivers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            this.dgvDrivers.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
            this.dgvDrivers.DefaultCellStyle.ForeColor = Color.White;
            this.dgvDrivers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 130, 180);
            this.dgvDrivers.DefaultCellStyle.SelectionForeColor = Color.White;

            this.dgvDrivers.RowTemplate.Height = 28;

            this.dgvDrivers.Location = new Point(20, 20);
            this.dgvDrivers.Size = new Size(760, 350);
            this.dgvDrivers.ReadOnly = true;
            this.dgvDrivers.MultiSelect = false;
            this.dgvDrivers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Қосу
            this.btnAdd.Text = "Қосу";
            this.btnAdd.Font = new Font("Segoe UI", 11);
            this.btnAdd.Size = new Size(120, 40);
            this.btnAdd.Location = new Point(20, 390);
            this.btnAdd.Click += btnAdd_Click;

            // Өзгерту
            this.btnEdit.Text = "Өзгерту";
            this.btnEdit.Font = new Font("Segoe UI", 11);
            this.btnEdit.Size = new Size(120, 40);
            this.btnEdit.Location = new Point(150, 390);
            this.btnEdit.Click += btnEdit_Click;

            // Өшіру
            this.btnDelete.Text = "Өшіру";
            this.btnDelete.Font = new Font("Segoe UI", 11);
            this.btnDelete.Size = new Size(120, 40);
            this.btnDelete.Location = new Point(280, 390);
            this.btnDelete.Click += btnDelete_Click;

            // Form settings
            this.ClientSize = new Size(800, 460);
            this.Controls.Add(this.dgvDrivers);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);

            this.Text = "Жүргізушілер базасы";
            this.ResumeLayout(false);
        }
    }
}
