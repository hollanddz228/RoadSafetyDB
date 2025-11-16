using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace RoadSafetyApp
{
    public partial class FormFines : Form
    {
        public FormFines()
        {
            InitializeComponent();
            LoadFines();
        }

        private void LoadFines(string status = null)
        {
            try
            {
                using var conn = Database.GetConnection(); // ← ИСПОЛЬЗУЙТЕ Database.GetConnection()
                string query = "SELECT * FROM vw_ViolationsByDriver";

                if (status != null && status != "Барлығы")
                {
                    query += " WHERE Status = @status";
                }

                var cmd = new SqlCommand(query, conn);

                if (status != null && status != "Барлығы")
                    cmd.Parameters.AddWithValue("@status", status);

                var dt = new DataTable();
                conn.Open();
                dt.Load(cmd.ExecuteReader());

                dgvFines.DataSource = dt;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL қате: {ex.Message}\nКод: {ex.Number}", "Қате");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Қате: {ex.Message}", "Қате");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadFines(null);
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatusFilter.SelectedItem != null)
            {
                LoadFines(cmbStatusFilter.SelectedItem.ToString());
            }
        }
    }
}