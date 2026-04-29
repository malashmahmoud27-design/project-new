using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace project
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            string id = textBoxID.Text;
            string name = textBoxName.Text;
            string brand = textBoxBrand.Text;
            string price = textBoxprice.Text;

            if (id == "" || name == "" || brand == "" || price == "")
            {
                MessageBox.Show("من فضلك املى كل البيانات");
                return;
            }

            string data = id + "," + name + "," + brand + "," + price;

            System.IO.File.AppendAllText("mobiles.txt", data + Environment.NewLine);

            MessageBox.Show("تم الحفظ ✅");

            textBoxID.Clear();
            textBoxName.Clear();
            textBoxBrand.Clear();
            textBoxprice.Clear();
        }
    }
}
