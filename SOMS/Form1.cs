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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void SetActiveButton(Button active) // change active button appearance
        {
            // present nav buttons
            Button[] navButtons = { bt_manage, bt_view };

            foreach (var b in navButtons)
            {
                if (b == null) continue;
                // preserve font family and size; only change style
                var style = (b == active) ? FontStyle.Underline : FontStyle.Regular;
                b.Font = new Font(b.Font.FontFamily, b.Font.Size, style);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            viewSO1.Show();
            manageSO1.Hide();
            SetActiveButton(bt_view);

            // hide logout button until user logs in via manageSO
            bt_logout.Visible = false;

            // subscribe to login event from the manageSO control
            manageSO1.LoginSucceeded += manageSO_LoginSucceeded;
        }

        // event handler to match login succeed
        private void manageSO_LoginSucceeded(object sender, EventArgs e)
        {
            // show logout button when user logs in
            bt_logout.Visible = true;
        }

        private void bt_view_Click(object sender, EventArgs e)
        {
            viewSO1.Show();
            manageSO1.Hide();
            SetActiveButton(bt_view);
        }

        private void bt_manage_Click(object sender, EventArgs e)
        {
            manageSO1.Show();
            viewSO1.Hide();
            SetActiveButton(bt_manage);
        }

        private void bt_logout_Click(object sender, EventArgs e)
        {
            // hide logout and tell manageSO to reset to logged-out state
            bt_logout.Visible = false;
            manageSO1.Logout();

            // return to view section
            viewSO1.Show();
            manageSO1.Hide();
            SetActiveButton(bt_view);
        }
    }
}
