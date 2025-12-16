using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using static CulturalHeriitage.Form1;

namespace CulturalHeriitage
{
    public partial class Form11 : Form
    {
        string ConnectionString = "Data Source=CELENA\\SQLEXPRESS;Initial Catalog=Сultural_heritage;Integrated Security=True; TrustServerCertificate=true";
        public Form11()
        {
            InitializeComponent();
            SetupAutocompletion();
            FillDataGridView();
            dataGridView1.Dock = DockStyle.None;
            panel1.Visible = false;
            txtCondition.Items.AddRange(new[]
            {
                "Отличное",
                "Хорошее (есть недостатки)",
                "Удовлетворительное (требуется реконструкция)",
                "Неудовлетворительное (требуется ремонт или ликвидация)"
            });
            CheckUserRole();
        }
        private void CheckUserRole()
        {
            if (GlobalStorage.EmployeePosition != "Инженер")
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
            txtEngineerName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtEngineerName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            var engineerNames = FetchUniqueValuesFromColumn("employees", "full_name_employees",
                                                            "WHERE position_id = (SELECT position_id FROM positions WHERE position_name = 'Инженер')");
            AutoCompleteStringCollection engineerNamesCollection = new AutoCompleteStringCollection();
            engineerNamesCollection.AddRange(engineerNames.ToArray());
            txtEngineerName.AutoCompleteCustomSource = engineerNamesCollection;
        }
        private List<string> FetchUniqueValuesFromColumn(string tableName, string columnName, string whereClause = "")
        {
            var resultList = new List<string>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sqlQuery = $"SELECT DISTINCT {columnName} FROM {tableName} {whereClause};";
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
        private void FillDataGridView()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string selectSql = @"
            SELECT 
                ia.act_number AS '№ Акта',
                o.name_objects AS 'Объект',
                ia.objects_condition AS 'Состояние объекта',
                emp.full_name_employees AS 'Инженер'
            FROM 
                inspection_acts ia
            INNER JOIN 
                objects o ON ia.cadastral_number_objects = o.cadastral_number_objects
            INNER JOIN 
                employees emp ON ia.tabel_number_employees = emp.tabel_number_employees;";
                using (SqlCommand cmd = new SqlCommand(selectSql, conn))
                {
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            row.Height = row.GetPreferredHeight(
                                row.Index,
                                DataGridViewAutoSizeRowMode.AllCellsExceptHeader,
                                true
                            );
                        }
                    }
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
        }
        private void AddInspectionAct(string actNumber, string objectName, string condition, string engineerName)
        {
            try
            {
                string cadastralNumberObjects = GetCadastralNumberForObject(objectName);
                int employeeID = GetEmployeeIdForName(engineerName);

                if (string.IsNullOrEmpty(cadastralNumberObjects) || employeeID <= 0)
                {
                    MessageBox.Show("Объект или инженер не найдены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    string insertSql = @"
                INSERT INTO inspection_acts (
                    act_number, cadastral_number_objects, objects_condition, tabel_number_employees
                ) VALUES (
                    @actNumber, @cadastralNumberObjects, @condition, @employeeID
                );";
                    using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@actNumber", actNumber);
                        insertCmd.Parameters.AddWithValue("@cadastralNumberObjects", cadastralNumberObjects);
                        insertCmd.Parameters.AddWithValue("@condition", condition);
                        insertCmd.Parameters.AddWithValue("@employeeID", employeeID);
                        conn.Open();
                        int rowsAffected = insertCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Акт успешно добавлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Ничего не изменилось в базе данных.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления акта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string GetCadastralNumberForObject(string objectName)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sqlQuery = "SELECT TOP 1 cadastral_number_objects FROM objects WHERE name_objects=@objectName;";
                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@objectName", objectName);
                    conn.Open();
                    return cmd.ExecuteScalar()?.ToString();
                }
            }
        }
        private int GetEmployeeIdForName(string engineerName)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sqlQuery = "SELECT TOP 1 tabel_number_employees FROM employees WHERE full_name_employees=@engineerName;";
                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@engineerName", engineerName);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
        private string GenerateNextActNumber()
        {
            int nextNumber = 1;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sqlQuery = @"SELECT ISNULL(MAX(CAST(RIGHT(act_number, 2) AS INT)), 0) + 1 FROM inspection_acts;";
                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    conn.Open();
                    object maxResult = cmd.ExecuteScalar();
                    if (maxResult != DBNull.Value && maxResult is int currentMax)
                    {
                        nextNumber = currentMax;
                    }
                }
            }
            return $"36{nextNumber:D2}";
        }
        private void txtCondition_SelectedIndexChanged(object sender, EventArgs e)
        {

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
                    insertCmd.Parameters.AddWithValue("@tablename", "inspection_acts");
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
        private void GeneratePdfReport(DataGridViewRow selectedRow)
        {
            SaveFileDialog saveDlg = new SaveFileDialog
            {
                Filter = "Документы PDF (*.pdf)|*.pdf",
                DefaultExt = ".pdf",
                Title = "Сохранить отчет",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                FileName = "отчет_актыОсмотра.pdf"
            };
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                string objectName = selectedRow.Cells["Объект"].Value?.ToString() ?? "";
                List<DataRow> actsOfSelectedObject = GetInspectionsByObject(objectName);
                if (actsOfSelectedObject.Count == 0)
                {
                    MessageBox.Show("Нет данных для выбранного объекта.", "Отчет пуст", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                BaseFont baseFont = BaseFont.CreateFont(@"C:\Windows\Fonts\arial.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                iTextSharp.text.Font normalFont = new iTextSharp.text.Font(baseFont, 12);
                iTextSharp.text.Font boldFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.BOLD);
                Document pdfDoc = new Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 0f);
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, new FileStream(saveDlg.FileName, FileMode.Create));
                pdfDoc.Open();
                Paragraph title = new Paragraph($"Отчет по актам осмотра объекта '{objectName}'", boldFont);
                title.Alignment = Element.ALIGN_CENTER;
                pdfDoc.Add(title);
                pdfDoc.Add(new Chunk("\n"));
                PdfPTable table = new PdfPTable(actsOfSelectedObject.First().ItemArray.Length);
                table.WidthPercentage = 100;
                string[] headers = { "№ Акта", "Объект", "Состояние объекта", "Инженер" };
                foreach (var header in headers)
                {
                    table.AddCell(new Phrase(header, boldFont));
                }
                foreach (var row in actsOfSelectedObject)
                {
                    foreach (var cell in row.ItemArray)
                    {
                        table.AddCell(new Phrase(cell.ToString(), normalFont));
                    }
                }
                pdfDoc.Add(table);
                pdfDoc.Close();
                MessageBox.Show("Отчёт успешно сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private List<DataRow> GetInspectionsByObject(string objectName)
        {
            List<DataRow> inspections = new List<DataRow>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string selectSql = @"
        SELECT 
            ia.act_number AS '№ Акта',
            o.name_objects AS 'Объект',
            ia.objects_condition AS 'Состояние объекта',
            emp.full_name_employees AS 'Инженер'
        FROM 
            inspection_acts ia
        INNER JOIN 
            objects o ON ia.cadastral_number_objects = o.cadastral_number_objects
        INNER JOIN 
            employees emp ON ia.tabel_number_employees = emp.tabel_number_employees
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
                        foreach (DataRow row in dt.Rows)
                        {
                            inspections.Add(row);
                        }
                    }
                }
            }
            return inspections;
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter(txtSearch.Text.Trim());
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
                ia.act_number AS '№ Акта',
                o.name_objects AS 'Объект',
                ia.objects_condition AS 'Состояние объекта',
                emp.full_name_employees AS 'Инженер'
            FROM 
                inspection_acts ia
            INNER JOIN 
                objects o ON ia.cadastral_number_objects = o.cadastral_number_objects
            INNER JOIN 
                employees emp ON ia.tabel_number_employees = emp.tabel_number_employees
            WHERE 
                o.name_objects LIKE '%' + @searchTerm + '%' OR
                emp.full_name_employees LIKE '%' + @searchTerm + '%' OR
                ia.objects_condition LIKE '%' + @searchTerm + '%';";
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
        private void btnGeneratePDF_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                GeneratePdfReport(selectedRow);
            }
            else
            {
                MessageBox.Show("Необходимо выбрать строку в таблице.", "Выбор объекта", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        private void buttonSendRequest_Click_1(object sender, EventArgs e)
        {
            string requestDescription = $"Изменить акт осмотра объекта '{txtObjectName.Text}' инженером '{txtEngineerName.Text}'. Текущее состояние объекта: {txtCondition.SelectedItem}";
            SaveEditRequest(requestDescription);
            MessageBox.Show("Ваш запрос успешно отправлен администратору.", "Подтверждение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            panel1.Visible = true;
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtObjectName.Text.Trim()) ||
                string.IsNullOrEmpty(txtCondition.SelectedItem?.ToString()) ||
                string.IsNullOrEmpty(txtEngineerName.Text.Trim()))
            {
                MessageBox.Show("Заполните все необходимые поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string condition = txtCondition.SelectedItem.ToString();
            string actNumber = GenerateNextActNumber();
            AddInspectionAct(actNumber, txtObjectName.Text.Trim(), condition, txtEngineerName.Text.Trim());
            FillDataGridView();
            panel1.Visible = false;
        }
        private void button3_Click_1(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void txtObjectName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}