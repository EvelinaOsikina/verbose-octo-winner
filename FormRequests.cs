using Microsoft.Data.SqlClient;
using System;
using System.Data;
using static CulturalHeriitage.Form1;

namespace CulturalHeriitage
{
    public partial class FormRequests : Form
    {
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        public FormRequests()
        {
            InitializeComponent();
            LoadRequests();
        }
        private void LoadRequests()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string selectQuery = "SELECT er.id AS RequestID, er.position_id AS Position, er.table_name " +
                    "AS TableName, er.change_request_text AS ChangeText, CONVERT(VARCHAR, er.created_at, 104) " +
                    "AS CreatedAt FROM edit_requests er WHERE er.status='New'";
                using (SqlCommand cmd = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            DataGridViewSelectedRowCollection selectedRows = dataGridView1.SelectedRows;
            if (selectedRows.Count > 0)
            {
                int requestID = Convert.ToInt32(selectedRows[0].Cells[0].Value);
                UpdateRequestStatus(requestID, "Rejected");
            }
        }
        private void UpdateRequestStatus(int requestID, string newStatus)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string updateQuery = "UPDATE edit_requests SET status=@newStatus WHERE id=@requestID";
                using (SqlCommand cmd = new SqlCommand(updateQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@newStatus", newStatus);
                    cmd.Parameters.AddWithValue("@requestID", requestID);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadRequests();
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            DataGridViewSelectedRowCollection selectedRows = dataGridView1.SelectedRows;
            if (selectedRows.Count > 0)
            {
                int requestID = Convert.ToInt32(selectedRows[0].Cells[0].Value);
                UpdateRequestStatus(requestID, "Approved");
            }
        }
    }
}