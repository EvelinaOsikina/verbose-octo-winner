namespace CulturalHeriitage
{
    partial class Form10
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
            txtOwnerFullName = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtProjectName = new TextBox();
            label1 = new Label();
            txtObjectName = new TextBox();
            dtpEndOwnership = new DateTimePicker();
            dtpStartOwnership = new DateTimePicker();
            button4 = new Button();
            txtSearch = new TextBox();
            btnGeneratePDF = new Button();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.SeaShell;
            button1.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(1082, 14);
            button1.Name = "button1";
            button1.Size = new Size(150, 29);
            button1.TabIndex = 0;
            button1.Text = "Добавить данные";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.BackColor = Color.SeaShell;
            button2.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(163, 343);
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
            button3.Location = new Point(0, 343);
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
            dataGridView1.Location = new Point(12, 49);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(989, 392);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(txtOwnerFullName);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtProjectName);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtObjectName);
            panel1.Controls.Add(dtpEndOwnership);
            panel1.Controls.Add(dtpStartOwnership);
            panel1.Location = new Point(1022, 64);
            panel1.Name = "panel1";
            panel1.Size = new Size(271, 377);
            panel1.TabIndex = 4;
            // 
            // txtOwnerFullName
            // 
            txtOwnerFullName.BackColor = Color.SeaShell;
            txtOwnerFullName.Location = new Point(4, 96);
            txtOwnerFullName.Name = "txtOwnerFullName";
            txtOwnerFullName.Size = new Size(236, 27);
            txtOwnerFullName.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(3, 73);
            label5.Name = "label5";
            label5.Size = new Size(214, 19);
            label5.TabIndex = 11;
            label5.Text = "Введите ФИО собственника:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(3, 201);
            label4.Name = "label4";
            label4.Size = new Size(125, 19);
            label4.TabIndex = 10;
            label4.Text = "Конец владения:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(3, 136);
            label3.Name = "label3";
            label3.Size = new Size(133, 19);
            label3.TabIndex = 9;
            label3.Text = "Начало владения:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(3, 264);
            label2.Name = "label2";
            label2.Size = new Size(261, 19);
            label2.TabIndex = 8;
            label2.Text = "Наименование последнего проекта:";
            // 
            // txtProjectName
            // 
            txtProjectName.BackColor = Color.SeaShell;
            txtProjectName.Location = new Point(4, 286);
            txtProjectName.Name = "txtProjectName";
            txtProjectName.Size = new Size(236, 27);
            txtProjectName.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(3, 9);
            label1.Name = "label1";
            label1.Size = new Size(236, 19);
            label1.TabIndex = 7;
            label1.Text = "Введите наименование объекта:";
            // 
            // txtObjectName
            // 
            txtObjectName.BackColor = Color.SeaShell;
            txtObjectName.Location = new Point(3, 32);
            txtObjectName.Name = "txtObjectName";
            txtObjectName.Size = new Size(237, 27);
            txtObjectName.TabIndex = 2;
            // 
            // dtpEndOwnership
            // 
            dtpEndOwnership.CalendarFont = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dtpEndOwnership.Location = new Point(4, 224);
            dtpEndOwnership.Name = "dtpEndOwnership";
            dtpEndOwnership.Size = new Size(235, 27);
            dtpEndOwnership.TabIndex = 1;
            // 
            // dtpStartOwnership
            // 
            dtpStartOwnership.CalendarFont = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dtpStartOwnership.Location = new Point(4, 158);
            dtpStartOwnership.Name = "dtpStartOwnership";
            dtpStartOwnership.Size = new Size(235, 27);
            dtpStartOwnership.TabIndex = 0;
            // 
            // button4
            // 
            button4.BackColor = Color.SeaShell;
            button4.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button4.Location = new Point(766, 14);
            button4.Name = "button4";
            button4.Size = new Size(235, 29);
            button4.TabIndex = 5;
            button4.Text = "Запрос на редактирование";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click_1;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.SeaShell;
            txtSearch.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtSearch.Location = new Point(77, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(347, 28);
            txtSearch.TabIndex = 12;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // btnGeneratePDF
            // 
            btnGeneratePDF.BackColor = Color.SeaShell;
            btnGeneratePDF.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnGeneratePDF.Location = new Point(503, 14);
            btnGeneratePDF.Name = "btnGeneratePDF";
            btnGeneratePDF.Size = new Size(184, 29);
            btnGeneratePDF.TabIndex = 13;
            btnGeneratePDF.Text = "Сформировать отчет";
            btnGeneratePDF.UseVisualStyleBackColor = false;
            btnGeneratePDF.Click += btnGeneratePDF_Click_1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(12, 19);
            label6.Name = "label6";
            label6.Size = new Size(62, 20);
            label6.TabIndex = 14;
            label6.Text = "Поиск:";
            // 
            // Form10
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1318, 453);
            Controls.Add(label6);
            Controls.Add(btnGeneratePDF);
            Controls.Add(txtSearch);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(button4);
            Name = "Form10";
            Text = "Исторические справки";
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
        private TextBox txtObjectName;
        private DateTimePicker dtpEndOwnership;
        private DateTimePicker dtpStartOwnership;
        private Button button4;
        private TextBox txtProjectName;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtSearch;
        private Button btnGeneratePDF;
        private TextBox txtOwnerFullName;
        private Label label6;
    }
}