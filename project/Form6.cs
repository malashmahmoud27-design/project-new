using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

namespace project
{
    public partial class Form6 : Form
    {
        string path = "mobiels.txt";

        // Stack to store deleted mobiles
        MobileStack deletedMobiles = new MobileStack();

        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            DisplayMobiles();
        }

        // Read mobiles from file
        private List<Mobile> ReadMobiles()
        {
            List<Mobile> mobiles = new List<Mobile>();

            if (!File.Exists(path))
                return mobiles;

            using (StreamReader reader = new StreamReader(path))
            {
                while (!reader.EndOfStream)
                {
                    string id = reader.ReadLine();

                    if (id == null)
                        break;

                    string name = reader.ReadLine();
                    string brand = reader.ReadLine();
                    string price = reader.ReadLine();
                    reader.ReadLine(); // -----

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

        // Display all available mobiles
        private void DisplayMobiles()
        {
            List<Mobile> mobiles = ReadMobiles();

            string allData = "";

            foreach (Mobile mobile in mobiles)
            {
                allData += "ID: " + mobile.ID +
                           "\r\nName: " + mobile.Name +
                           "\r\nBrand: " + mobile.Brand +
                           "\r\nPrice: " + mobile.Price +
                           "\r\n-----------------\r\n";
            }

            txtView.Text = allData;
        }

        // Save mobiles to file
        private void SaveMobiles(List<Mobile> mobiles)
        {
            using (StreamWriter writer = new StreamWriter(path, false))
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

        // Delete Mobile
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string id = txtDeleteId.Text.Trim();

            if (id == "")
            {
                MessageBox.Show("Enter Mobile ID");
                return;
            }

            List<Mobile> mobiles = ReadMobiles();

            Mobile foundMobile = null;

            foreach (Mobile mobile in mobiles)
            {
                if (mobile.ID == id)
                {
                    foundMobile = mobile;
                    break;
                }
            }

            if (foundMobile == null)
            {
                MessageBox.Show("Mobile Not Found");
                return;
            }

            // Push deleted mobile into Stack
            deletedMobiles.Push(foundMobile);

            mobiles.Remove(foundMobile);

            SaveMobiles(mobiles);

            DisplayMobiles();

            txtDeleteId.Clear();

            MessageBox.Show("Mobile Deleted Successfully");
        }

        // Undo Delete
        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (deletedMobiles.IsEmpty())
            {
                MessageBox.Show("No Deleted Mobiles to Restore");
                return;
            }

            // Pop last deleted mobile from Stack
            Mobile mobile = deletedMobiles.Pop();

            List<Mobile> mobiles = ReadMobiles();

            mobiles.Add(mobile);

            SaveMobiles(mobiles);

            DisplayMobiles();

            MessageBox.Show("Mobile Restored Successfully");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}