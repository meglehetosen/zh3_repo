using cs_ivde6f_eresznye.Models;
using Microsoft.EntityFrameworkCore;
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
    public partial class BikeUserControl : UserControl
    {
        SeBikestoreContext context = new SeBikestoreContext();

        public BikeUserControl()
        {
            InitializeComponent();
        }

        private void BikeUserControl_Load(object sender, EventArgs e)
        {
            context.Products.Load();
            productBindingSource.DataSource = context.Products.Local.ToBindingList();
            categoryBindingSource.DataSource = context.Categories.ToList();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            productBindingSource.DataSource = context.Products
                .Where(p => p.ProductName.ToLower().Contains(textBox1.Text.ToLower()))
                .ToList();
        }

        private void Del_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete the selected bike?", "Delete Bike", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                var selectedProduct = (Product)dataGridView1.CurrentRow.DataBoundItem;
                context.Products.Remove(selectedProduct);
                context.SaveChanges();
                productBindingSource.DataSource = context.Products.ToList();

                MessageBox.Show("Bike deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
