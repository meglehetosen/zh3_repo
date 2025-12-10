using cs_ivde6f_eresznye.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cs_ivde6f_eresznye
{
    public partial class FormAdd : Form
    {

        SeBikestoreContext context = new SeBikestoreContext();
        public FormAdd()
        {
            InitializeComponent();
        }

        private void FormAdd_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Brand name cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            context.Brands.Add(new Models.Brand
            {
                BrandName = textBox1.Text,
                Products = new List<Models.Product>()
            });

            context.SaveChanges();

            MessageBox.Show("Brand added successfully.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
