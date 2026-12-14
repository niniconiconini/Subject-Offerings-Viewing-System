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
    public partial class uploadSO : UserControl
    {
        public uploadSO()
        {
            InitializeComponent();
        }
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

        private void bt_upload_Click(object sender, EventArgs e)
        {
            // check if all fields are filled
            if (string.IsNullOrWhiteSpace(cb_acadyr.Text) || string.IsNullOrWhiteSpace(cb_semester.Text) ||
                string.IsNullOrWhiteSpace(cb_program.Text) || string.IsNullOrWhiteSpace(tb_fileName.Text))
            {
                MessageBox.Show("Please input all data.", "Input Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // verify duplicate
            if (IsDuplicate(cb_acadyr.Text.Trim(), cb_semester.Text.Trim(), cb_program.Text.Trim()))
            {
                MessageBox.Show("An entry with the same Academic Year, Semester and Program already exists.", "Duplicate Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // upload to db
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\SOMS.accdb;Persist Security Info=False;";

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                byte[] fileData = File.ReadAllBytes(pickSOattach.FileName);
                string query = "INSERT INTO SOMS(Acad_Yr, Semester, Program, SubjectOffering) " +
                                "VALUES (@acadYr, @semester, @program, @soAttach)";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                // Pass the user's input as parameter

                cmd.Parameters.AddWithValue("@acadYr", cb_acadyr.Text);
                cmd.Parameters.AddWithValue("@semester", cb_semester.Text);
                cmd.Parameters.AddWithValue("@program", cb_program.Text);
                cmd.Parameters.Add("@soAttach", OleDbType.Binary).Value = fileData;

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            // show message box when upload is successful
            MessageBox.Show("Subject Offering uploaded successfully.", "Upload Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            RefreshData();
        }

        private void uploadSO_Load(object sender, EventArgs e)
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\SOMS.accdb;Persist Security Info=False;";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "SELECT Acad_Yr, Semester, Program FROM SOMS";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        public void RefreshData()
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\SOMS.accdb;Persist Security Info=False;";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "SELECT Acad_Yr, Semester, Program FROM SOMS";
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

        // Check if a record with the same Acad_Yr, Semester and Program already exists
        private bool IsDuplicate(string acadYr, string semester, string program)
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\SOMS.accdb;Persist Security Info=False;";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM SOMS WHERE Acad_Yr = @acadYr AND Semester = @semester AND Program = @program";
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@acadYr", acadYr);
                    cmd.Parameters.AddWithValue("@semester", semester);
                    cmd.Parameters.AddWithValue("@program", program);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    int count = 0;
                    if (result != null && result != DBNull.Value)
                    {
                        int.TryParse(result.ToString(), out count);
                    }
                    return count > 0;
                }
            }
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
