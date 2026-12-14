using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SOMS
{
    public partial class manageSO : UserControl
    {
        public manageSO()
        {
            InitializeComponent();
        }

        // let other controls know if user logs in
        public event EventHandler LoginSucceeded;

        private void SetActiveButton(Button active) // change active button appearance
        {
            // present nav buttons
            Button[] navButtons = { bt_upload, bt_update, bt_delete};

            foreach (var b in navButtons)
            {
                if (b == null) continue;
                // preserve font family and size; only change style
                var style = (b == active) ? FontStyle.Underline : FontStyle.Regular;
                b.Font = new Font(b.Font.FontFamily, b.Font.Size, style);
            }
        }

        // lock the manage navigation buttons until login
        private void SetNavEnabled(bool enabled)
        {
            bt_upload.Enabled = enabled;
            bt_update.Enabled = enabled;
            bt_delete.Enabled = enabled;
        }

        public void Logout()
        {
            SetNavEnabled(false);

            // show login controls again
            lb_login.Show();
            lb_username.Show(); 
            lb_password.Show();
            tb_username.Show();
            tb_password.Show();
            bt_login.Show();

            // reset sections again
            uploadSO1.Hide();
            updateSO1.Hide();
            deleteSO1.Hide();

            // clear username/password 
            tb_username.Text = string.Empty;
            tb_password.Text = string.Empty;

            // reset button appearance
            SetActiveButton(null);
        }

        private void bt_login_Click(object sender, EventArgs e)
        {
            String username = tb_username.Text;
            String password = tb_password.Text;

            if (username == "admin" && password == "admin123")
            {
                // mark login success: enable nav buttons so they are pressable
                SetNavEnabled(true);

                // notify parent form that login succeeded
                LoginSucceeded?.Invoke(this, EventArgs.Empty);

                // hide login once logged in
                lb_login.Visible = false;
                lb_username.Visible = false;
                lb_password.Visible = false;
                tb_username.Visible = false;
                tb_password.Visible = false;
                bt_login.Visible = false;
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // clear username/password 
                tb_username.Text = string.Empty;
                tb_password.Text = string.Empty;
            }
        }

        private void manageSO_Load(object sender, EventArgs e)
        {
            // disable navigation until user logs in
            SetNavEnabled(false);

            // hide sections until a navigation button is clicked (or after login)
            uploadSO1.Hide();
            updateSO1.Hide();
            deleteSO1.Hide();
        }

        private void bt_upload_Click(object sender, EventArgs e)
        {
            uploadSO1.Show();
            updateSO1.Hide();
            deleteSO1.Hide();
            SetActiveButton(bt_upload);
        }

        private void bt_update_Click(object sender, EventArgs e)
        {
            uploadSO1.Hide();
            updateSO1.Show();
            deleteSO1.Hide();
            SetActiveButton(bt_update);
        }

        private void bt_delete_Click(object sender, EventArgs e)
        {
            uploadSO1.Hide();
            updateSO1.Hide();
            deleteSO1.Show();
            SetActiveButton(bt_delete);
        }

    }
}
