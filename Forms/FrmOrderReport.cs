using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using OrderProcessingSystem.Data;
using OrderProcessingSystem.Reports;

namespace OrderProcessingSystem.Forms
{
    public partial class FrmOrderReport : Form
    {
        private RptOrderInformation report;

        public FrmOrderReport()
        {
            InitializeComponent();

            crvOrders.ShowRefreshButton = false;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                DataTable orders = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"SELECT OrderId, OrderDate,
                                            CustomerName, TotalAmount
                                     FROM dbo.Orders
                                     ORDER BY OrderId DESC";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(orders);
                    }
                }

                DataTable reportData = new DataTable("Orders");

                reportData.Columns.Add("OrderCode", typeof(string));
                reportData.Columns.Add("OrderDate", typeof(DateTime));
                reportData.Columns.Add("CustomerName", typeof(string));
                reportData.Columns.Add("TotalAmount", typeof(decimal));

                foreach (DataRow row in orders.Rows)
                {
                    int orderId = Convert.ToInt32(row["OrderId"]);

                    reportData.Rows.Add(
                        "OR" + orderId.ToString("D3"),
                        row["OrderDate"],
                        row["CustomerName"],
                        row["TotalAmount"]);
                }

                report = new RptOrderInformation();
                report.SetDataSource(reportData);

                crvOrders.ReportSource = report;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    "Unable to load the order report. Check the Visual Studio Output window for details.",
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            crvOrders.ReportSource = null;

            if (report != null)
            {
                report.Close();
                report.Dispose();
                report = null;
            }

            base.OnFormClosed(e);
        }
    }
}