using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using OrderProcessingSystem.Data;

namespace OrderProcessingSystem.Forms
{
    public partial class FrmViewOrders : Form
    {
        private bool isLoadingOrders;

        public FrmViewOrders()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadOrders();
        }

        private void LoadOrders()
        {
            isLoadingOrders = true;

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

                AddOrderCodes(orders);

                dgvOrders.DataSource = orders;

                dgvOrders.Columns["OrderId"].Visible = false;

                dgvOrders.Columns["OrderCode"].HeaderText = "Order Code";
                dgvOrders.Columns["OrderCode"].DisplayIndex = 0;

                dgvOrders.Columns["OrderDate"].HeaderText = "Order Date";
                dgvOrders.Columns["OrderDate"].DisplayIndex = 1;
                dgvOrders.Columns["OrderDate"].DefaultCellStyle.Format =
                    "dd MMM yyyy";

                dgvOrders.Columns["CustomerName"].HeaderText = "Customer";
                dgvOrders.Columns["CustomerName"].DisplayIndex = 2;

                dgvOrders.Columns["TotalAmount"].HeaderText = "Total Amount";
                dgvOrders.Columns["TotalAmount"].DisplayIndex = 3;
                dgvOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "N2";
                dgvOrders.Columns["TotalAmount"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvOrders.ClearSelection();
                dgvOrders.CurrentCell = null;

                dgvOrderDetails.DataSource = null;
                lblOrderDetails.Text = "Order Details — select one or more orders";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    "Unable to load orders. Check your database connection.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingOrders = false;
            }
        }

        private void AddOrderCodes(DataTable table)
        {
            table.Columns.Add("OrderCode", typeof(string));

            foreach (DataRow row in table.Rows)
            {
                int orderId = Convert.ToInt32(row["OrderId"]);
                row["OrderCode"] = "OR" + orderId.ToString("D3");
            }
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoadingOrders)
            {
                return;
            }

            LoadSelectedOrderDetails();
        }

        private void LoadSelectedOrderDetails()
        {
            List<int> selectedOrderIds = new List<int>();

            foreach (DataGridViewRow gridRow in dgvOrders.SelectedRows)
            {
                DataRowView selectedOrder = gridRow.DataBoundItem as DataRowView;

                if (selectedOrder != null)
                {
                    selectedOrderIds.Add(
                        Convert.ToInt32(selectedOrder["OrderId"]));
                }
            }

            // Clear previous results before loading a different selection.
            dgvOrderDetails.DataSource = null;

            if (selectedOrderIds.Count == 0)
            {
                lblOrderDetails.Text =
                    "Order Details — select one or more orders";
                return;
            }

            try
            {
                DataTable details = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    using (SqlCommand command = new SqlCommand())
                    {
                        command.Connection = connection;

                        List<string> parameterNames = new List<string>();

                        for (int i = 0; i < selectedOrderIds.Count; i++)
                        {
                            string parameterName = "@OrderId" + i;

                            parameterNames.Add(parameterName);

                            command.Parameters.Add(
                                parameterName, SqlDbType.Int).Value =
                                selectedOrderIds[i];
                        }

                        command.CommandText = @"
                            SELECT details.OrderId,
                                   details.ItemCode,
                                   items.ItemName,
                                   details.UnitPrice,
                                   details.Quantity,
                                   details.LineTotal
                            FROM dbo.OrderDetails AS details
                            INNER JOIN dbo.Items AS items
                                ON details.ItemCode = items.ItemCode
                            WHERE details.OrderId IN (" +
                                string.Join(", ", parameterNames) + @")
                            ORDER BY details.OrderId DESC,
                                     details.OrderDetailId";

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(details);
                        }
                    }
                }

                AddOrderCodes(details);

                dgvOrderDetails.DataSource = details;

                dgvOrderDetails.Columns["OrderId"].Visible = false;

                dgvOrderDetails.Columns["OrderCode"].HeaderText = "Order Code";
                dgvOrderDetails.Columns["OrderCode"].DisplayIndex = 0;

                dgvOrderDetails.Columns["ItemCode"].HeaderText = "Item Code";
                dgvOrderDetails.Columns["ItemCode"].DisplayIndex = 1;

                dgvOrderDetails.Columns["ItemName"].HeaderText = "Item Name";
                dgvOrderDetails.Columns["ItemName"].DisplayIndex = 2;

                dgvOrderDetails.Columns["UnitPrice"].HeaderText = "Unit Price";
                dgvOrderDetails.Columns["UnitPrice"].DisplayIndex = 3;
                dgvOrderDetails.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
                dgvOrderDetails.Columns["UnitPrice"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvOrderDetails.Columns["Quantity"].HeaderText = "Quantity";
                dgvOrderDetails.Columns["Quantity"].DisplayIndex = 4;

                dgvOrderDetails.Columns["LineTotal"].HeaderText = "Line Total";
                dgvOrderDetails.Columns["LineTotal"].DisplayIndex = 5;
                dgvOrderDetails.Columns["LineTotal"].DefaultCellStyle.Format = "N2";
                dgvOrderDetails.Columns["LineTotal"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                lblOrderDetails.Text =
                    "Order Details — selected orders: " + selectedOrderIds.Count;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());

                lblOrderDetails.Text = "Order Details — unable to load";

                MessageBox.Show(
                    "Unable to load the selected order details.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}