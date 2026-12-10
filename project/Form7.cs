using System;
using System.Windows.Forms;

namespace project
{
    public partial class Form7 : Form
    {
        MaintenanceQueue maintenanceQueue = new MaintenanceQueue();

        public Form7()
        {
            InitializeComponent();

            btnAddRequest.Click += btnAddRequest_Click;
            btnCompleteRequest.Click += btnCompleteRequest_Click;
        }

        private void Form7_Load(object sender, EventArgs e)
        {
        }

        // Add Maintenance Request
        private void btnAddRequest_Click(object sender, EventArgs e)
        {
            if (txtCustomer.Text.Trim() == "" ||
                txtMobileId.Text.Trim() == "" ||
                txtProblem.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            string request =
                "Customer: " + txtCustomer.Text +
                " | Mobile ID: " + txtMobileId.Text +
                " | Problem: " + txtProblem.Text;

            // Enqueue operation
            maintenanceQueue.Enqueue(request);

            lstRequests.Items.Add(request);

            MessageBox.Show("Request Added Successfully");

            txtCustomer.Clear();
            txtMobileId.Clear();
            txtProblem.Clear();
        }

        // Complete Maintenance Request
        private void btnCompleteRequest_Click(object sender, EventArgs e)
        {
            if (maintenanceQueue.IsEmpty())
            {
                MessageBox.Show("No Maintenance Requests");
                return;
            }

            // Dequeue operation (FIFO)
            string completedRequest = maintenanceQueue.Dequeue();

            lstRequests.Items.RemoveAt(0);

            MessageBox.Show(
                "Maintenance Completed:\n" + completedRequest);
        }

        // TextBox event
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }
    }
}