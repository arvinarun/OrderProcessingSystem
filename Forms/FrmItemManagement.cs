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
            string itemCode = txtItemCode.Text.Trim();
            string itemName = txtItemName.Text.Trim();
            decimal unitPrice = nudUnitPrice.Value;

            if (itemCode == "" || itemName == "")
            {
                MessageBox.Show("Please enter the item code and item name.");
                return;
            }

            if (itemCode.Length > 20 || itemName.Length > 100)
            {
                MessageBox.Show(
                    "Item code must not exceed 20 characters, and item name must not exceed 100 characters.");
                return;
            }

            if (unitPrice <= 0 || unitPrice > 99999999.99m)
            {
                MessageBox.Show(
                    "Unit price must be greater than zero and no more than 99,999,999.99.");
                nudUnitPrice.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO dbo.Items
                                     (ItemCode, ItemName, UnitPrice)
                                     VALUES
                                     (@ItemCode, @ItemName, @UnitPrice)";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@ItemCode", SqlDbType.NVarChar, 20).Value = itemCode;

                        command.Parameters.Add(
                            "@ItemName", SqlDbType.NVarChar, 100).Value = itemName;

                        SqlParameter priceParameter =
                            command.Parameters.Add("@UnitPrice", SqlDbType.Decimal);

                        priceParameter.Precision = 10;
                        priceParameter.Scale = 2;
                        priceParameter.Value = unitPrice;

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "This item code already exists. Please use a different code.");
                    txtItemCode.Focus();
                }
                else
                {
                    MessageBox.Show(
                        "Unable to save the item. Check your database connection.");
                }

                return;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while saving the item.");
                return;
            }

            MessageBox.Show(
                "Item saved successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearFields();
            txtSearch.Clear();
            LoadItems();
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