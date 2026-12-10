using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

namespace project
{
    public partial class Form8 : Form
    {
        string mobilePath = "mobiels.txt";
        string salesPath = "sales.txt";

        SalesLinkedList salesList = new SalesLinkedList();

        public Form8()
        {
            InitializeComponent();

            btnRecordSale.Click += btnRecordSale_Click;
            btnRefreshSales.Click += btnRefreshSales_Click;

            LoadSales();
            DisplaySales();
        }

        // Read available mobiles
        private List<Mobile> ReadMobiles()
        {
            List<Mobile> mobiles = new List<Mobile>();

            if (!File.Exists(mobilePath))
                return mobiles;

            using (StreamReader reader = new StreamReader(mobilePath))
            {
                while (!reader.EndOfStream)
                {
                    string id = reader.ReadLine();

                    if (id == null)
                        break;

                    string name = reader.ReadLine();
                    string brand = reader.ReadLine();
                    string price = reader.ReadLine();
                    reader.ReadLine();

                    if (name == null || brand == null || price == null)
                        break;

                    Mobile mobile = new Mobile();

                    mobile.ID = id;
                    mobile.Name = name;
                    mobile.Brand = brand;
                    mobile.Price = price;

                    mobiles.Add(mobile);
                }
            }

            return mobiles;
        }

        // Save available mobiles
        private void SaveMobiles(List<Mobile> mobiles)
        {
            using (StreamWriter writer = new StreamWriter(mobilePath, false))
            {
                foreach (Mobile mobile in mobiles)
                {
                    writer.WriteLine(mobile.ID);
                    writer.WriteLine(mobile.Name);
                    writer.WriteLine(mobile.Brand);
                    writer.WriteLine(mobile.Price);
                    writer.WriteLine("-----");
                }
            }
        }

        // Load previous sales from file into Linked List
        private void LoadSales()
        {
            if (!File.Exists(salesPath))
                return;

            using (StreamReader reader = new StreamReader(salesPath))
            {
                while (!reader.EndOfStream)
                {
                    string id = reader.ReadLine();

                    if (id == null)
                        break;

                    string name = reader.ReadLine();
                    string brand = reader.ReadLine();
                    string price = reader.ReadLine();
                    string dateText = reader.ReadLine();
                    reader.ReadLine();

                    if (name == null || brand == null ||
                        price == null || dateText == null)
                        break;

                    DateTime saleDate;

                    if (!DateTime.TryParse(dateText, out saleDate))
                        saleDate = DateTime.Now;

                    Mobile mobile = new Mobile();

                    mobile.ID = id;
                    mobile.Name = name;
                    mobile.Brand = brand;
                    mobile.Price = price;

                    salesList.Add(mobile, saleDate);
                }
            }
        }

        // Display sales
        private void DisplaySales()
        {
            lstSales.Items.Clear();

            string data = salesList.DisplayAll();

            string[] lines = data.Split(
                new string[] { Environment.NewLine },
                StringSplitOptions.RemoveEmptyEntries
            );

            foreach (string line in lines)
            {
                lstSales.Items.Add(line);
            }
        }

        // Record Sale
        private void btnRecordSale_Click(object sender, EventArgs e)
        {
            string id = txtSaleId.Text.Trim();

            if (id == "")
            {
                MessageBox.Show("Enter Mobile ID");
                return;
            }

            // Prevent selling the same mobile twice
            if (salesList.Search(id) != null)
            {
                MessageBox.Show("This mobile was already sold");
                return;
            }

            List<Mobile> mobiles = ReadMobiles();

            Mobile soldMobile = null;

            foreach (Mobile mobile in mobiles)
            {
                if (mobile.ID == id)
                {
                    soldMobile = mobile;
                    break;
                }
            }

            if (soldMobile == null)
            {
                MessageBox.Show("Mobile Not Found in Stock");
                return;
            }

            DateTime saleDate = DateTime.Now;

            try
            {
                // Remove mobile from available stock
                mobiles.Remove(soldMobile);
                SaveMobiles(mobiles);

                // Save sale permanently
                using (StreamWriter writer = new StreamWriter(salesPath, true))
                {
                    writer.WriteLine(soldMobile.ID);
                    writer.WriteLine(soldMobile.Name);
                    writer.WriteLine(soldMobile.Brand);
                    writer.WriteLine(soldMobile.Price);
                    writer.WriteLine(saleDate.ToString("o"));
                    writer.WriteLine("-----");
                }

                // Add sale to Linked List
                salesList.Add(soldMobile, saleDate);

                DisplaySales();

                txtSaleId.Clear();

                MessageBox.Show("Sale Recorded Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Refresh sales list
        private void btnRefreshSales_Click(object sender, EventArgs e)
        {
            DisplaySales();
        }
    }
}