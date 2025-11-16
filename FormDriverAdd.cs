using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormDriverAdd : Form
    {
        public FormDriverAdd()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using var conn = Database.GetConnection();
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_InsertDriver", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FullName", txtName.Text);
                cmd.Parameters.AddWithValue("@BirthDate", dtBirth.Value);
                cmd.Parameters.AddWithValue("@LicenseNumber", txtLicense.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Жүргізуші сәтті қосылды!");
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Қате: " + ex.Message);
            }
        }
    }
}
