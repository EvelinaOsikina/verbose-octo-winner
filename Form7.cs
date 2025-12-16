using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Timers;
using static CulturalHeriitage.Form1;

namespace CulturalHeriitage
{
    public partial class Form7 : Form
    {
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        public Form7()
        {
            InitializeComponent();
            maskedPhone.Mask = "+7 000-000-00-00";
            LoadTableData();
            LoadPositions();
            panel1.Visible = false;
            CheckUserRole();
            dataGridView1.Dock = DockStyle.None;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            SaveEmployee();
            LoadTableData();
            panel1.Visible = false;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }
        private void CheckUserRole()
        {
            if (GlobalStorage.EmployeePosition.Trim().ToLower() != "Специалист отдела кадров")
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
                            e.tabel_number_employees AS 'Табельный номер', 
                            e.full_name_employees AS 'ФИО сотрудника', 
                            e.birth_date_employees AS 'Дата рождения', 
                            p.position_name AS 'Должность', 
                            e.contact_employees AS 'Контактные данные'
                         FROM employees e
                         INNER JOIN positions p ON e.position_id = p.position_id";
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
            int nextTabNumber = GetNextTabNumber();
            textTabNumber.Text = nextTabNumber.ToString();
        }
        private class PositionItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public PositionItem(int id, string name)
            {
                Id = id;
                Name = name;
            }
            public override string ToString()
            {
                return Name;
            }
        }
        private void LoadPositions()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT position_id, position_name FROM positions";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            comboPosition.Items.Add(new PositionItem((int)reader["position_id"], reader["position_name"].ToString()));
                        }
                    }
                }
            }
        }
        private int GetNextTabNumber()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT ISNULL(MAX(tabel_number_employees), 0) AS LastTabNumber FROM employees";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    object result = command.ExecuteScalar();
                    return Convert.ToInt32(result) + 1;
                }
            }
        }
        private void SaveEmployee()
        {
            if (string.IsNullOrWhiteSpace(textFullName.Text) || string.IsNullOrWhiteSpace(textTabNumber.Text) ||
                dateBirthDate.Value.Date > DateTime.Today || comboPosition.SelectedItem == null ||
                string.IsNullOrWhiteSpace(maskedPhone.Text))
            {
                MessageBox.Show("Некорректные данные введены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            PositionItem selectedPosition = (PositionItem)comboPosition.SelectedItem;
            int nextTabNumber = GetNextTabNumber();
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = @"INSERT INTO employees ( tabel_number_employees, full_name_employees, birth_date_employees, 
                               position_id, contact_employees) VALUES(@tabNum, @fullName, @birthDate, @posId, @contact)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@tabNum", textTabNumber.Text.Trim());
                    command.Parameters.AddWithValue("@fullName", textFullName.Text.Trim());
                    command.Parameters.AddWithValue("@birthDate", dateBirthDate.Value.Date);
                    command.Parameters.AddWithValue("@posId", selectedPosition.Id);
                    command.Parameters.AddWithValue("@contact", maskedPhone.Text.Trim());
                    command.ExecuteNonQuery();
                }
            }
        }
        private void Form7_Load(object sender, EventArgs e)
        {
            LoadTableData();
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
                    insertCmd.Parameters.AddWithValue("@tablename", "employees");
                    insertCmd.Parameters.AddWithValue("@description", description);
                    try
                    {
                        insertCmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении запроса: {ex.Message}");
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
                e.tabel_number_employees AS 'Табельный номер', 
                e.full_name_employees AS 'ФИО сотрудника', 
                e.birth_date_employees AS 'Дата рождения', 
                p.position_name AS 'Должность', 
                e.contact_employees AS 'Контактные данные'
            FROM 
                employees e
            INNER JOIN 
                positions p ON e.position_id = p.position_id
            WHERE 
                e.full_name_employees LIKE '%' + @searchTerm + '%' OR
                e.contact_employees LIKE '%' + @searchTerm + '%' OR
                p.position_name LIKE '%' + @searchTerm + '%';";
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
        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            ApplyFilter(txtSearch.Text.Trim());
        }
        private void buttonSendRequest_Click_1(object sender, EventArgs e)
        {
            string requestDescription = $"Изменить данные сотрудника: {textFullName.Text}; Контакт: {maskedPhone.Text}; Должность: {comboPosition.SelectedItem}";
            SaveEditRequest(requestDescription);
            MessageBox.Show("Ваш запрос успешно отправлен администратору.", "Подтверждение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
        }
    }
}
