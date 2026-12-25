using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OrderProcessingSystem.Data;

namespace OrderProcessingSystem.Forms
{
    public partial class FrmItemManagement : Form
    {
        public FrmItemManagement()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadItems();
        }

        private void LoadItems()
        {
            string searchText = txtSearch.Text.Trim();

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"SELECT ItemCode, ItemName, UnitPrice
                                     FROM dbo.Items
                                     WHERE @SearchText = N''
                                        OR CHARINDEX(@SearchText, ItemCode) > 0
                                        OR CHARINDEX(@SearchText, ItemName) > 0
                                     ORDER BY ItemCode";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@SearchText", SqlDbType.NVarChar, -1).Value = searchText;

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            DataTable items = new DataTable();
                            adapter.Fill(items);

                            dgvItems.DataSource = items;
                        }
                    }
                }

                dgvItems.Columns["ItemCode"].HeaderText = "Item Code";
                dgvItems.Columns["ItemName"].HeaderText = "Item Name";
                dgvItems.Columns["UnitPrice"].HeaderText = "Unit Price";

                dgvItems.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
                dgvItems.Columns["UnitPrice"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to load items. Check your database connection.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string itemName = txtItemName.Text.Trim();
            decimal unitPrice = nudUnitPrice.Value;

            if (itemName == "" || itemName.Length > 100)
            {
                MessageBox.Show("Please enter an item name of 1 to 100 characters.");
                txtItemName.Focus();
                return;
            }

            if (unitPrice <= 0 || unitPrice > 99999999.99m)
            {
                MessageBox.Show(
                    "Unit price must be greater than zero and no more than 99,999,999.99.");
                nudUnitPrice.Focus();
                return;
            }

            string itemCode;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO dbo.Items (ItemName, UnitPrice)
                             OUTPUT INSERTED.ItemCode
                             VALUES (@ItemName, @UnitPrice)";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@ItemName", SqlDbType.NVarChar, 100).Value = itemName;

                        SqlParameter priceParameter =
                            command.Parameters.Add("@UnitPrice", SqlDbType.Decimal);

                        priceParameter.Precision = 10;
                        priceParameter.Scale = 2;
                        priceParameter.Value = unitPrice;

                        itemCode = Convert.ToString(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to save the item. Check your database connection.");
                return;
            }

            ClearFields();
            txtItemCode.Text = itemCode;
            txtSearch.Clear();
            LoadItems();

            MessageBox.Show(
                "Item saved successfully!\nItem Code: " + itemCode,
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtItemCode.Clear();
            txtItemName.Clear();
            nudUnitPrice.Value = 0;
            txtItemCode.Focus();
        }
    }
}