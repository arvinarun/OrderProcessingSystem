using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using OrderProcessingSystem.Data;

namespace OrderProcessingSystem.Forms
{
    public partial class FrmOrderManagement : Form
    {
        private readonly DataTable orderDetails = new DataTable();

        public FrmOrderManagement()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            dtpOrderDate.Value = DateTime.Today;
            txtOrderId.Clear();

            ConfigureOrderGrid();
            LoadItems();
            UpdateTotal();
            SetOrderSaved(false);
        }

        private void ConfigureOrderGrid()
        {
            orderDetails.Columns.Add("ItemCode", typeof(string));
            orderDetails.Columns.Add("ItemName", typeof(string));
            orderDetails.Columns.Add("UnitPrice", typeof(decimal));
            orderDetails.Columns.Add("Quantity", typeof(int));

            orderDetails.Columns.Add(
                "LineTotal",
                typeof(decimal),
                "UnitPrice * Quantity");

            orderDetails.PrimaryKey = new DataColumn[]
            {
                orderDetails.Columns["ItemCode"]
            };

            dgvOrderDetails.DataSource = orderDetails;

            dgvOrderDetails.Columns["ItemCode"].HeaderText = "Item Code";
            dgvOrderDetails.Columns["ItemName"].HeaderText = "Item Name";
            dgvOrderDetails.Columns["UnitPrice"].HeaderText = "Unit Price";
            dgvOrderDetails.Columns["Quantity"].HeaderText = "Quantity";
            dgvOrderDetails.Columns["LineTotal"].HeaderText = "Line Total";

            dgvOrderDetails.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
            dgvOrderDetails.Columns["LineTotal"].DefaultCellStyle.Format = "N2";

            dgvOrderDetails.Columns["UnitPrice"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgvOrderDetails.Columns["LineTotal"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        private void LoadItems()
        {
            try
            {
                DataTable items = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"SELECT ItemCode, ItemName, UnitPrice
                                     FROM dbo.Items
                                     ORDER BY ItemName, ItemCode";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(items);
                    }
                }

                cmbItem.DisplayMember = "ItemName";
                cmbItem.ValueMember = "ItemCode";
                cmbItem.DataSource = items;
                cmbItem.SelectedIndex = -1;

                txtUnitPrice.Clear();

                if (items.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No items are available. Add items through Item Management first.");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    "Unable to load items. Check your database connection.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView selectedItem = cmbItem.SelectedItem as DataRowView;

            if (selectedItem == null)
            {
                txtUnitPrice.Clear();
                return;
            }

            decimal unitPrice = Convert.ToDecimal(selectedItem["UnitPrice"]);
            txtUnitPrice.Text = unitPrice.ToString("N2");
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            DataRowView selectedItem = cmbItem.SelectedItem as DataRowView;

            if (selectedItem == null)
            {
                MessageBox.Show("Please select an item.");
                cmbItem.Focus();
                return;
            }

            int quantity = Convert.ToInt32(nudQuantity.Value);

            if (quantity < 1 || quantity > 1000)
            {
                MessageBox.Show("Quantity must be between 1 and 1000.");
                return;
            }

            string itemCode = selectedItem["ItemCode"].ToString();
            string itemName = selectedItem["ItemName"].ToString();
            decimal unitPrice = Convert.ToDecimal(selectedItem["UnitPrice"]);

            DataRow existingRow = orderDetails.Rows.Find(itemCode);

            if (existingRow != null)
            {
                int combinedQuantity =
                    Convert.ToInt32(existingRow["Quantity"]) + quantity;

                if (combinedQuantity > 1000)
                {
                    MessageBox.Show(
                        "The total quantity for one item cannot exceed 1000.");
                    return;
                }

                existingRow["Quantity"] = combinedQuantity;
            }
            else
            {
                DataRow newRow = orderDetails.NewRow();

                newRow["ItemCode"] = itemCode;
                newRow["ItemName"] = itemName;
                newRow["UnitPrice"] = unitPrice;
                newRow["Quantity"] = quantity;

                orderDetails.Rows.Add(newRow);
            }

            UpdateTotal();

            cmbItem.SelectedIndex = -1;
            txtUnitPrice.Clear();
            nudQuantity.Value = 1;
            cmbItem.Focus();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvOrderDetails.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order line to remove.");
                return;
            }

            DataRowView selectedRow =
                dgvOrderDetails.SelectedRows[0].DataBoundItem as DataRowView;

            if (selectedRow != null)
            {
                orderDetails.Rows.Remove(selectedRow.Row);
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            decimal totalAmount = 0;

            foreach (DataRow row in orderDetails.Rows)
            {
                totalAmount += Convert.ToDecimal(row["LineTotal"]);
            }

            txtTotalAmount.Text = totalAmount.ToString("N2");
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (txtOrderId.Text != "")
            {
                MessageBox.Show(
                    "This order is already saved. Click Clear to start another.");
                return;
            }

            string customerName = txtCustomerName.Text.Trim();

            if (customerName == "" || customerName.Length > 100)
            {
                MessageBox.Show(
                    "Please enter a customer name of 1 to 100 characters.");
                txtCustomerName.Focus();
                return;
            }

            if (orderDetails.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one item.");
                return;
            }

            decimal totalAmount = 0;

            foreach (DataRow row in orderDetails.Rows)
            {
                totalAmount += Convert.ToDecimal(row["LineTotal"]);
            }

            if (totalAmount > 9999999999.99m)
            {
                MessageBox.Show("The order total exceeds the database limit.");
                return;
            }

            int orderId;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction())
                    {
                        string orderQuery = @"INSERT INTO dbo.Orders
                                              (OrderDate, CustomerName, TotalAmount)
                                              OUTPUT INSERTED.OrderId
                                              VALUES
                                              (@OrderDate, @CustomerName, @TotalAmount)";

                        using (SqlCommand command =
                            new SqlCommand(orderQuery, connection, transaction))
                        {
                            command.Parameters.Add(
                                "@OrderDate", SqlDbType.DateTime2).Value =
                                dtpOrderDate.Value.Date;

                            command.Parameters.Add(
                                "@CustomerName", SqlDbType.NVarChar, 100).Value =
                                customerName;

                            SqlParameter totalParameter =
                                command.Parameters.Add(
                                    "@TotalAmount", SqlDbType.Decimal);

                            totalParameter.Precision = 12;
                            totalParameter.Scale = 2;
                            totalParameter.Value = totalAmount;

                            orderId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        string detailQuery = @"INSERT INTO dbo.OrderDetails
                                               (OrderId, ItemCode, UnitPrice, Quantity)
                                               VALUES
                                               (@OrderId, @ItemCode, @UnitPrice, @Quantity)";

                        using (SqlCommand command =
                            new SqlCommand(detailQuery, connection, transaction))
                        {
                            command.Parameters.Add(
                                "@OrderId", SqlDbType.Int).Value = orderId;

                            command.Parameters.Add(
                                "@ItemCode", SqlDbType.NVarChar, 20);

                            SqlParameter priceParameter =
                                command.Parameters.Add(
                                    "@UnitPrice", SqlDbType.Decimal);

                            priceParameter.Precision = 10;
                            priceParameter.Scale = 2;

                            command.Parameters.Add("@Quantity", SqlDbType.Int);

                            foreach (DataRow row in orderDetails.Rows)
                            {
                                command.Parameters["@ItemCode"].Value =
                                    row["ItemCode"];

                                command.Parameters["@UnitPrice"].Value =
                                    row["UnitPrice"];

                                command.Parameters["@Quantity"].Value =
                                    row["Quantity"];

                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    "Unable to save the order. Check the Visual Studio Output window for details.",
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            txtOrderId.Text = "OR" + orderId.ToString("D3");
            txtTotalAmount.Text = totalAmount.ToString("N2");

            SetOrderSaved(true);

            MessageBox.Show(
                "Order saved successfully!\nOrder Code: " + txtOrderId.Text,
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void SetOrderSaved(bool isSaved)
        {
            txtCustomerName.ReadOnly = isSaved;
            dtpOrderDate.Enabled = !isSaved;
            cmbItem.Enabled = !isSaved;
            nudQuantity.Enabled = !isSaved;

            btnAddItem.Enabled = !isSaved;
            btnRemoveItem.Enabled = !isSaved;
            btnSaveOrder.Enabled = !isSaved;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Reset the form to start another order? Unsaved details will be discarded.",
                "Clear Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            orderDetails.Rows.Clear();
            txtOrderId.Clear();
            txtCustomerName.Clear();
            dtpOrderDate.Value = DateTime.Today;
            cmbItem.SelectedIndex = -1;
            txtUnitPrice.Clear();
            nudQuantity.Value = 1;

            UpdateTotal();
            SetOrderSaved(false);
            txtCustomerName.Focus();
        }
    }
}