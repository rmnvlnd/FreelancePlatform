using System;
using System.Windows.Forms;

namespace FreelancePlatform
{
    public partial class ForInfo : Form
    {
        private readonly string currentLogin;

        public ForInfo(string login)
        {
            InitializeComponent();
            currentLogin = login;
        }

        private void btnAddProject_Click(object sender, EventArgs e)
        {
            AddProject add = new AddProject(currentLogin);
            add.Show();
            this.Hide();
        }

        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            FormForCustomer co = new FormForCustomer(currentLogin);
            co.Show();
            this.Hide();
        }
    }
}
