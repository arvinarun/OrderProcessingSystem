namespace OrderProcessingSystem.Forms
{
    partial class FrmCustomerBill
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlBillSearch = new System.Windows.Forms.Panel();
            this.btnViewBill = new System.Windows.Forms.Button();
            this.cmbOrder = new System.Windows.Forms.ComboBox();
            this.lblOrder = new System.Windows.Forms.Label();
            this.crvCustomerBill = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.pnlBillSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBillSearch
            // 
            this.pnlBillSearch.Controls.Add(this.btnViewBill);
            this.pnlBillSearch.Controls.Add(this.cmbOrder);
            this.pnlBillSearch.Controls.Add(this.lblOrder);
            this.pnlBillSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBillSearch.Location = new System.Drawing.Point(0, 0);
            this.pnlBillSearch.Name = "pnlBillSearch";
            this.pnlBillSearch.Size = new System.Drawing.Size(845, 76);
            this.pnlBillSearch.TabIndex = 0;
            // 
            // btnViewBill
            // 
            this.btnViewBill.Location = new System.Drawing.Point(408, 18);
            this.btnViewBill.Margin = new System.Windows.Forms.Padding(4);
            this.btnViewBill.Name = "btnViewBill";
            this.btnViewBill.Size = new System.Drawing.Size(95, 43);
            this.btnViewBill.TabIndex = 13;
            this.btnViewBill.Text = "View Bill";
            this.btnViewBill.UseVisualStyleBackColor = true;
            this.btnViewBill.Click += new System.EventHandler(this.btnViewBill_Click);
            // 
            // cmbOrder
            // 
            this.cmbOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrder.FormattingEnabled = true;
            this.cmbOrder.Location = new System.Drawing.Point(166, 25);
            this.cmbOrder.Name = "cmbOrder";
            this.cmbOrder.Size = new System.Drawing.Size(226, 24);
            this.cmbOrder.TabIndex = 1;
            // 
            // lblOrder
            // 
            this.lblOrder.AutoSize = true;
            this.lblOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblOrder.Location = new System.Drawing.Point(26, 24);
            this.lblOrder.Name = "lblOrder";
            this.lblOrder.Size = new System.Drawing.Size(122, 25);
            this.lblOrder.TabIndex = 0;
            this.lblOrder.Text = "Select Order";
            // 
            // crvCustomerBill
            // 
            this.crvCustomerBill.ActiveViewIndex = -1;
            this.crvCustomerBill.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crvCustomerBill.Cursor = System.Windows.Forms.Cursors.Default;
            this.crvCustomerBill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crvCustomerBill.Location = new System.Drawing.Point(0, 0);
            this.crvCustomerBill.Name = "crvCustomerBill";
            this.crvCustomerBill.Size = new System.Drawing.Size(845, 525);
            this.crvCustomerBill.TabIndex = 1;
            // 
            // FrmCustomerBill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(845, 525);
            this.Controls.Add(this.pnlBillSearch);
            this.Controls.Add(this.crvCustomerBill);
            this.Name = "FrmCustomerBill";
            this.Text = "Customer Bill";
            this.pnlBillSearch.ResumeLayout(false);
            this.pnlBillSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBillSearch;
        private System.Windows.Forms.ComboBox cmbOrder;
        private System.Windows.Forms.Label lblOrder;
        private System.Windows.Forms.Button btnViewBill;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crvCustomerBill;
    }
}