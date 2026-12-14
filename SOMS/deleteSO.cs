using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SOMS
{
    public partial class deleteSO : UserControl
    {
        public deleteSO()
        {
            InitializeComponent();
        }

        private void deleteSO_Load(object sender, EventArgs e)
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\SOMS.accdb;Persist Security Info=False;";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "SELECT SOMSID, Acad_Yr, Semester, Program FROM SOMS";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void bt_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to cancel.");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int somsID = Convert.ToInt32(row.Cells["SOMSID"].Value);

            var confirmResult = MessageBox.Show("Are you sure to delete this subject offering?", "Confirm Cancel", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\SOMS.accdb;Persist Security Info=False;";
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = "DELETE FROM SOMS WHERE SOMSID=?";
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("SOMSID", somsID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Subject Offering deleted successfully.");
            }

            RefreshData();
        }

        public void RefreshData()
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\SOMS.accdb;Persist Security Info=False;";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "SELECT SOMSID, Acad_Yr, Semester, Program FROM SOMS";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void bt_refresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }
    }
}
