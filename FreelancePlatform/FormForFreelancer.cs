using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace FreelancePlatform
{
    public partial class FormForFreelancer : Form
    {
        private readonly string executorLogin;
        private DataTable originalTable;
        private readonly string dbPath = @"C:\Users\lioni\Pictures\FreelancePlatform\FreelancePlatform\FreelancePlatform\bin\Debug\FreelanceDataBase.accdb";

        public FormForFreelancer(string login)
        {
            InitializeComponent();
            executorLogin = login;
            lblLogin.Text = executorLogin;
        }

        private void database_Load(object sender, EventArgs e)
        {
            LoadProjects();
        }

        private void LoadProjects()
        {
            using (OleDbConnection con = new OleDbConnection($@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;"))
            {
                try
                {
                    con.Open();
                    string query = "SELECT ProjectName, Description, Budget, Client, AssignedTo, Status FROM Projects";
                    DataTable dt = new DataTable();
                    using (OleDbDataAdapter da = new OleDbDataAdapter(query, con))
                    {
                        da.Fill(dt);
                    }
                    originalTable = dt.Copy();
                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки проектов: " + ex.Message);
                }
            }
        }

        private void btnTakeProject_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) { MessageBox.Show("Выберите заказ."); return; }

            string projectName = dataGridView1.SelectedRows[0].Cells["ProjectName"].Value.ToString();
            string client = dataGridView1.SelectedRows[0].Cells["Client"].Value.ToString();

            using (OleDbConnection con = new OleDbConnection($@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;"))
            {
                try
                {
                    con.Open();
                    string idQuery = "SELECT IDUser FROM Login WHERE Login = ?";
                    OleDbCommand idCmd = new OleDbCommand(idQuery, con);
                    idCmd.Parameters.AddWithValue("?", executorLogin);
                    int executorId = Convert.ToInt32(idCmd.ExecuteScalar());

                    string updateQuery = "UPDATE Projects SET AssignedTo = ?, Status = ? WHERE ProjectName = ? AND Client = ?";
                    OleDbCommand updateCmd = new OleDbCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("?", executorId);
                    updateCmd.Parameters.AddWithValue("?", "Присвоен");
                    updateCmd.Parameters.AddWithValue("?", projectName);
                    updateCmd.Parameters.AddWithValue("?", client);

                    int rows = updateCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Заказ присвоен!");
                        LoadProjects();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка присвоения заказа.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (originalTable == null) return;

            string keyword = txtSearch.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(keyword)) return;

            DataView dv = new DataView(originalTable);
            dv.RowFilter = $"ProjectName LIKE '%{keyword}%' OR Description LIKE '%{keyword}%'";
            dataGridView1.DataSource = dv;
        }

        private void btnSortBudget_Click(object sender, EventArgs e)
        {
            if (originalTable == null) return;

            DataView dv = new DataView(originalTable);
            dv.Sort = "Budget DESC";
            dataGridView1.DataSource = dv;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (originalTable != null)
            {
                dataGridView1.DataSource = originalTable.Copy();
                txtSearch.Clear();
            }
        }
    }
}
