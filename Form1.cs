using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CulturalHeriitage
{
    public partial class Form1 : Form
    {
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        public Form1()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        public static class GlobalStorage
        {
            public static string EmployeePosition { get; set; }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form2 Form2 = new Form2();
            Form2.Show();
            this.Hide();
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            string loginUser = textBox1.Text;
            string passwordUser = textBox2.Text;
            if (string.IsNullOrEmpty(loginUser) || string.IsNullOrEmpty(passwordUser))
            {
                MessageBox.Show("Заполните оба поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT e.full_name_employees, p.position_name " +
                              "FROM Users u " +
                              "JOIN employees e ON u.tabel_number_employees = e.tabel_number_employees " +
                              "JOIN positions p ON e.position_id = p.position_id " +
                              "WHERE u.Login_User = @Login_User AND u.Password_User = @Password_User";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Login_User", loginUser);
                cmd.Parameters.AddWithValue("@Password_User", passwordUser);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string employeeFullName = reader.GetString(reader.GetOrdinal("full_name_employees"));
                        string employeePosition = reader.GetString(reader.GetOrdinal("position_name"));
                        GlobalStorage.EmployeePosition = employeePosition;
                        MessageBox.Show("Вы успешно вошли в систему!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Form3 form3 = new Form3();
                        form3.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка входа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }
    }
}
