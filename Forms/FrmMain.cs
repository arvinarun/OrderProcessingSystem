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

        private void manageItemsToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            FrmItemManagement itemForm = new FrmItemManagement();

            itemForm.MdiParent = this;
            itemForm.WindowState = FormWindowState.Maximized;

            itemForm.Show();
        }

        private void mnuCreateOrder_Click(object sender, EventArgs e)
        {
            FrmOrderManagement orderForm = new FrmOrderManagement();

            orderForm.MdiParent = this;
            orderForm.WindowState = FormWindowState.Maximized;

            orderForm.Show();
        }

        private void mnuViewOrder_Click(
            object sender, EventArgs e)
        {
            FrmViewOrders viewOrdersForm = new FrmViewOrders();

            viewOrdersForm.MdiParent = this;
            viewOrdersForm.WindowState = FormWindowState.Maximized;

            viewOrdersForm.Show();
        }

        private void mnuItemDetails_Click(object sender, EventArgs e)
        {
            FrmItemReport itemReportForm = new FrmItemReport();

            itemReportForm.MdiParent = this;
            itemReportForm.WindowState = FormWindowState.Maximized;

            itemReportForm.Show();
        }

        private void mnuOrderReport_Click(object sender, EventArgs e)
        {
            FrmOrderReport orderReportForm = new FrmOrderReport();

            orderReportForm.MdiParent = this;
            orderReportForm.WindowState = FormWindowState.Maximized;

            orderReportForm.Show();
        }

        private void mnuCustomerBill_Click(object sender, EventArgs e)
        {
            FrmCustomerBill customerBillForm = new FrmCustomerBill();

            customerBillForm.MdiParent = this;
            customerBillForm.WindowState = FormWindowState.Maximized;

            customerBillForm.Show();
        }
    }
}