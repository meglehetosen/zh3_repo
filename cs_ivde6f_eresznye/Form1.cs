using cs_ivde6f_eresznye.Models;

namespace cs_ivde6f_eresznye
{
    public partial class Form1 : Form
    {
        SeBikestoreContext context = new SeBikestoreContext();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            var close = MessageBox.Show("Biztos be akarod zárni?", "Kilépés", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (close == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void buttonBike_Click(object sender, EventArgs e)
        {
            var uc = new BikeUserControl();
            uc.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(uc);


        }

        private void buttonBrand_Click(object sender, EventArgs e)
        {
            var uc = new BrandUserControl();
            uc.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(uc);
        }

        private void buttonAddBrand_Click(object sender, EventArgs e)
        {
            var addForm = new FormAdd();

            if (addForm.ShowDialog() == DialogResult.OK)
            {

                var uc = new BrandUserControl();
                uc.Dock = DockStyle.Fill;
                panel1.Controls.Clear();
                panel1.Controls.Add(uc);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var uc = new CustomerUserControl();
            uc.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(uc);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var stockForm = new FormStock();
            stockForm.ShowDialog();
        }
    }
}
