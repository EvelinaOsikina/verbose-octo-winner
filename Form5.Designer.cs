namespace CulturalHeriitage
{
    partial class Form5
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
            maskedConstructionYear = new MaskedTextBox();
            label4 = new Label();
            label3 = new Label();
            textAddress = new TextBox();
            maskedCadastreNumber = new MaskedTextBox();
            label2 = new Label();
            label1 = new Label();
            textName = new TextBox();
            button2 = new Button();
            button3 = new Button();
            RequestEdit = new Button();
            button1 = new Button();
            txtSearch = new TextBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.BackgroundColor = Color.SeaShell;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 54);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(923, 387);
            dataGridView1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(maskedConstructionYear);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(textAddress);
            panel1.Controls.Add(maskedCadastreNumber);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textName);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button3);
            panel1.Location = new Point(959, 54);
            panel1.Name = "panel1";
            panel1.Size = new Size(336, 387);
            panel1.TabIndex = 1;
            // 
            // maskedConstructionYear
            // 
            maskedConstructionYear.BackColor = Color.SeaShell;
            maskedConstructionYear.Location = new Point(13, 264);
            maskedConstructionYear.Name = "maskedConstructionYear";
            maskedConstructionYear.Size = new Size(272, 27);
            maskedConstructionYear.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(13, 241);
            label4.Name = "label4";
            label4.Size = new Size(179, 19);
            label4.TabIndex = 11;
            label4.Text = "Введите год постройки:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(13, 170);
            label3.Name = "label3";
            label3.Size = new Size(178, 19);
            label3.TabIndex = 10;
            label3.Text = "Введите адрес объекта:";
            // 
            // textAddress
            // 
            textAddress.BackColor = Color.SeaShell;
            textAddress.Location = new Point(13, 193);
            textAddress.Name = "textAddress";
            textAddress.Size = new Size(272, 27);
            textAddress.TabIndex = 6;
            // 
            // maskedCadastreNumber
            // 
            maskedCadastreNumber.BackColor = Color.SeaShell;
            maskedCadastreNumber.Location = new Point(13, 45);
            maskedCadastreNumber.Name = "maskedCadastreNumber";
            maskedCadastreNumber.Size = new Size(272, 27);
            maskedCadastreNumber.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(13, 102);
            label2.Name = "label2";
            label2.Size = new Size(236, 19);
            label2.TabIndex = 8;
            label2.Text = "Введите наименование объекта:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(13, 22);
            label1.Name = "label1";
            label1.Size = new Size(276, 19);
            label1.TabIndex = 7;
            label1.Text = "Введите кадастровый номер объекта:";
            // 
            // textName
            // 
            textName.BackColor = Color.SeaShell;
            textName.Location = new Point(13, 124);
            textName.Name = "textName";
            textName.Size = new Size(272, 27);
            textName.TabIndex = 6;
            // 
            // button2
            // 
            button2.BackColor = Color.SeaShell;
            button2.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(226, 355);
            button2.Name = "button2";
            button2.Size = new Size(107, 29);
            button2.TabIndex = 3;
            button2.Text = "Сохранить";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.SeaShell;
            button3.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.Location = new Point(3, 355);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 4;
            button3.Text = "Отмена";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // RequestEdit
            // 
            RequestEdit.BackColor = Color.SeaShell;
            RequestEdit.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            RequestEdit.Location = new Point(686, 21);
            RequestEdit.Name = "RequestEdit";
            RequestEdit.Size = new Size(249, 29);
            RequestEdit.TabIndex = 5;
            RequestEdit.Text = "Запрос на редактирование";
            RequestEdit.UseVisualStyleBackColor = false;
            RequestEdit.Click += RequestEdit_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.SeaShell;
            button1.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(1050, 23);
            button1.Name = "button1";
            button1.Size = new Size(178, 29);
            button1.TabIndex = 2;
            button1.Text = "Добавить данные";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.SeaShell;
            txtSearch.Location = new Point(80, 21);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(338, 27);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ActiveCaption;
            label5.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(12, 23);
            label5.Name = "label5";
            label5.Size = new Size(62, 20);
            label5.TabIndex = 7;
            label5.Text = "Поиск:";
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1321, 453);
            Controls.Add(label5);
            Controls.Add(txtSearch);
            Controls.Add(button1);
            Controls.Add(panel1);
            Controls.Add(RequestEdit);
            Controls.Add(dataGridView1);
            Name = "Form5";
            Text = "Объекты";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Panel panel1;
        private Button button3;
        private Button RequestEdit;
        private Button button1;
        private Button button2;
        private TextBox textName;
        private Label label2;
        private Label label1;
        private MaskedTextBox maskedCadastreNumber;
        private Label label3;
        private TextBox textAddress;
        private MaskedTextBox maskedConstructionYear;
        private Label label4;
        private TextBox txtSearch;
        private Label label5;
    }
}