using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace RoadSafetyApp
{
    public partial class FormUnpaid : Form
    {
        public FormUnpaid()
        {
            InitializeComponent();
            LoadUnpaid();
        }

        private void LoadUnpaid()
        {
            try
            {
                using var conn = Database.GetConnection(); // ← ИСПРАВЛЕНО: используем общий класс

                string query = "SELECT * FROM vw_UnpaidViolations";

                var cmd = new SqlCommand(query, conn);
                var dt = new DataTable();

                conn.Open();
                dt.Load(cmd.ExecuteReader());

                dgvUnpaid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Деректерді жүктеу кезінде қате: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUnpaid();
        }
    }
}