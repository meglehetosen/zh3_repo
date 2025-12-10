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
    public partial class CustomerUserControl : UserControl
    {
        SeBikestoreContext context = new SeBikestoreContext();

        public CustomerUserControl()
        {
            InitializeComponent();
        }

        private void CustomerUserControl_Load(object sender, EventArgs e)
        {
            context.Customers.Load();
            customerBindingSource.DataSource = context.Customers.Local.ToBindingList();
        }
    }
}
