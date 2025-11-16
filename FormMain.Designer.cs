namespace RoadSafetyApp
{
    partial class FormMain
    {
        private Button btnDrivers;
        private Button btnFines;
        private Button btnUnpaid;
        private Button btnSearch;

        private void InitializeComponent()
        {
            this.btnDrivers = new Button();
            this.btnFines = new Button();
            this.btnUnpaid = new Button();
            this.btnSearch = new Button();

            this.SuspendLayout();

            // Жүргізушілер базасы
            this.btnDrivers.Text = "Жүргізушілер базасы";
            this.btnDrivers.Font = new Font("Segoe UI", 12F);
            this.btnDrivers.Size = new Size(250, 60);
            this.btnDrivers.Location = new Point(50, 40);
            this.btnDrivers.Click += BtnDrivers_Click;

            // Барлық айыппұлдар
            this.btnFines.Text = "Барлық айыппұлдар";
            this.btnFines.Font = new Font("Segoe UI", 12F);
            this.btnFines.Size = new Size(250, 60);
            this.btnFines.Location = new Point(50, 120);
            this.btnFines.Click += BtnFines_Click;

            // Төленбеген айыппұлдар
            this.btnUnpaid.Text = "Төленбеген айыппұлдар";
            this.btnUnpaid.Font = new Font("Segoe UI", 12F);
            this.btnUnpaid.Size = new Size(250, 60);
            this.btnUnpaid.Location = new Point(50, 200);
            this.btnUnpaid.Click += BtnUnpaid_Click;

            // Іздеу
            this.btnSearch.Text = "Іздеу жүйесі";
            this.btnSearch.Font = new Font("Segoe UI", 12F);
            this.btnSearch.Size = new Size(250, 60);
            this.btnSearch.Location = new Point(50, 280);
            this.btnSearch.Click += BtnSearch_Click;

            // Form settings
            this.ClientSize = new Size(350, 380);
            this.Controls.Add(this.btnDrivers);
            this.Controls.Add(this.btnFines);
            this.Controls.Add(this.btnUnpaid);
            this.Controls.Add(this.btnSearch);
            this.Text = "Жол қозғалысы қауіпсіздігі ИС";

            this.ResumeLayout(false);
        }
    }
}
