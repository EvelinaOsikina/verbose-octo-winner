namespace CulturalHeriitage
{
    partial class Form7
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            panel1 = new Panel();
            textTabNumber = new TextBox();
            label5 = new Label();
            maskedPhone = new MaskedTextBox();
            label1 = new Label();
            label2 = new Label();
            textFullName = new TextBox();
            dateBirthDate = new DateTimePicker();
            label3 = new Label();
            label4 = new Label();
            comboPosition = new ComboBox();
            buttonSendRequest = new Button();
            txtSearch = new TextBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.BackgroundColor = Color.SeaShell;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 59);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(986, 392);
            dataGridView1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.SeaShell;
            button1.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(1099, 24);
            button1.Name = "button1";
            button1.Size = new Size(158, 29);
            button1.TabIndex = 1;
            button1.Text = "Добавить данные";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.SeaShell;
            button2.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(168, 360);
            button2.Name = "button2";
            button2.Size = new Size(107, 29);
            button2.TabIndex = 2;
            button2.Text = "Сохранить";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.SeaShell;
            button3.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.Location = new Point(3, 363);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 3;
            button3.Text = "Отмена";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(textTabNumber);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(maskedPhone);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textFullName);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(dateBirthDate);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(comboPosition);
            panel1.Location = new Point(1030, 59);
            panel1.Name = "panel1";
            panel1.Size = new Size(282, 392);
            panel1.TabIndex = 4;
            // 
            // textTabNumber
            // 
            textTabNumber.BackColor = Color.SeaShell;
            textTabNumber.Location = new Point(12, 40);
            textTabNumber.Name = "textTabNumber";
            textTabNumber.Size = new Size(223, 27);
            textTabNumber.TabIndex = 16;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(12, 78);
            label5.Name = "label5";
            label5.Size = new Size(197, 19);
            label5.TabIndex = 13;
            label5.Text = "Введите ФИО сотрудника:";
            // 
            // maskedPhone
            // 
            maskedPhone.BackColor = Color.SeaShell;
            maskedPhone.Location = new Point(12, 293);
            maskedPhone.Name = "maskedPhone";
            maskedPhone.Size = new Size(223, 27);
            maskedPhone.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(12, 17);
            label1.Name = "label1";
            label1.Size = new Size(221, 19);
            label1.TabIndex = 9;
            label1.Text = "Табельный номер сотрудника:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(12, 270);
            label2.Name = "label2";
            label2.Size = new Size(215, 19);
            label2.TabIndex = 10;
            label2.Text = "Номер телефона сотрудника:";
            // 
            // textFullName
            // 
            textFullName.BackColor = Color.SeaShell;
            textFullName.Location = new Point(12, 101);
            textFullName.Name = "textFullName";
            textFullName.Size = new Size(223, 27);
            textFullName.TabIndex = 5;
            // 
            // dateBirthDate
            // 
            dateBirthDate.CalendarMonthBackground = Color.SeaShell;
            dateBirthDate.CalendarTitleBackColor = Color.SeaShell;
            dateBirthDate.CalendarTrailingForeColor = SystemColors.ButtonShadow;
            dateBirthDate.Cursor = Cursors.SizeNWSE;
            dateBirthDate.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dateBirthDate.Location = new Point(12, 167);
            dateBirthDate.Name = "dateBirthDate";
            dateBirthDate.Size = new Size(223, 27);
            dateBirthDate.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(12, 206);
            label3.Name = "label3";
            label3.Size = new Size(165, 19);
            label3.TabIndex = 11;
            label3.Text = "Выберите должность:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(12, 144);
            label4.Name = "label4";
            label4.Size = new Size(203, 19);
            label4.TabIndex = 12;
            label4.Text = "Дата рождения сотрудника:";
            // 
            // comboPosition
            // 
            comboPosition.BackColor = Color.SeaShell;
            comboPosition.FormattingEnabled = true;
            comboPosition.Location = new Point(12, 229);
            comboPosition.Name = "comboPosition";
            comboPosition.Size = new Size(223, 28);
            comboPosition.TabIndex = 7;
            // 
            // buttonSendRequest
            // 
            buttonSendRequest.BackColor = Color.SeaShell;
            buttonSendRequest.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSendRequest.Location = new Point(775, 24);
            buttonSendRequest.Name = "buttonSendRequest";
            buttonSendRequest.Size = new Size(223, 29);
            buttonSendRequest.TabIndex = 14;
            buttonSendRequest.Text = "Запрос на редактирование";
            buttonSendRequest.UseVisualStyleBackColor = false;
            buttonSendRequest.Click += buttonSendRequest_Click_1;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.SeaShell;
            txtSearch.Location = new Point(82, 24);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(356, 27);
            txtSearch.TabIndex = 16;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(12, 27);
            label6.Name = "label6";
            label6.Size = new Size(62, 20);
            label6.TabIndex = 17;
            label6.Text = "Поиск:";
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1324, 463);
            Controls.Add(label6);
            Controls.Add(txtSearch);
            Controls.Add(buttonSendRequest);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "Form7";
            Text = "Сотрудники";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Panel panel1;
        private TextBox textFullName;
        private ComboBox comboPosition;
        private DateTimePicker dateBirthDate;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button buttonSendRequest;
        private MaskedTextBox maskedPhone;
        private TextBox txtSearch;
        private TextBox textTabNumber;
        private Label label6;
    }
}