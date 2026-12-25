
using System;
using System.Windows.Forms;

namespace OrderProcessingSystem.Forms
{
    public partial class FrmMain : Form
    {
        public FrmMain(string username)
        {
            InitializeComponent();

            lblLoggedInUser.Text = "Logged in: " + username;
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void manageItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmItemManagement itemForm = new FrmItemManagement();

            itemForm.MdiParent = this;
            itemForm.Show();
        }

        private void mnuCreateOrder_Click(object sender, EventArgs e)
        {
            FrmOrderManagement orderForm = new FrmOrderManagement();

            orderForm.MdiParent = this;
            orderForm.WindowState = FormWindowState.Maximized;

            orderForm.Show();
        }

        private void viewOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmViewOrders viewOrdersForm = new FrmViewOrders();

            viewOrdersForm.MdiParent = this;
            viewOrdersForm.WindowState = FormWindowState.Maximized;

            viewOrdersForm.Show();
        }
    }
}
