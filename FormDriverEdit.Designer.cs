namespace RoadSafetyApp
{
    partial class FormDriverEdit
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblName;
        private Label lblBirth;
        private Label lblLicense;
        private Label lblAddress;
        private Label lblPhone;

        private TextBox txtName;
        private TextBox txtLicense;
        private TextBox txtAddress;
        private TextBox txtPhone;
        private DateTimePicker dtBirth;

        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new Label();
            this.lblBirth = new Label();
            this.lblLicense = new Label();
            this.lblAddress = new Label();
            this.lblPhone = new Label();

            this.txtName = new TextBox();
            this.txtLicense = new TextBox();
            this.txtAddress = new TextBox();
            this.txtPhone = new TextBox();

            this.dtBirth = new DateTimePicker();

            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // ===== СТИЛЬ ФОРМЫ (Dark UI МВД) =====
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            // ===== LABELS =====
            lblName.Text = "Аты-жөні:";
            lblName.Location = new Point(20, 20);
            lblName.Size = new Size(120, 25);

            lblBirth.Text = "Туған күні:";
            lblBirth.Location = new Point(20, 70);
            lblBirth.Size = new Size(120, 25);

            lblLicense.Text = "Куәлік №:";
            lblLicense.Location = new Point(20, 120);
            lblLicense.Size = new Size(120, 25);

            lblAddress.Text = "Мекенжай:";
            lblAddress.Location = new Point(20, 170);
            lblAddress.Size = new Size(120, 25);

            lblPhone.Text = "Телефон:";
            lblPhone.Location = new Point(20, 220);
            lblPhone.Size = new Size(120, 25);

            // ===== INPUTS =====
            txtName.Location = new Point(150, 20);
            txtName.Size = new Size(250, 30);

            dtBirth.Location = new Point(150, 70);
            dtBirth.Size = new Size(250, 30);

            txtLicense.Location = new Point(150, 120);
            txtLicense.Size = new Size(250, 30);

            txtAddress.Location = new Point(150, 170);
            txtAddress.Size = new Size(250, 30);

            txtPhone.Location = new Point(150, 220);
            txtPhone.Size = new Size(250, 30);

            // ===== BUTTONS =====
            btnSave.Text = "Сақтау";
            btnSave.BackColor = Color.FromArgb(50, 120, 200);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(150, 280);
            btnSave.Size = new Size(120, 40);
            btnSave.Click += btnSave_Click;

            btnCancel.Text = "Болдырмау";
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(280, 280);
            btnCancel.Size = new Size(120, 40);
            btnCancel.Click += (s, e) => this.Close();

            // ===== FORM SETTINGS =====
            this.ClientSize = new Size(430, 350);

            this.Controls.Add(lblName);
            this.Controls.Add(lblBirth);
            this.Controls.Add(lblLicense);
            this.Controls.Add(lblAddress);
            this.Controls.Add(lblPhone);

            this.Controls.Add(txtName);
            this.Controls.Add(dtBirth);
            this.Controls.Add(txtLicense);
            this.Controls.Add(txtAddress);
            this.Controls.Add(txtPhone);

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            this.Text = "Жүргізушіні өзгерту";
            this.ResumeLayout(false);
        }
    }
}
