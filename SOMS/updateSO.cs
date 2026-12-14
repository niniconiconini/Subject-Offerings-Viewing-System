using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SOMS
{
    public partial class updateSO : UserControl
    {
        public updateSO()
        {
            InitializeComponent();
        }

        private void updateSO_Load(object sender, EventArgs e)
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

        private void dataGridView1_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            cb_acadyr.Text = row.Cells["Acad_Yr"].Value.ToString();
            cb_semester.Text = row.Cells["Semester"].Value.ToString();
            cb_program.Text = row.Cells["Program"].Value.ToString();

            this.Tag = row.Cells["SOMSID"].Value;
        }

        public event EventHandler UpdatedSO;

        private void bt_browse_Click(object sender, EventArgs e)
        {
            try
            {
                pickSOattach.InitialDirectory = "";
                pickSOattach.Title = "Select a file";
                pickSOattach.FileName = string.Empty;
                pickSOattach.ShowHelp = false;
                pickSOattach.Filter = "PDF Files (*.pdf)|*.pdf";
                DialogResult result = pickSOattach.ShowDialog();
                if (result == DialogResult.Cancel) // show selected file in text box
                {
                    // if none selected / cancelled
                }
                else
                {
                        tb_fileName.Text = pickSOattach.FileName;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void bt_update_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(cb_acadyr.Text) ||
                string.IsNullOrWhiteSpace(cb_semester.Text) ||
                string.IsNullOrWhiteSpace(cb_program.Text) ||
                string.IsNullOrWhiteSpace(tb_fileName.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                // Read new PDF file
                byte[] fileData = File.ReadAllBytes(pickSOattach.FileName);

                // Get ID for update
                int offeringID = Convert.ToInt32(this.Tag);

                string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\SOMS.accdb;Persist Security Info=False;";

                // Update query
                string query = "UPDATE SOMS SET [Acad_Yr] = ?, [Semester] = ?, [Program] = ?, [SubjectOffering] = ? WHERE [SOMSID] = ?";

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("Acad_Yr", cb_acadyr.Text);
                    cmd.Parameters.AddWithValue("Semester", cb_semester.Text);
                    cmd.Parameters.AddWithValue("Program", cb_program.Text);
                    cmd.Parameters.Add("SubjectOffering", OleDbType.LongVarBinary).Value = fileData;
                    cmd.Parameters.AddWithValue("SOMSID", Convert.ToInt32(this.Tag));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Subject Offering updated successfully.");

                // Notify parent to refresh DataGridView
                UpdatedSO?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            ClearFields();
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

        public void ClearFields()
        {
            cb_acadyr.SelectedIndex = -1;
            cb_semester.SelectedIndex = -1;
            cb_program.SelectedIndex = -1;
            tb_fileName.Clear();
        }

        private void bt_refresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void bt_clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
