using System;
using System.Windows.Forms;

namespace MaterialAccounting
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnGoods_Click(object sender, EventArgs e)    { new Form1().Show(); }
        private void btnDepts_Click(object sender, EventArgs e)    { new Form2().Show(); }
        private void btnIncoming_Click(object sender, EventArgs e) { new Form3().Show(); }
        private void btnStorage_Click(object sender, EventArgs e)  { new Form4().Show(); }
        private void btnExpense_Click(object sender, EventArgs e)  { new Form5().Show(); }
        private void btnInternal_Click(object sender, EventArgs e) { new Form6().Show(); }
        private void btnReports_Click(object sender, EventArgs e)  { new Form7().Show(); }
    }
}
