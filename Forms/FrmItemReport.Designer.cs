namespace OrderProcessingSystem.Forms
{
    partial class FrmItemReport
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
            this.crvItems = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crvItems
            // 
            this.crvItems.ActiveViewIndex = -1;
            this.crvItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crvItems.Cursor = System.Windows.Forms.Cursors.Default;
            this.crvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crvItems.Location = new System.Drawing.Point(0, 0);
            this.crvItems.Name = "crvItems";
            this.crvItems.Size = new System.Drawing.Size(800, 450);
            this.crvItems.TabIndex = 0;
            // 
            // FrmItemReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crvItems);
            this.Name = "FrmItemReport";
            this.Text = "Item Details Report";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crvItems;
    }
}