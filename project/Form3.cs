using System;
using System.IO;
using System.Windows.Forms;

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

        string path = "mobiels.txt";

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "" || txtName.Text == "" || txtprice.Text == "" || txtBrand.Text == "")
            {
                MessageBox.Show("املى كل البيانات");
                return;
            }

            
            Mobile myMobile = new Mobile();
            myMobile.ID = txtId.Text;
            myMobile.Name = txtName.Text;
            myMobile.Brand = txtBrand.Text;
            myMobile.Price = txtprice.Text;
            myMobile.Condition = MobileCondition.New; 

            // الحفظ في الملف 
            StreamWriter writer = new StreamWriter(path, true);

            writer.WriteLine(myMobile.ID);
            writer.WriteLine(myMobile.Name);
            writer.WriteLine(myMobile.Brand);
            writer.WriteLine(myMobile.Price);
            writer.WriteLine("-----");

            writer.Close();

            MessageBox.Show("تم الحفظ");

            txtId.Clear();
            txtName.Clear();
            txtBrand.Clear();
            txtprice.Clear();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }
    }

    
   
    public enum MobileCondition
    {
        New,
        Used
    }

    
    
    public class Mobile
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public string Price { get; set; }
        public MobileCondition Condition { get; set; }
    }
}


