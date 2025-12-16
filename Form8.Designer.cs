namespace CulturalHeriitage
{
    partial class Form8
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
            panel1 = new Panel();
            maskedPhone = new MaskedTextBox();
            maskedInn = new MaskedTextBox();
            label3 = new Label();
            fullNameOwners = new TextBox();
            button3 = new Button();
            label1 = new Label();
            button2 = new Button();
            label2 = new Label();
            button1 = new Button();
            txtSearch = new TextBox();
            buttonSendRequest = new Button();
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
            dataGridView1.Location = new Point(12, 56);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1023, 395);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(maskedPhone);
            panel1.Controls.Add(maskedInn);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(fullNameOwners);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(1058, 95);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 300);
            panel1.TabIndex = 1;
            // 
            // maskedPhone
            // 
            maskedPhone.BackColor = Color.SeaShell;
            maskedPhone.Location = new Point(17, 183);
            maskedPhone.Name = "maskedPhone";
            maskedPhone.Size = new Size(213, 27);
            maskedPhone.TabIndex = 10;
            // 
            // maskedInn
            // 
            maskedInn.BackColor = Color.SeaShell;
            maskedInn.Location = new Point(17, 47);
            maskedInn.Name = "maskedInn";
            maskedInn.Size = new Size(214, 27);
            maskedInn.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(17, 160);
            label3.Name = "label3";
            label3.Size = new Size(215, 19);
            label3.TabIndex = 5;
            label3.Text = "Номер телефона сотрудника:";
            // 
            // fullNameOwners
            // 
            fullNameOwners.BackColor = Color.SeaShell;
            fullNameOwners.Location = new Point(17, 114);
            fullNameOwners.Name = "fullNameOwners";
            fullNameOwners.Size = new Size(214, 27);
            fullNameOwners.TabIndex = 6;
            // 
            // button3
            // 
            button3.BackColor = Color.SeaShell;
            button3.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.Location = new Point(3, 268);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 2;
            button3.Text = "Отмена";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(17, 24);
            label1.Name = "label1";
            label1.Size = new Size(213, 19);
            label1.TabIndex = 3;
            label1.Text = "Введите ИНН собственника:";
            // 
            // button2
            // 
            button2.BackColor = Color.SeaShell;
            button2.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(148, 271);
            button2.Name = "button2";
            button2.Size = new Size(99, 29);
            button2.TabIndex = 1;
            button2.Text = "Сохранить";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(17, 92);
            label2.Name = "label2";
            label2.Size = new Size(214, 19);
            label2.TabIndex = 4;
            label2.Text = "Введите ФИО собственника:";
            // 
            // button1
            // 
            button1.BackColor = Color.SeaShell;
            button1.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(1106, 23);
            button1.Name = "button1";
            button1.Size = new Size(156, 29);
            button1.TabIndex = 0;
            button1.Text = "Добавить данные";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.SeaShell;
            txtSearch.Location = new Point(80, 21);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(327, 27);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // buttonSendRequest
            // 
            buttonSendRequest.BackColor = Color.SeaShell;
            buttonSendRequest.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSendRequest.Location = new Point(802, 21);
            buttonSendRequest.Name = "buttonSendRequest";
            buttonSendRequest.Size = new Size(233, 29);
            buttonSendRequest.TabIndex = 8;
            buttonSendRequest.Text = "Запрос на редактирование";
            buttonSendRequest.UseVisualStyleBackColor = false;
            buttonSendRequest.Click += buttonSendRequest_Click_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(12, 27);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 9;
            label4.Text = "Поиск:";
            // 
            // Form8
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1320, 463);
            Controls.Add(label4);
            Controls.Add(panel1);
            Controls.Add(buttonSendRequest);
            Controls.Add(dataGridView1);
            Controls.Add(txtSearch);
            Controls.Add(button1);
            Name = "Form8";
            Text = "Собственники";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Panel panel1;
        private TextBox fullNameOwners;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button button3;
        private Button button2;
        private Button button1;
        private Button buttonSendRequest;
        private TextBox txtSearch;
        private MaskedTextBox maskedInn;
        private MaskedTextBox maskedPhone;
        private Label label4;
    }
}