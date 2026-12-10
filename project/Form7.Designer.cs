namespace project
{
    partial class Form7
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
            this.txtMobileId = new System.Windows.Forms.TextBox();
            this.txtProblem = new System.Windows.Forms.TextBox();
            this.txtCustomer = new System.Windows.Forms.TextBox();
            this.btnCompleteRequest = new System.Windows.Forms.Button();
            this.btnAddRequest = new System.Windows.Forms.Button();
            this.lstRequests = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // txtMobileId
            // 
            this.txtMobileId.Location = new System.Drawing.Point(305, 96);
            this.txtMobileId.Name = "txtMobileId";
            this.txtMobileId.Size = new System.Drawing.Size(182, 22);
            this.txtMobileId.TabIndex = 0;
            this.txtMobileId.Text = "Enter mobile ID";
            // 
            // txtProblem
            // 
            this.txtProblem.Location = new System.Drawing.Point(305, 150);
            this.txtProblem.Name = "txtProblem";
            this.txtProblem.Size = new System.Drawing.Size(182, 22);
            this.txtProblem.TabIndex = 1;
            this.txtProblem.Text = "Describe the problem";
            // 
            // txtCustomer
            // 
            this.txtCustomer.Location = new System.Drawing.Point(305, 36);
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.Size = new System.Drawing.Size(182, 22);
            this.txtCustomer.TabIndex = 2;
            this.txtCustomer.Text = "Enter customer name";
            this.txtCustomer.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // btnCompleteRequest
            // 
            this.btnCompleteRequest.Location = new System.Drawing.Point(412, 206);
            this.btnCompleteRequest.Name = "btnCompleteRequest";
            this.btnCompleteRequest.Size = new System.Drawing.Size(133, 23);
            this.btnCompleteRequest.TabIndex = 3;
            this.btnCompleteRequest.Text = "Add Request";
            this.btnCompleteRequest.UseVisualStyleBackColor = true;
            // 
            // btnAddRequest
            // 
            this.btnAddRequest.Location = new System.Drawing.Point(236, 206);
            this.btnAddRequest.Name = "btnAddRequest";
            this.btnAddRequest.Size = new System.Drawing.Size(139, 23);
            this.btnAddRequest.TabIndex = 4;
            this.btnAddRequest.Text = "Complete Request ";
            this.btnAddRequest.UseVisualStyleBackColor = true;
            // 
            // lstRequests
            // 
            this.lstRequests.FormattingEnabled = true;
            this.lstRequests.ItemHeight = 16;
            this.lstRequests.Location = new System.Drawing.Point(178, 277);
            this.lstRequests.Name = "lstRequests";
            this.lstRequests.Size = new System.Drawing.Size(452, 84);
            this.lstRequests.TabIndex = 5;
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lstRequests);
            this.Controls.Add(this.btnAddRequest);
            this.Controls.Add(this.btnCompleteRequest);
            this.Controls.Add(this.txtCustomer);
            this.Controls.Add(this.txtProblem);
            this.Controls.Add(this.txtMobileId);
            this.Name = "Form7";
            this.Text = "Form7";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMobileId;
        private System.Windows.Forms.TextBox txtProblem;
        private System.Windows.Forms.TextBox txtCustomer;
        private System.Windows.Forms.Button btnCompleteRequest;
        private System.Windows.Forms.Button btnAddRequest;
        private System.Windows.Forms.ListBox lstRequests;
    }
}