using System;
using System.IO;
using System.Windows.Forms;

namespace project
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        string path = "mobiels.txt";

        private void Form6_Load(object sender, EventArgs e)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show("No Data");
                return;
            }

            // ====== 3. Array of Object ======
            
            Mobile[] mobilesList = new Mobile[100];
            int count = 0; 

            StreamReader reader = new StreamReader(path);
            string allData = "";

            while (!reader.EndOfStream && count < 100)
            {
                
                string id = reader.ReadLine();
                string name = reader.ReadLine();
                string brand = reader.ReadLine();
                string price = reader.ReadLine();
                reader.ReadLine(); // -----

                // تخزين البيانات جوه (Array of Object)
                mobilesList[count] = new Mobile();
                mobilesList[count].ID = id;
                mobilesList[count].Name = name;
                mobilesList[count].Brand = brand;
                mobilesList[count].Price = price;

                
                allData += "ID: " + mobilesList[count].ID +
                           "\r\nName: " + mobilesList[count].Name +
                           "\r\nBrand: " + mobilesList[count].Brand +
                           "\r\nPrice: " + mobilesList[count].Price +
                           "\r\n-----------------\r\n";

                count++; // نزود العداد
            }

            reader.Close();

            txtView.Text = allData;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
