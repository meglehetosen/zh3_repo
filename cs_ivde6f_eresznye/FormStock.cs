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
    public partial class FormStock : Form
    {
        SeBikestoreContext context = new SeBikestoreContext();

        public FormStock()
        {
            InitializeComponent();
        }

        private void FormStock_Load(object sender, EventArgs e)
        {
            context.Stocks.Load();
            stockBindingSource.DataSource = context.Stocks.Local.ToBindingList();
            
            storeBindingSource.DataSource = context.Stores.ToList();
            productBindingSource.DataSource = context.Products.ToList();
        }
    }
}
