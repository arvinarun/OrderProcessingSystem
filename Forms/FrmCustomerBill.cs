using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using OrderProcessingSystem.Data;
using OrderProcessingSystem.Reports;

namespace OrderProcessingSystem.Forms
{
    public partial class FrmCustomerBill : Form
    {
        private RptCustomerBill report;

        public FrmCustomerBill()
        {
            InitializeComponent();

            crvCustomerBill.ShowRefreshButton = false;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                DataTable orders = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"SELECT OrderId, CustomerName
                                     FROM dbo.Orders
                                     ORDER BY OrderId DESC";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(orders);
                    }
                }

                orders.Columns.Add("DisplayName", typeof(string));

                foreach (DataRow row in orders.Rows)
                {
                    int orderId = Convert.ToInt32(row["OrderId"]);

                    row["DisplayName"] =
                        "OR" + orderId.ToString("D3") +
                        " - " + row["CustomerName"].ToString();
                }

                cmbOrder.DisplayMember = "DisplayName";
                cmbOrder.ValueMember = "OrderId";
                cmbOrder.DataSource = orders;
                cmbOrder.SelectedIndex = -1;

                btnViewBill.Enabled = orders.Rows.Count > 0;

                if (orders.Rows.Count == 0)
                {
                    MessageBox.Show("No saved orders are available.");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                btnViewBill.Enabled = false;

                MessageBox.Show(
                    "Unable to load orders. Check your database connection.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnViewBill_Click(object sender, EventArgs e)
        {
            if (cmbOrder.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an order.");
                cmbOrder.Focus();
                return;
            }

            int orderId = Convert.ToInt32(cmbOrder.SelectedValue);

            try
            {
                ReleaseReport();

                DataTable billData = new DataTable("CustomerBill");

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT orders.OrderDate,
                               orders.CustomerName,
                               details.ItemCode,
                               items.ItemName,
                               details.UnitPrice,
                               details.Quantity,
                               details.LineTotal,
                               orders.TotalAmount
                        FROM dbo.Orders AS orders
                        INNER JOIN dbo.OrderDetails AS details
                            ON orders.OrderId = details.OrderId
                        INNER JOIN dbo.Items AS items
                            ON details.ItemCode = items.ItemCode
                        WHERE orders.OrderId = @OrderId
                        ORDER BY details.OrderDetailId";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@OrderId", SqlDbType.Int).Value = orderId;

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(billData);
                        }
                    }
                }

                if (billData.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No item details were found for this order.");
                    return;
                }

                billData.Columns.Add("OrderCode", typeof(string));

                foreach (DataRow row in billData.Rows)
                {
                    row["OrderCode"] = "OR" + orderId.ToString("D3");
                }

                billData.Columns["OrderCode"].SetOrdinal(0);

                report = new RptCustomerBill();
                report.SetDataSource(billData);

                crvCustomerBill.ReportSource = report;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    "Unable to load the customer bill. Check the Visual Studio Output window for details.",
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ReleaseReport()
        {
            crvCustomerBill.ReportSource = null;

            if (report != null)
            {
                report.Close();
                report.Dispose();
                report = null;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ReleaseReport();
            base.OnFormClosed(e);
        }
    }
}