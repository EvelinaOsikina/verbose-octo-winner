using Microsoft.Data.SqlClient;
using System;
using System.Data;
using static CulturalHeriitage.Form1;
using static CulturalHeriitage.Form5;

namespace CulturalHeriitage
{
    public partial class Form4 : Form
    {
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        private int tabelNumberEmployees;
        public Form4()
        {
            InitializeComponent();
            LoadComboBoxes();
            RefreshUsersList();
            RefreshUsersList();
            Form5 form5Instance = new Form5();
            form5Instance.RequestSaved += OnRequestSaved;
        }
        private void OnRequestSaved(object sender, RequestSavedEventArgs e)
        {
            MessageBox.Show(e.Description, "Получен новый запрос");
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            var pendingRequests = RequestsManager.GetPendingRequests();
            if (pendingRequests.Any())
            {
                foreach (var req in pendingRequests)
                {
                    MessageBox.Show($"Новый запрос: {req.Description}", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                RequestsManager.ClearAllRequests();
            }
        }
        private SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
        private void LoadComboBoxes()
        {
            using (SqlConnection connection = GetConnection())
            {
                try
                {
                    connection.Open();
                    string sqlPositions = "SELECT position_id, position_name FROM positions";
                    SqlCommand cmdPositions = new SqlCommand(sqlPositions, connection);
                    SqlDataReader readerPositions = cmdPositions.ExecuteReader();
                    cmbPosition.Items.Clear();
                    while (readerPositions.Read())
                        cmbPosition.Items.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(readerPositions["position_id"]),
                            Convert.ToString(readerPositions["position_name"])
                        ));
                    readerPositions.Close();
                    string sqlEmployees = "SELECT tabel_number_employees, full_name_employees " +
                        "FROM employees ORDER BY full_name_employees";
                    SqlCommand cmdEmployees = new SqlCommand(sqlEmployees, connection);
                    SqlDataReader readerEmployees = cmdEmployees.ExecuteReader();
                    cmbEmployeeNames.Items.Clear();
                    while (readerEmployees.Read())
                        cmbEmployeeNames.Items.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(readerEmployees["tabel_number_employees"]),
                            Convert.ToString(readerEmployees["full_name_employees"])
                        ));
                    readerEmployees.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
                }
            }
        }
        private void RefreshUsersList()
        {
            using (SqlConnection connection = GetConnection())
            {
                try
                {
                    connection.Open();
                    string sqlQuery = "SELECT * FROM Users";
                    SqlCommand command = new SqlCommand(sqlQuery, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dgvUsers.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при обновлении списка пользователей: " + ex.Message);
                }
            }
        }
        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnOpenNotifications_Click(object sender, EventArgs e)
        {
            FormRequests notificationsForm = new FormRequests();
            notificationsForm.ShowDialog();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void cmbEmployeeNames_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbEmployeeNames.SelectedItem != null)
            {
                var selectedItem = (KeyValuePair<int, string>)cmbEmployeeNames.SelectedItem;
                int employeeTabNum = selectedItem.Key;
                txtEmployeeTabNum.Text = employeeTabNum.ToString();
            }
        }
        private void txtEmployeeTabNum_TextChanged(object sender, EventArgs e)
        {

        }
        private void cmbPosition_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void btnDeleteUser_Click_1(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int userIdToRemove = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id_User"].Value);
                using (SqlConnection connection = GetConnection())
                {
                    try
                    {
                        connection.Open();
                        string deleteQuery = "DELETE FROM Users WHERE Id_User=@userid";
                        SqlCommand deleteCmd = new SqlCommand(deleteQuery, connection);
                        deleteCmd.Parameters.AddWithValue("@userid", userIdToRemove);
                        deleteCmd.ExecuteNonQuery();
                        MessageBox.Show("Пользователь удалён успешно!");
                        RefreshUsersList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении пользователя: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления.");
            }
        }
        private void btnAddUser_Click_1(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(txtLogin.Text) && !string.IsNullOrEmpty(txtPassword.Text))
            {
                int selectedPositionId = ((KeyValuePair<int, string>)cmbPosition.SelectedItem).Key;
                var employeeSelectedItem = (KeyValuePair<int, string>)cmbEmployeeNames.SelectedItem;
                int selectedTabelNumber = employeeSelectedItem.Key;
                using (SqlConnection connection = GetConnection())
                {
                    try
                    {
                        connection.Open();
                        string insertQuery = "INSERT INTO Users(Login_User, Password_User, position_id, tabel_number_employees) VALUES(@login, @password, @posid, @employeeTabNum)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
                        insertCmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@posid", selectedPositionId);
                        insertCmd.Parameters.AddWithValue("@employeeTabNum", selectedTabelNumber);
                        insertCmd.ExecuteNonQuery();
                        MessageBox.Show("Пользователь успешно добавлен!");
                        txtLogin.Clear();
                        txtPassword.Clear();
                        cmbPosition.SelectedIndex = -1;
                        cmbEmployeeNames.SelectedIndex = -1;
                        RefreshUsersList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при добавлении пользователя: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Заполните все обязательные поля.");
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }
    }
}