namespace OrderProcessingSystem.Forms
{
    partial class FrmOrderReport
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
            this.crvOrders = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crvOrders
            // 
            this.crvOrders.ActiveViewIndex = -1;
            this.crvOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crvOrders.Cursor = System.Windows.Forms.Cursors.Default;
            this.crvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crvOrders.Location = new System.Drawing.Point(0, 0);
            this.crvOrders.Name = "crvOrders";
            this.crvOrders.Size = new System.Drawing.Size(800, 450);
            this.crvOrders.TabIndex = 0;
            // 
            // FrmOrderReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crvOrders);
            this.Name = "FrmOrderReport";
            this.Text = "Order Information Report";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crvOrders;
    }
}