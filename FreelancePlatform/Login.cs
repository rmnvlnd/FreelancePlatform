using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace FreelancePlatform
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            string dbPath = @"C:\Users\lioni\Pictures\FreelancePlatform\FreelancePlatform\FreelancePlatform\bin\Debug\FreelanceDataBase.accdb";
            string connStr = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;";

            using (OleDbConnection con = new OleDbConnection(connStr))
            {
                try
                {
                    con.Open();

                    string query = "SELECT Role, Name FROM Login WHERE Login = ? AND Password = ?";
                    OleDbCommand cmd = new OleDbCommand(query, con);
                    cmd.Parameters.AddWithValue("?", login);
                    cmd.Parameters.AddWithValue("?", password);

                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Неверный логин или пароль");
                            return;
                        }

                        string role = reader["Role"].ToString().Trim();
                        string name = reader["Name"].ToString().Trim();

                        MessageBox.Show($"Добро пожаловать, {name}!", "Успешный вход");

                        if (role.Equals("заказчик", StringComparison.OrdinalIgnoreCase))
                        {
                            ForInfo z = new ForInfo(login);
                            z.Show();
                            this.Hide();
                        }
                        else if (role.Equals("исполнитель", StringComparison.OrdinalIgnoreCase))
                        {
                            FormForFreelancer d = new FormForFreelancer(login);
                            d.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Неизвестная роль: " + role);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}
