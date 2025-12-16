using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CulturalHeriitage
{
    public partial class Form2 : Form
    {
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        public Form2()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            string Login_Admin = textBox1.Text;
            string Password_Admin = textBox2.Text;
            if (string.IsNullOrEmpty(Login_Admin) || string.IsNullOrEmpty(Password_Admin))
            {
                MessageBox.Show("Пустые поля", "Ошибка");
                return;
            }
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string querry = "SELECT COUNT(1) FROM Admin WHERE Login_Admin = @Login_Admin AND Password_Admin = @Password_Admin";
                SqlCommand cmd = new SqlCommand(querry, connection);
                cmd.Parameters.AddWithValue("@Login_Admin", Login_Admin);
                cmd.Parameters.AddWithValue("@Password_Admin", Password_Admin);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 1)
                {
                    MessageBox.Show("Вы успешно вошли в систему!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Form4 form4 = new Form4();
                    form4.Show();
                    this.Hide();
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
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
