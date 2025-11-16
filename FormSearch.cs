using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace RoadSafetyApp
{
    public partial class FormSearch : Form
    {
        public FormSearch()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchData();
        }

        private void SearchData()
        {
            try
            {
                using var conn = Database.GetConnection();
                
                // Исправленный запрос с реальными именами столбцов
                string query = @"SELECT * FROM vw_ViolationsByDriver 
                               WHERE FullName LIKE @search OR 
                                     ViolationType LIKE @search OR
                                     Location LIKE @search OR
                                     Status LIKE @search OR
                                     CAST(FineAmount AS NVARCHAR(50)) LIKE @search OR
                                     CAST(ViolationID AS NVARCHAR(50)) LIKE @search OR
                                     CAST(DriverID AS NVARCHAR(50)) LIKE @search";

                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                var dt = new DataTable();
                conn.Open();
                dt.Load(cmd.ExecuteReader());

                dgvSearchResults.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Ешқандай нәтиже табылмады", "Іздеу нәтижесі");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Іздеу кезінде қате: " + ex.Message);
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchData();
                e.Handled = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            dgvSearchResults.DataSource = null;
        }
    }
}