using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;
using static CulturalHeriitage.Form1;

namespace CulturalHeriitage
{
    public partial class Form8 : Form
    {
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        public Form8()
        {
            InitializeComponent();
            maskedInn.Mask = "0000000000";
            maskedInn.Mask = "000000000000";
            maskedPhone.Mask = "+7-000-000-00-00";
            LoadTableData();
            panel1.Visible = false;
            CheckUserRole();
            dataGridView1.Dock = DockStyle.None;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void CheckUserRole()
        {
            if (GlobalStorage.EmployeePosition != "Инженер")
            {
                button2.Enabled = false;
            }
        }
        private void LoadTableData()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = @"SELECT 
                            inn_owners AS 'ИНН собственника', 
                            full_name_owners AS 'ФИО собственника', 
                            contact_owners AS 'Контактные данные'
                         FROM owners";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dataGridView1.Dock = DockStyle.Fill;
                        dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                        dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dataGridView1.ColumnHeadersHeight = 30;
                    }
                }
            }
        }
        private bool IsValidInn(string inn)
        {
            return Regex.IsMatch(inn, @"^[0-9]{10}$") || Regex.IsMatch(inn, @"^[0-9]{12}$");
        }
        private bool IsValidInput()
        {
            return IsValidInn(maskedInn.Text) &&
                   !string.IsNullOrWhiteSpace(fullNameOwners.Text) &&
                   !string.IsNullOrWhiteSpace(maskedPhone.Text);
        }
        private void SaveOwner()
        {
            if (!IsValidInput())
            {
                MessageBox.Show("Некорректные данные введены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = @"INSERT INTO owners (
                                    inn_owners, 
                                    full_name_owners, 
                                    contact_owners
                                ) VALUES(@inn, @fullName, @contact)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@inn", maskedInn.Text.Trim());
                    command.Parameters.AddWithValue("@fullName", fullNameOwners.Text.Trim());
                    command.Parameters.AddWithValue("@contact", maskedPhone.Text.Trim());
                    command.ExecuteNonQuery();
                }
            }
        }
        private void Form8_Load(object sender, EventArgs e)
        {
            LoadTableData();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            SaveOwner();
            LoadTableData();
            panel1.Visible = false;
        }
        private void SaveEditRequest(string description)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string insertQuery = "INSERT INTO edit_requests (position_id, table_name, change_request_text) VALUES (@position_id, @tablename, @description)";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                {
                    insertCmd.Parameters.AddWithValue("@position_id", GlobalStorage.EmployeePosition);
                    insertCmd.Parameters.AddWithValue("@tablename", "owners");
                    insertCmd.Parameters.AddWithValue("@description", description);
                    try
                    {
                        insertCmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении запроса: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void ApplyFilter(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadTableData();
            }
            else
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    string filterSql = @"
            SELECT 
                inn_owners AS 'ИНН собственника', 
                full_name_owners AS 'ФИО собственника', 
                contact_owners AS 'Контактные данные'
            FROM 
                owners
            WHERE 
                inn_owners LIKE '%' + @searchTerm + '%' OR
                full_name_owners LIKE '%' + @searchTerm + '%' OR
                contact_owners LIKE '%' + @searchTerm + '%';";
                    using (SqlCommand command = new SqlCommand(filterSql, connection))
                    {
                        command.Parameters.AddWithValue("@searchTerm", searchTerm);
                        connection.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable filteredData = new DataTable();
                            adapter.Fill(filteredData);
                            dataGridView1.DataSource = filteredData;
                            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
            }
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            SaveOwner();
            LoadTableData();
            panel1.Visible = false;
        }
        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            ApplyFilter(txtSearch.Text.Trim());
        }
        private void buttonSendRequest_Click_1(object sender, EventArgs e)
        {
            string requestDescription = $"Изменить владельца: ИНН {maskedInn.Text}, Имя {fullNameOwners.Text}, Телефон {maskedPhone.Text}";
            SaveEditRequest(requestDescription);
            MessageBox.Show("Ваш запрос успешно отправлен администратору.", "Подтверждение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            panel1.Visible = true;
        }
        private void button3_Click_1(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }
    }
}