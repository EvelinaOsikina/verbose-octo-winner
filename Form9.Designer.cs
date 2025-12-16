namespace CulturalHeriitage
{
    partial class Form9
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            comboBox1 = new ComboBox();
            label1 = new Label();
            dateEnd = new DateTimePicker();
            textFullNameEmployees = new TextBox();
            dateStart = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtSearch = new TextBox();
            buttonSendRequest = new Button();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.SeaShell;
            button1.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(1086, 24);
            button1.Name = "button1";
            button1.Size = new Size(162, 29);
            button1.TabIndex = 0;
            button1.Text = "Добавить данные";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.BackColor = Color.SeaShell;
            button2.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(166, 312);
            button2.Name = "button2";
            button2.Size = new Size(105, 29);
            button2.TabIndex = 1;
            button2.Text = "Сохранить";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // button3
            // 
            button3.BackColor = Color.SeaShell;
            button3.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.Location = new Point(3, 312);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 2;
            button3.Text = "Отмена";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click_1;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.BackgroundColor = Color.SeaShell;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 59);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(996, 383);
            dataGridView1.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dateEnd);
            panel1.Controls.Add(textFullNameEmployees);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(dateStart);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(1030, 78);
            panel1.Name = "panel1";
            panel1.Size = new Size(274, 344);
            panel1.TabIndex = 4;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.SeaShell;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(3, 39);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(247, 28);
            comboBox1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(3, 16);
            label1.Name = "label1";
            label1.Size = new Size(138, 19);
            label1.TabIndex = 5;
            label1.Text = "Выберите объект:";
            // 
            // dateEnd
            // 
            dateEnd.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dateEnd.Location = new Point(3, 175);
            dateEnd.Name = "dateEnd";
            dateEnd.Size = new Size(247, 27);
            dateEnd.TabIndex = 1;
            // 
            // textFullNameEmployees
            // 
            textFullNameEmployees.BackColor = Color.SeaShell;
            textFullNameEmployees.Location = new Point(3, 248);
            textFullNameEmployees.Name = "textFullNameEmployees";
            textFullNameEmployees.Size = new Size(247, 27);
            textFullNameEmployees.TabIndex = 3;
            // 
            // dateStart
            // 
            dateStart.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dateStart.Location = new Point(3, 109);
            dateStart.Name = "dateStart";
            dateStart.Size = new Size(247, 27);
            dateStart.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(3, 226);
            label2.Name = "label2";
            label2.Size = new Size(134, 19);
            label2.TabIndex = 6;
            label2.Text = "ФИО сотрудника:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(3, 87);
            label3.Name = "label3";
            label3.Size = new Size(124, 19);
            label3.TabIndex = 7;
            label3.Text = "Начало проекта:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(3, 153);
            label4.Name = "label4";
            label4.Size = new Size(116, 19);
            label4.TabIndex = 8;
            label4.Text = "Конец проекта:";
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.SeaShell;
            txtSearch.Location = new Point(88, 26);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(343, 27);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // buttonSendRequest
            // 
            buttonSendRequest.BackColor = Color.SeaShell;
            buttonSendRequest.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSendRequest.Location = new Point(775, 24);
            buttonSendRequest.Name = "buttonSendRequest";
            buttonSendRequest.Size = new Size(222, 29);
            buttonSendRequest.TabIndex = 9;
            buttonSendRequest.Text = "Запрос на редактирование";
            buttonSendRequest.UseVisualStyleBackColor = false;
            buttonSendRequest.Click += buttonSendRequest_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(22, 28);
            label5.Name = "label5";
            label5.Size = new Size(62, 20);
            label5.TabIndex = 10;
            label5.Text = "Поиск:";
            // 
            // Form9
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1316, 454);
            Controls.Add(label5);
            Controls.Add(txtSearch);
            Controls.Add(buttonSendRequest);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Name = "Form9";
            Text = "Проекты";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private DataGridView dataGridView1;
        private Panel panel1;
        private DateTimePicker dateEnd;
        private DateTimePicker dateStart;
        private TextBox textFullNameEmployees;
        private ComboBox comboBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtSearch;
        private Button buttonSendRequest;
        private Label label5;
    }
}