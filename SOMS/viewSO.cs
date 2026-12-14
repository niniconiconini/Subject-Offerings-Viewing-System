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
    public partial class viewSO : UserControl
    {
        public viewSO()
        {
            InitializeComponent();
        }

        private async void bt_search_Click(object sender, EventArgs e)
        {
            // check if all fields are filled
            if (string.IsNullOrWhiteSpace(cb_acadyr.Text) || string.IsNullOrWhiteSpace(cb_semester.Text) ||
                string.IsNullOrWhiteSpace(cb_program.Text))
            {
                MessageBox.Show("Please input all data.", "Input Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            webView21.Source = new Uri("about:blank"); // clean webview before loading new file

            // connect to db
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\SOMS.accdb;Persist Security Info=False;";

            // locate file using year, semester, program
            string query = "SELECT SubjectOffering FROM SOMS WHERE Acad_Yr=@acadYr AND Semester=@semester AND Program=@program";

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            using (OleDbCommand cmd = new OleDbCommand(query, conn))
            {
                                cmd.Parameters.AddWithValue("@acadYr", cb_acadyr.Text);
                cmd.Parameters.AddWithValue("@semester", cb_semester.Text);
                cmd.Parameters.AddWithValue("@program", cb_program.Text);


                conn.Open();

                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        byte[] fileData = (byte[])reader["SubjectOffering"];
                        string tempPath = Path.Combine(Path.GetTempPath(), "preview.pdf");
                        File.WriteAllBytes(tempPath, fileData);

                        await webView21.EnsureCoreWebView2Async();
                        webView21.Source = new Uri(tempPath);
                    }
                    else
                    {
                        MessageBox.Show("No record found for the selected filters.");
                    }
                }
            }
        }

        private void bt_clear_Click(object sender, EventArgs e)
        {
            // clear all fields
            cb_acadyr.SelectedIndex = -1;
            cb_semester.SelectedIndex = -1;
            cb_program.SelectedIndex = -1;

            //clear web viewer preview
            webView21.Source = new Uri("about:blank");
        }

        private async void viewSO_Load(object sender, EventArgs e)
        {
            await webView21.EnsureCoreWebView2Async();
        }
    }
}
