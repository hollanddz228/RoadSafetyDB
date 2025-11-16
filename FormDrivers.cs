using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormDrivers : Form
    {
        public FormDrivers()
        {
            InitializeComponent();
            LoadDrivers();
        }

        private void LoadDrivers()
        {
            try
            {
                using var conn = Database.GetConnection();
                conn.Open();

                string query = "SELECT DriverID, FullName, LicenseNumber, PaidTotal, ViolationsCount, TotalFines FROM vw_DriverPayments";

                using var da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDrivers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Деректерді жүктеу кезінде қате: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormDriverAdd add = new FormDriverAdd();
            if (add.ShowDialog() == DialogResult.OK)
                LoadDrivers();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Өзгерту үшін жүргізушіні таңдаңыз.");
                return;
            }

            int id = Convert.ToInt32(dgvDrivers.SelectedRows[0].Cells["DriverID"].Value);
            string name = dgvDrivers.SelectedRows[0].Cells["FullName"].Value.ToString();
            string license = dgvDrivers.SelectedRows[0].Cells["LicenseNumber"].Value.ToString();

            FormDriverEdit edit = new FormDriverEdit(id, name, license);
            if (edit.ShowDialog() == DialogResult.OK)
                LoadDrivers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Өшіру үшін жүргізушіні таңдаңыз.");
                return;
            }

            int id = Convert.ToInt32(dgvDrivers.SelectedRows[0].Cells["DriverID"].Value);

            if (MessageBox.Show("Жүргізушіні өшіруді растайсыз ба?", "Растау", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                using var conn = Database.GetConnection();
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_DeleteDriver", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DriverID", id);
                cmd.ExecuteNonQuery();

                LoadDrivers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Өшіру кезінде қате: " + ex.Message);
            }
        }
    }
}
