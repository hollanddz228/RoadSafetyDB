using System;
using System.Windows.Forms;

namespace RoadSafetyApp
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void BtnDrivers_Click(object sender, EventArgs e)
        {
            new FormDrivers().ShowDialog();
        }

        private void BtnFines_Click(object sender, EventArgs e)
        {
            new FormFines().ShowDialog();
        }

        private void BtnUnpaid_Click(object sender, EventArgs e)
        {
            new FormUnpaid().ShowDialog(); // ← ИСПРАВЛЕНО: FormUnpaid вместо FormUnpaid
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            new FormSearch().ShowDialog();
        }
    }
}