using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using OrderProcessingSystem.Data;
using OrderProcessingSystem.Reports;

namespace OrderProcessingSystem.Forms
{
    public partial class FrmItemReport : Form
    {
        private RptItemDetails report;

        public FrmItemReport()
        {
            InitializeComponent();

            crvItems.ShowRefreshButton = false;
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
                DataTable items = new DataTable("Items");

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"SELECT ItemCode, ItemName, UnitPrice
                                     FROM dbo.Items
                                     ORDER BY ItemCode";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(items);
                    }
                }

                report = new RptItemDetails();
                report.SetDataSource(items);

                crvItems.ReportSource = report;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    "Unable to load the item report. Check the Visual Studio Output window for details.",
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            crvItems.ReportSource = null;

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