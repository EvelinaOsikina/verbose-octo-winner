using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CulturalHeriitage
{
    public partial class Form3 : Form
    {
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        public Form3()
        {
            InitializeComponent();
        }
        private Dictionary<string, string> GetObjectDictionaryFromDatabase()
        {
            Dictionary<string, string> objectDict = new Dictionary<string, string>();
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT cadastral_number_objects, name_objects FROM objects";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string cadastralNumber = reader.GetString(reader.GetOrdinal("cadastral_number_objects"));
                                string objectName = reader.GetString(reader.GetOrdinal("name_objects"));
                                objectDict[cadastralNumber] = objectName;
                            }
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show($"Ошибка при работе с базой данных:\n\n{sqlEx.Message}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Общая ошибка:\n\n{ex.Message}");
                }
            }
            return objectDict;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Form8 form8 = new Form8();
            form8.Show();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Dictionary<string, string> objectDict = GetObjectDictionaryFromDatabase();
            Form9 form9 = new Form9(objectDict);
            form9.Show();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            Form10 form10 = new Form10();
            form10.Show();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();
            form11.Show();
        }
        private void ButtonSendEditRequest_Click(object sender, EventArgs e)
        {
            string tableName = "your_table_name_here";
            string changeText = "Ваш текст изменения";
            SendEditRequest(tableName, changeText);
        }
        private void SendEditRequest(string tableName, string changeText)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string insertQuery = @"INSERT INTO edit_requests(tab_num_employee, table_name, change_request_text)
                             VALUES(@tabNumEmployee, @tableName, @changeText)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@tableName", tableName);
                    cmd.Parameters.AddWithValue("@changeText", changeText);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void button7_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }
    }
}
