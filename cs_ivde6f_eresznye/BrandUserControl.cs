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
    public partial class BrandUserControl : UserControl
    {
        SeBikestoreContext context = new SeBikestoreContext();
        public BrandUserControl()
        {
            InitializeComponent();
        }

        private void BrandUserControl_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = context.Brands.Select(b => new
            {
                b.BrandName
            }).ToList();
        }
    }
}
