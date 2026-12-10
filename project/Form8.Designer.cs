namespace project
{
    partial class Form8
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
            this.txtSaleId = new System.Windows.Forms.TextBox();
            this.btnRefreshSales = new System.Windows.Forms.Button();
            this.btnRecordSale = new System.Windows.Forms.Button();
            this.lstSales = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // txtSaleId
            // 
            this.txtSaleId.Location = new System.Drawing.Point(300, 67);
            this.txtSaleId.Name = "txtSaleId";
            this.txtSaleId.Size = new System.Drawing.Size(157, 22);
            this.txtSaleId.TabIndex = 0;
            // 
            // btnRefreshSales
            // 
            this.btnRefreshSales.Location = new System.Drawing.Point(208, 137);
            this.btnRefreshSales.Name = "btnRefreshSales";
            this.btnRefreshSales.Size = new System.Drawing.Size(145, 36);
            this.btnRefreshSales.TabIndex = 1;
            this.btnRefreshSales.Text = "Refresh Sales";
            this.btnRefreshSales.UseVisualStyleBackColor = true;
            // 
            // btnRecordSale
            // 
            this.btnRecordSale.Location = new System.Drawing.Point(389, 136);
            this.btnRecordSale.Name = "btnRecordSale";
            this.btnRecordSale.Size = new System.Drawing.Size(147, 37);
            this.btnRecordSale.TabIndex = 2;
            this.btnRecordSale.Text = "Record Sale";
            this.btnRecordSale.UseVisualStyleBackColor = true;
            // 
            // lstSales
            // 
            this.lstSales.FormattingEnabled = true;
            this.lstSales.ItemHeight = 16;
            this.lstSales.Location = new System.Drawing.Point(241, 233);
            this.lstSales.Name = "lstSales";
            this.lstSales.Size = new System.Drawing.Size(276, 84);
            this.lstSales.TabIndex = 3;
            // 
            // Form8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lstSales);
            this.Controls.Add(this.btnRecordSale);
            this.Controls.Add(this.btnRefreshSales);
            this.Controls.Add(this.txtSaleId);
            this.Name = "Form8";
            this.Text = "Form8";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSaleId;
        private System.Windows.Forms.Button btnRefreshSales;
        private System.Windows.Forms.Button btnRecordSale;
        private System.Windows.Forms.ListBox lstSales;
    }
}