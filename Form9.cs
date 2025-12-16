using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;
using static CulturalHeriitage.Form1;

namespace CulturalHeriitage
{
    public partial class Form9 : Form
    {
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        private readonly Dictionary<string, string> _objectDict;
        private AutoCompleteStringCollection _employeeAutocomplete;
        public Form9(Dictionary<string, string> objectDict)
        {
            InitializeComponent();
            _objectDict = objectDict ?? throw new ArgumentNullException(nameof(objectDict));
            LoadTableData();
            FillObjectComboBox();
            LoadEmployeesForAutocomplete();
            panel1.Visible = false;
            CheckUserRole();
            dataGridView1.Dock = DockStyle.None;
        }
        private void CheckUserRole()
        {
            if (GlobalStorage.EmployeePosition != "Архитектор")
            {
                button2.Enabled = false;
            }
        }
        private void LoadEmployeesForAutocomplete()
        {
            _employeeAutocomplete = new AutoCompleteStringCollection();
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string employeeSelectQuery = "SELECT full_name_employees FROM employees";
                using (SqlCommand cmd = new SqlCommand(employeeSelectQuery, connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _employeeAutocomplete.Add(reader["full_name_employees"].ToString());
                        }
                    }
                }
            }
            textFullNameEmployees.AutoCompleteCustomSource = _employeeAutocomplete;
            textFullNameEmployees.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            textFullNameEmployees.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }
        private void LoadTableData()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = @"
            SELECT p.project_code AS 'Код проекта', o.name_objects AS 'Объект', s.full_name_employees AS 'Сотрудник',
                   p.start_date AS 'Начало', p.end_date AS 'Окончание'
            FROM projects p
            INNER JOIN objects o ON p.cadastral_number_objects = o.cadastral_number_objects
            INNER JOIN employees s ON p.tabel_number_employees = s.tabel_number_employees";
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
        private string GenerateNextProjectCode(SqlConnection connection)
        {
            string lastProjectCode = "";
            string selectLastCodeQuery = "SELECT TOP 1 project_code FROM projects ORDER BY project_code DESC";
            using (SqlCommand cmdGetLastCode = new SqlCommand(selectLastCodeQuery, connection))
            {
                object result = cmdGetLastCode.ExecuteScalar();
                if (result != null)
                {
                    lastProjectCode = result.ToString().Trim();
                }
            }
            if (lastProjectCode.StartsWith("PRJ"))
            {
                int currentIndex = Convert.ToInt32(lastProjectCode.Substring(3)) + 1;
                return $"PRJ{currentIndex:D3}";
            }
            else
            {
                return "PRJ001";
            }
        }
        private void Form9_Load(object sender, EventArgs e)
        {
            LoadTableData();
        }
        private void SaveProject()
        {
            if (!IsValidInput()) return;
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string nextProjectCode = GenerateNextProjectCode(connection);
                string query = @"INSERT INTO projects (
                        project_code, 
                        cadastral_number_objects, 
                        start_date, 
                        end_date, 
                        tabel_number_employees
                    ) VALUES(
                        @projectCode, 
                        @cadastralNumber, 
                        @startDate, 
                        @endDate, 
                        @tabelNumberEmployees
                    );";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@projectCode", nextProjectCode);
                    command.Parameters.AddWithValue("@cadastralNumber", comboBox1.SelectedValue);
                    command.Parameters.AddWithValue("@startDate", dateStart.Value.Date.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@endDate", dateEnd.Value.Date.ToString("yyyy-MM-dd"));
                    int tabNumber = FindEmployeeTabNumber(textFullNameEmployees.Text);
                    command.Parameters.AddWithValue("@tabelNumberEmployees", tabNumber);
                    try
                    {
                        command.ExecuteNonQuery();
                        MessageBox.Show("Проект успешно сохранён.");
                        CleanFieldsAfterSaving();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void CleanFieldsAfterSaving()
        {
            comboBox1.SelectedIndex = -1;
            dateStart.ResetText();
            dateEnd.ResetText();
            textFullNameEmployees.Clear();
        }
        private bool IsValidInput()
        {
            if (comboBox1.SelectedItem == null || comboBox1.SelectedItem.ToString().Trim() == "")
            {
                MessageBox.Show("Нужно выбрать объект.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (dateStart.Value > dateEnd.Value)
            {
                MessageBox.Show("Дата начала проекта должна быть меньше или равна дате окончания.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(textFullNameEmployees.Text))
            {
                MessageBox.Show("Нужно ввести табельный номер сотрудника.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private void FillObjectComboBox()
        {
            comboBox1.DisplayMember = "Value";
            comboBox1.ValueMember = "Key";
            comboBox1.DataSource = new BindingSource(_objectDict, null);
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private int FindEmployeeTabNumber(string fullName)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string findQuery = "SELECT tabel_number_employees FROM employees WHERE full_name_employees = @fullName";
                using (SqlCommand command = new SqlCommand(findQuery, connection))
                {
                    command.Parameters.AddWithValue("@fullName", fullName);
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                    else
                    {
                        throw new Exception("Сотрудник не найден.");
                    }
                }
            }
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
                    insertCmd.Parameters.AddWithValue("@tablename", "projects");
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
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter(txtSearch.Text.Trim());
        }
        private void ApplyFilter(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadTableData();
            }
            else
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    string filterSql = @"
            SELECT 
                p.project_code AS 'Код проекта', 
                o.name_objects AS 'Объект', 
                s.full_name_employees AS 'Сотрудник', 
                p.start_date AS 'Начало', 
                p.end_date AS 'Окончание'
            FROM 
                projects p
            INNER JOIN 
                objects o ON p.cadastral_number_objects = o.cadastral_number_objects
            INNER JOIN 
                employees s ON p.tabel_number_employees = s.tabel_number_employees
            WHERE 
                o.name_objects LIKE '%' + @searchTerm + '%' OR
                s.full_name_employees LIKE '%' + @searchTerm + '%' OR
                p.project_code LIKE '%' + @searchTerm + '%';
            ";

                    using (SqlCommand cmd = new SqlCommand(filterSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@searchTerm", searchTerm);
                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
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
        private void buttonSendRequest_Click_1(object sender, EventArgs e)
        {
            string requestDescription = $"Редактировать проект '{comboBox1.SelectedItem}' с датами старта {dateStart.Value.ToShortDateString()} и завершения {dateEnd.Value.ToShortDateString()}: Ответственный сотрудник {textFullNameEmployees.Text}";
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
        private void button2_Click_1(object sender, EventArgs e)
        {
            SaveProject();
            LoadTableData();
            panel1.Visible = false;
        }
    }
}