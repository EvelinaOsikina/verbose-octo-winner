namespace CulturalHeriitage
{
    partial class Form11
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
            txtCondition = new ComboBox();
            txtEngineerName = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtObjectName = new TextBox();
            buttonSendRequest = new Button();
            btnGeneratePDF = new Button();
            txtSearch = new TextBox();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.BackgroundColor = Color.SeaShell;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 57);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1003, 394);
            dataGridView1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.SeaShell;
            button1.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(1099, 22);
            button1.Name = "button1";
            button1.Size = new Size(158, 29);
            button1.TabIndex = 1;
            button1.Text = "Добавить данные";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.BackColor = Color.SeaShell;
            button2.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(161, 244);
            button2.Name = "button2";
            button2.Size = new Size(110, 29);
            button2.TabIndex = 2;
            button2.Text = "Сохранить";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // button3
            // 
            button3.BackColor = Color.SeaShell;
            button3.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.Location = new Point(3, 244);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 3;
            button3.Text = "Отмена";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click_1;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(txtCondition);
            panel1.Controls.Add(txtEngineerName);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtObjectName);
            panel1.Location = new Point(1032, 111);
            panel1.Name = "panel1";
            panel1.Size = new Size(274, 277);
            panel1.TabIndex = 4;
            // 
            // txtCondition
            // 
            txtCondition.BackColor = Color.SeaShell;
            txtCondition.FormattingEnabled = true;
            txtCondition.Location = new Point(8, 178);
            txtCondition.Name = "txtCondition";
            txtCondition.Size = new Size(232, 28);
            txtCondition.TabIndex = 2;
            // 
            // txtEngineerName
            // 
            txtEngineerName.BackColor = Color.SeaShell;
            txtEngineerName.Location = new Point(8, 106);
            txtEngineerName.Name = "txtEngineerName";
            txtEngineerName.Size = new Size(232, 27);
            txtEngineerName.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(8, 156);
            label3.Name = "label3";
            label3.Size = new Size(222, 19);
            label3.TabIndex = 7;
            label3.Text = "Выберите состояние объекта:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(8, 83);
            label2.Name = "label2";
            label2.Size = new Size(225, 19);
            label2.TabIndex = 6;
            label2.Text = "Введите ФИО проверяющего:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(8, 18);
            label1.Name = "label1";
            label1.Size = new Size(236, 19);
            label1.TabIndex = 5;
            label1.Text = "Введите наименование объекта:";
            // 
            // txtObjectName
            // 
            txtObjectName.BackColor = Color.SeaShell;
            txtObjectName.Location = new Point(8, 40);
            txtObjectName.Name = "txtObjectName";
            txtObjectName.Size = new Size(232, 27);
            txtObjectName.TabIndex = 0;
            txtObjectName.TextChanged += txtObjectName_TextChanged;
            // 
            // buttonSendRequest
            // 
            buttonSendRequest.BackColor = Color.SeaShell;
            buttonSendRequest.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSendRequest.Location = new Point(766, 22);
            buttonSendRequest.Name = "buttonSendRequest";
            buttonSendRequest.Size = new Size(249, 29);
            buttonSendRequest.TabIndex = 3;
            buttonSendRequest.Text = "Запрос на редактирование";
            buttonSendRequest.UseVisualStyleBackColor = false;
            buttonSendRequest.Click += buttonSendRequest_Click_1;
            // 
            // btnGeneratePDF
            // 
            btnGeneratePDF.BackColor = Color.SeaShell;
            btnGeneratePDF.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnGeneratePDF.Location = new Point(482, 22);
            btnGeneratePDF.Name = "btnGeneratePDF";
            btnGeneratePDF.Size = new Size(190, 29);
            btnGeneratePDF.TabIndex = 4;
            btnGeneratePDF.Text = "Сформировать отчет";
            btnGeneratePDF.UseVisualStyleBackColor = false;
            btnGeneratePDF.Click += btnGeneratePDF_Click_1;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.SeaShell;
            txtSearch.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtSearch.Location = new Point(80, 22);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(314, 28);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(12, 26);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 9;
            label4.Text = "Поиск:";
            // 
            // Form11
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1318, 463);
            Controls.Add(label4);
            Controls.Add(txtSearch);
            Controls.Add(panel1);
            Controls.Add(buttonSendRequest);
            Controls.Add(btnGeneratePDF);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "Form11";
            Text = "Акты проверок";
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
        private ComboBox txtCondition;
        private TextBox txtEngineerName;
        private TextBox txtObjectName;
        private Button buttonSendRequest;
        private Button btnGeneratePDF;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtSearch;
        private Label label4;
    }
}