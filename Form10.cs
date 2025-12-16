using iTextSharp.text.pdf;
using Microsoft.Data.SqlClient;
using System.Data;
using static CulturalHeriitage.Form1;

namespace CulturalHeriitage
{
    public partial class Form10 : Form
    {
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        public Form10()
        {
            InitializeComponent();
            SetupAutocompletion();
            this.txtObjectName.TextChanged += new System.EventHandler(this.txtObjectName_TextChanged);
            dtpEndOwnership.ShowCheckBox = true;
            panel1.Visible = false;
            dataGridView1.Dock = DockStyle.None;
            CheckUserRole();
        }
        private void CheckUserRole()
        {
            if (GlobalStorage.EmployeePosition != "Архивариус")
            {
                button2.Enabled = false;
            }
        }
        private void SetupAutocompletion()
        {
            txtObjectName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtObjectName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            var objectNames = FetchUniqueValuesFromColumn("objects", "name_objects");
            AutoCompleteStringCollection objectNamesCollection = new AutoCompleteStringCollection();
            objectNamesCollection.AddRange(objectNames.ToArray());
            txtObjectName.AutoCompleteCustomSource = objectNamesCollection;
            txtOwnerFullName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtOwnerFullName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            var ownerNames = FetchUniqueValuesFromColumn("owners", "full_name_owners");
            AutoCompleteStringCollection ownerNamesCollection = new AutoCompleteStringCollection();
            ownerNamesCollection.AddRange(ownerNames.ToArray());
            txtOwnerFullName.AutoCompleteCustomSource = ownerNamesCollection;
            txtProjectName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtProjectName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            var projectCodes = FetchUniqueValuesFromColumn("projects", "project_code");
            AutoCompleteStringCollection projectCodesCollection = new AutoCompleteStringCollection();
            projectCodesCollection.AddRange(projectCodes.ToArray());
            txtProjectName.AutoCompleteCustomSource = projectCodesCollection;
        }
        private List<string> FetchUniqueValuesFromColumn(string tableName, string columnName)
        {
            var resultList = new List<string>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sqlQuery = $"SELECT DISTINCT {columnName} FROM {tableName}";
                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            resultList.Add(reader[columnName].ToString());
                    }
                }
            }
            return resultList;
        }
        private void Form10_Load(object sender, EventArgs e)
        {
            FillDataGridView();
        }
        private void FillDataGridView()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string selectSql = @"..."; 
                using (SqlCommand cmd = new SqlCommand(selectSql, conn))
                {
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable); 
                        dataGridView1.DataSource = dataTable; 
                        foreach (DataGridViewColumn col in dataGridView1.Columns)
                        {
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; 
                        }
                    }
                }
            }
        }
        private void AddHistoricalReference(string objectName, string ownerName, string period, string projectCode)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    int nextHistoryNumber = GetNextHistoryNumber();
                    string insertSql = @"
                        INSERT INTO historical_references (
                            history_number, cadastral_number_objects, owner_inn, ownership_period, project_code
                        ) VALUES (
                            @nextHistoryNumber,
                            (SELECT cadastral_number_objects FROM objects WHERE name_objects=@objectName),
                            (SELECT inn_owners FROM owners WHERE full_name_owners=@ownerName),
                            @formattedPeriod,
                            @projectCode
                        );";
                    using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@nextHistoryNumber", nextHistoryNumber);
                        insertCmd.Parameters.AddWithValue("@objectName", objectName);
                        insertCmd.Parameters.AddWithValue("@ownerName", ownerName);
                        insertCmd.Parameters.AddWithValue("@formattedPeriod", period);
                        insertCmd.Parameters.AddWithValue("@projectCode", projectCode);
                        conn.Open();
                        int rowsAffected = insertCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Данные успешно сохранены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Ничего не изменилось в базе данных.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int GetNextHistoryNumber()
        {
            int nextNumber = 1;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sqlQuery = "SELECT MAX(history_number) FROM historical_references;";
                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    conn.Open();
                    object maxResult = cmd.ExecuteScalar();
                    if (maxResult != DBNull.Value && maxResult is int currentMax)
                    {
                        nextNumber = currentMax + 1;
                    }
                }
            }
            return nextNumber;
        }
        private void txtObjectName_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtObjectName.Text.Trim()))
            {
                string lastProject = GetLastProjectForObject(txtObjectName.Text.Trim());
                if (!string.IsNullOrEmpty(lastProject))
                {
                    txtProjectName.Text = lastProject;
                }
            }
        }
        private string GetLastProjectForObject(string objectName)
        {
            string lastProjectCode = null;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sqlQuery = @"
                    SELECT TOP 1 hr.project_code
                    FROM historical_references hr
                    WHERE hr.cadastral_number_objects IN (SELECT cadastral_number_objects FROM objects WHERE name_objects = @objectName)
                    ORDER BY hr.ownership_period DESC;";
                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@objectName", objectName);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lastProjectCode = reader.GetString(0);
                        }
                    }
                }
            }
            return lastProjectCode;
        }
        private List<DataRow> GetHistoricalReferencesByObject(string objectName)
        {
            List<DataRow> references = new List<DataRow>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string selectSql = @"
            SELECT 
                hr.history_number AS '№ Истории', 
                o.name_objects AS 'Название объекта', 
                ow.full_name_owners AS 'ФИО владельца', 
                hr.ownership_period AS 'Период владения', 
                hr.project_code AS 'Код проекта' 
            FROM 
                historical_references hr 
            INNER JOIN 
                objects o ON hr.cadastral_number_objects = o.cadastral_number_objects 
            INNER JOIN 
                owners ow ON hr.owner_inn = ow.inn_owners 
            WHERE 
                o.name_objects = @objectName;";
                using (SqlCommand cmd = new SqlCommand(selectSql, conn))
                {
                    cmd.Parameters.AddWithValue("@objectName", objectName);

                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        foreach (DataRow dr in dt.Rows)
                        {
                            references.Add(dr);
                        }
                    }
                }
            }
            return references;
        }
        private void GeneratePdfReport(string objectName)
        {
            SaveFileDialog saveDlg = new SaveFileDialog
            {
                Filter = "Документы PDF (*.pdf)|*.pdf",
                DefaultExt = ".pdf",
                Title = "Сохранить отчёт",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                FileName = $"{objectName}_report.pdf"
            };
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                List<DataRow> historicalReferences = GetHistoricalReferencesByObject(objectName);
                if (historicalReferences.Count == 0)
                {
                    MessageBox.Show("Нет данных для выбранного объекта.", "Отчёт пуст", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                BaseFont baseFont = BaseFont.CreateFont(@"C:\Windows\Fonts\arial.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                iTextSharp.text.Font normalFont = new iTextSharp.text.Font(baseFont, 12);
                iTextSharp.text.Font boldFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4.Rotate(), 10f, 10f, 10f, 0f);
                iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, new FileStream(saveDlg.FileName, FileMode.Create));
                pdfDoc.Open();
                iTextSharp.text.Paragraph title = new iTextSharp.text.Paragraph($"Исторические справки по объекту '{objectName}'", boldFont);
                title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                pdfDoc.Add(title);
                pdfDoc.Add(new iTextSharp.text.Chunk("\n"));
                iTextSharp.text.pdf.PdfPTable table = new iTextSharp.text.pdf.PdfPTable(historicalReferences.First().ItemArray.Length);
                table.WidthPercentage = 100;
                string[] headers = { "№ Истории", "Название объекта", "ФИО владельца", "Период владения", "Код проекта" };
                foreach (var header in headers)
                {
                    table.AddCell(new iTextSharp.text.Phrase(header, boldFont));
                }
                foreach (var row in historicalReferences)
                {
                    foreach (var cell in row.ItemArray)
                    {
                        table.AddCell(new iTextSharp.text.Phrase(cell.ToString(), normalFont));
                    }
                }
                pdfDoc.Add(table);
                pdfDoc.Close();
                MessageBox.Show("Отчёт успешно сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    insertCmd.Parameters.AddWithValue("@tablename", "historical_references");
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
                FillDataGridView();
            }
            else
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    string filterSql = @"
            SELECT 
                hr.history_number AS '№ Истории',
                o.name_objects AS 'Название объекта',
                ow.full_name_owners AS 'ФИО владельца',
                hr.ownership_period AS 'Период владения',
                hr.project_code AS 'Код проекта'
            FROM 
                historical_references hr
            INNER JOIN 
                objects o ON hr.cadastral_number_objects = o.cadastral_number_objects
            INNER JOIN 
                owners ow ON hr.owner_inn = ow.inn_owners
            WHERE 
                o.name_objects LIKE '%' + @searchTerm + '%' OR
                ow.full_name_owners LIKE '%' + @searchTerm + '%' OR
                hr.project_code LIKE '%' + @searchTerm + '%';";
                    using (SqlCommand cmd = new SqlCommand(filterSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@searchTerm", searchTerm);
                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable filteredData = new DataTable();
                            adapter.Fill(filteredData);
                            dataGridView1.DataSource = filteredData;
                            foreach (DataGridViewColumn col in dataGridView1.Columns)
                            {
                                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                            }
                        }
                    }
                }
            }
        }
        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            ApplyFilter(txtSearch.Text.Trim());
        }
        private void btnGeneratePDF_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string objectName = selectedRow.Cells["Название объекта"].Value?.ToString() ?? "";
                if (!string.IsNullOrWhiteSpace(objectName))
                {
                    GeneratePdfReport(objectName);
                }
                else
                {
                    MessageBox.Show("Объект не найден или не указан.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Необходимо выбрать строку в таблице.", "Выбор объекта", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        private void button4_Click_1(object sender, EventArgs e)
        {
            string requestDescription = $"Изменить исторические данные объекта '{txtObjectName.Text}', владельцу '{txtOwnerFullName.Text}'. Период владения: {dtpStartOwnership.Value.ToShortDateString()} - {dtpEndOwnership.Value.ToShortDateString()}";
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
            if (dtpStartOwnership.Value == default(DateTime))
            {
                MessageBox.Show("Дата начала владения должна быть указана.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(txtObjectName.Text.Trim()) ||
                string.IsNullOrEmpty(txtOwnerFullName.Text.Trim()) ||
                string.IsNullOrEmpty(txtProjectName.Text.Trim()))
            {
                MessageBox.Show("Заполните все поля: наименование объекта, владелец и название проекта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string period;
            if (dtpEndOwnership.Checked == false)
            {
                period = $"{dtpStartOwnership.Value.Date.ToShortDateString()} - ";
            }
            else
            {
                period = $"{dtpStartOwnership.Value.Date.ToShortDateString()} - {dtpEndOwnership.Value.Date.ToShortDateString()}";
            }
            AddHistoricalReference(
                txtObjectName.Text.Trim(),
                txtOwnerFullName.Text.Trim(),
                period,
                txtProjectName.Text.Trim());
            FillDataGridView();
            panel1.Visible = false;
        }
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}