using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace FreelancePlatform
{
    public partial class FormForCustomer : Form
    {
        private readonly string clientName;
        private readonly string dbPath = @"C:\Users\lioni\Pictures\FreelancePlatform\FreelancePlatform\FreelancePlatform\bin\Debug\FreelanceDataBase.accdb";

        public FormForCustomer(string clientName)
        {
            InitializeComponent();
            this.clientName = clientName;

            logz.Text = clientName;
            Who.Text = "";
            Rait.Text = "";
            LoadClientProjects();
        }

        private void LoadClientProjects()
        {
            string connStr = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;";
            using (OleDbConnection con = new OleDbConnection(connStr))
            {
                try
                {
                    con.Open();

                    string query = @"SELECT ProjectName AS [Название],
                            Description AS [Описание],
                            Budget AS [Стоимость],
                            Status AS [Статус],
                            AssignedTo
                     FROM Projects
                     WHERE Trim(Client) = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", clientName);

                        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("У вас пока нет заказов.");
                            DGVZ.DataSource = null;
                            return;
                        }

                        DGVZ.DataSource = dt;

                        DGVZ.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                        if (DGVZ.Columns["AssignedTo"] != null)
                            DGVZ.Columns["AssignedTo"].Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки заказов: " + ex.Message);
                }
            }
        }


        private void TakeInfo_Click(object sender, EventArgs e)
        {
            if (DGVZ.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            DataGridViewRow row = DGVZ.SelectedRows[0];

            object assignedObj = row.Cells["AssignedTo"]?.Value;

            if (assignedObj == null || assignedObj == DBNull.Value)
            {
                Who.Text = "Заказ не присвоен";
                Rait.Text = "-";
                return;
            }

            int freelancerId;
            if (!int.TryParse(assignedObj.ToString(), out freelancerId))
            {
                Who.Text = "Не найден";
                Rait.Text = "-";
                return;
            }

            int currentClientId = GetCurrentClientId();
            if (freelancerId == currentClientId)
            {
                Who.Text = "Заказ не присвоен";
                Rait.Text = "-";
                return;
            }

            string freelancerName = "Не найден";
            string freelancerRating = "-";

            using (OleDbConnection con = new OleDbConnection($@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;"))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Name, FreelancerRating FROM Login WHERE IDUser = ?";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", freelancerId);
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                freelancerName = reader["Name"].ToString();
                                freelancerRating = reader["FreelancerRating"] == DBNull.Value ? "-" : reader["FreelancerRating"].ToString();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при получении данных исполнителя: " + ex.Message);
                }
            }

            Who.Text = freelancerName;
            Rait.Text = freelancerRating;
        }

        private int GetCurrentClientId()
        {
            int clientId = -1;
            using (OleDbConnection con = new OleDbConnection($@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;"))
            {
                try
                {
                    con.Open();
                    string query = "SELECT IDUser FROM AVTORIZACIYA WHERE Trim(Name) = ?";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", clientName);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            clientId = Convert.ToInt32(result);
                    }
                }
                catch { }
            }
            return clientId;
        }

        private void Obratno_Click(object sender, EventArgs e)
        {
            try
            {
                ForInfo zakForm = new ForInfo(clientName);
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
