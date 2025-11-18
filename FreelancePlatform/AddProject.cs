using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace FreelancePlatform
{
    public partial class AddProject : Form
    {
        private readonly string clientLogin;
        private readonly string dbPath = @"C:\Users\lioni\Pictures\FreelancePlatform\FreelancePlatform\FreelancePlatform\bin\Debug\FreelanceDataBase.accdb";

        public AddProject(string login)
        {
            InitializeComponent();
            clientLogin = login;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string projectName = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string budgetText = txtBudget.Text.Trim();

            if (string.IsNullOrEmpty(projectName) || string.IsNullOrEmpty(description) || string.IsNullOrEmpty(budgetText))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (!decimal.TryParse(budgetText, out decimal budget))
            {
                MessageBox.Show("Бюджет должен быть числом");
                return;
            }

            try
            {
                using (OleDbConnection con = new OleDbConnection($@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;"))
                {
                    con.Open();
                    string query = "INSERT INTO Projects (ProjectName, Description, Budget, Status, Client, AssignedTo) VALUES (?, ?, ?, ?, ?, NULL)";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", projectName);
                        cmd.Parameters.AddWithValue("?", description);
                        cmd.Parameters.AddWithValue("?", budget);
                        cmd.Parameters.AddWithValue("?", "Открыт");
                        cmd.Parameters.AddWithValue("?", clientLogin);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Проект добавлен!");
                FormForCustomer co = new FormForCustomer(clientLogin);
                co.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            try
            {
                ForInfo zakForm = new ForInfo(clientLogin);
                zakForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при возврате на форму заказчика: " + ex.Message);
            }
        }
    }
}
