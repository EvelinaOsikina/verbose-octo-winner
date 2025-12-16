using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Timers;
using static CulturalHeriitage.Form1;

namespace CulturalHeriitage
{
    public class RequestSavedEventArgs : EventArgs
    {
        public string Description { get; set; }
        public RequestSavedEventArgs(string description)
        {
            Description = description;
        }
    }
    public delegate void RequestSavedEventHandler(object sender, RequestSavedEventArgs e);
    public partial class Form5 : Form
    {
        public event RequestSavedEventHandler RequestSaved;
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        private string tableName = "objects";
        const int EDIT_PERMISSION_DURATION_MINUTES = 15;
        bool hasPermissionToEdit = false;
        System.Timers.Timer timerForEditingRights = null;
        public Form5()
        {
            InitializeComponent();
            maskedConstructionYear.Mask = "0000";
            maskedCadastreNumber.Mask = "00:00:00:00";
            LoadTableData();
            panel1.Visible = false;
            CheckUserRole();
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
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM objects";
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
                            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                            {
                                switch (dt.Columns[i].ColumnName)
                                {
                                    case "cadastral_number_objects":
                                        dataGridView1.Columns[i].HeaderText = "Кадастровый номер";
                                        break;
                                    case "name_objects":
                                        dataGridView1.Columns[i].HeaderText = "Название объекта";
                                        break;
                                    case "address_objects":
                                        dataGridView1.Columns[i].HeaderText = "Адрес объекта";
                                        break;
                                    case "construction_year":
                                        dataGridView1.Columns[i].HeaderText = "Год постройки";
                                        break;
                                    default:
                                        dataGridView1.Columns[i].HeaderText = dt.Columns[i].ColumnName;
                                        break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки данных");
            }
        }
        private void Form5_Load(object sender, EventArgs e)
        {
            LoadTableData();
        }
        public List<string> GetObjectNames()
        {
            var objectList = new List<string>();
            foreach (var row in dataGridView1.Rows)
            {
                if (row is DataRowView drv)
                {
                    objectList.Add(drv["name"].ToString());
                }
            }
            return objectList;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (!IsValidInput())
            {
                MessageBox.Show("Некорректные данные введены.");
                return;
            }
            InsertRecord();
            LoadTableData();
            panel1.Visible = false;
        }
        private bool IsValidInput()
        {
            return !string.IsNullOrWhiteSpace(maskedCadastreNumber.Text) &&
                   !string.IsNullOrWhiteSpace(textName.Text) &&
                   !string.IsNullOrWhiteSpace(textAddress.Text);
        }
        private void InsertRecord()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = @"INSERT INTO objects (
                          cadastral_number_objects, 
                          name_objects, 
                          address_objects, 
                          construction_year
                      ) VALUES(@cadastreNumber, @objectName, @address, @year)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@cadastreNumber", maskedCadastreNumber.Text.Trim());
                    command.Parameters.AddWithValue("@objectName", textName.Text.Trim());
                    command.Parameters.AddWithValue("@address", textAddress.Text.Trim());
                    int year;
                    if (int.TryParse(maskedConstructionYear.Text.Trim(), out year))
                    {
                        command.Parameters.AddWithValue("@year", year);
                        command.ExecuteNonQuery();
                        MessageBox.Show("Объект успешно добавлен.", "Подтверждение", MessageBoxButtons.OK, MessageBoxIcon.Information); // Новое сообщение
                    }
                    else
                    {
                        MessageBox.Show("Недопустимый формат года. Введите целое число.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
        }
        private void ResetEditPermissions()
        {
            hasPermissionToEdit = false;
            if (timerForEditingRights != null)
            {
                timerForEditingRights.Dispose();
                timerForEditingRights = null;
            }
        }
        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            ResetEditPermissions();
            MessageBox.Show("Права на редактирование истекли.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        protected virtual void OnRequestSaved(RequestSavedEventArgs e)
        {
            RequestSaved?.Invoke(this, e);
        }
        private void RequestEdit_Click(object sender, EventArgs e)
        {
            string requestDescription = $"Изменить объект \"{textName.Text}\" с адресом \"{textAddress.Text}\":\nНомер кадастрового учета: {maskedCadastreNumber.Text}, Год постройки: {maskedConstructionYear.Text}.";

            SaveEditRequest(requestDescription);

            MessageBox.Show("Ваш запрос успешно отправлен администратору.", "Подтверждение", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    insertCmd.Parameters.AddWithValue("@tablename", tableName);
                    insertCmd.Parameters.AddWithValue("@description", description);
                    try
                    {
                        insertCmd.ExecuteNonQuery();
                        OnRequestSaved(new RequestSavedEventArgs(description));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении запроса: {ex.Message}");
                    }
                }
            }
        }
        public static class RequestsManager
        {
            public static List<RequestSavedEventArgs> PendingRequests { get; } = new List<RequestSavedEventArgs>();
            public static void AddRequest(RequestSavedEventArgs request)
            {
                lock (PendingRequests)
                {
                    PendingRequests.Add(request);
                }
            }
            public static IEnumerable<RequestSavedEventArgs> GetPendingRequests()
            {
                lock (PendingRequests)
                {
                    return PendingRequests.ToArray();
                }
            }
            public static void ClearAllRequests()
            {
                lock (PendingRequests)
                {
                    PendingRequests.Clear();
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
                o.cadastral_number_objects AS 'Кадастровый номер', 
                o.name_objects AS 'Название объекта', 
                o.address_objects AS 'Адрес объекта', 
                o.construction_year AS 'Год постройки'
            FROM 
                objects o
            WHERE 
                o.name_objects LIKE '%' + @searchTerm + '%' OR
                o.address_objects LIKE '%' + @searchTerm + '%' OR
                o.cadastral_number_objects LIKE '%' + @searchTerm + '%';";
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
    }
}
