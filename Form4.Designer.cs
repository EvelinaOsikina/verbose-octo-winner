namespace CulturalHeriitage
{
    partial class Form4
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
            cmbPosition = new ComboBox();
            cmbEmployeeNames = new ComboBox();
            txtEmployeeTabNum = new TextBox();
            txtPassword = new TextBox();
            btnAddUser = new Button();
            btnOpenNotifications = new Button();
            dgvUsers = new DataGridView();
            btnDeleteUser = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtLogin = new TextBox();
            panel1 = new Panel();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // cmbPosition
            // 
            cmbPosition.BackColor = Color.SeaShell;
            cmbPosition.FormattingEnabled = true;
            cmbPosition.Location = new Point(935, 216);
            cmbPosition.Name = "cmbPosition";
            cmbPosition.Size = new Size(258, 28);
            cmbPosition.TabIndex = 0;
            cmbPosition.SelectedIndexChanged += cmbPosition_SelectedIndexChanged;
            // 
            // cmbEmployeeNames
            // 
            cmbEmployeeNames.BackColor = Color.SeaShell;
            cmbEmployeeNames.FormattingEnabled = true;
            cmbEmployeeNames.Location = new Point(934, 103);
            cmbEmployeeNames.Name = "cmbEmployeeNames";
            cmbEmployeeNames.Size = new Size(259, 28);
            cmbEmployeeNames.TabIndex = 1;
            cmbEmployeeNames.SelectedIndexChanged += cmbEmployeeNames_SelectedIndexChanged_1;
            // 
            // txtEmployeeTabNum
            // 
            txtEmployeeTabNum.BackColor = Color.SeaShell;
            txtEmployeeTabNum.Location = new Point(935, 137);
            txtEmployeeTabNum.Name = "txtEmployeeTabNum";
            txtEmployeeTabNum.Size = new Size(258, 27);
            txtEmployeeTabNum.TabIndex = 2;
            txtEmployeeTabNum.TextChanged += txtEmployeeTabNum_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.SeaShell;
            txtPassword.Location = new Point(935, 358);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(258, 27);
            txtPassword.TabIndex = 3;
            // 
            // btnAddUser
            // 
            btnAddUser.BackColor = Color.SeaShell;
            btnAddUser.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnAddUser.Location = new Point(1110, 410);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(94, 29);
            btnAddUser.TabIndex = 4;
            btnAddUser.Text = "Добавить";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click_1;
            // 
            // btnOpenNotifications
            // 
            btnOpenNotifications.BackColor = Color.SeaShell;
            btnOpenNotifications.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnOpenNotifications.Location = new Point(1231, 22);
            btnOpenNotifications.Name = "btnOpenNotifications";
            btnOpenNotifications.Size = new Size(94, 29);
            btnOpenNotifications.TabIndex = 5;
            btnOpenNotifications.Text = "Запросы";
            btnOpenNotifications.UseVisualStyleBackColor = false;
            btnOpenNotifications.Click += btnOpenNotifications_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToOrderColumns = true;
            dgvUsers.BackgroundColor = Color.SeaShell;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(12, 12);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.Size = new Size(859, 440);
            dgvUsers.TabIndex = 6;
            dgvUsers.CellContentClick += dgvUsers_CellContentClick;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.BackColor = Color.SeaShell;
            btnDeleteUser.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnDeleteUser.Location = new Point(932, 410);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(94, 29);
            btnDeleteUser.TabIndex = 7;
            btnDeleteUser.Text = "Удалить";
            btnDeleteUser.UseVisualStyleBackColor = false;
            btnDeleteUser.Click += btnDeleteUser_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.GradientActiveCaption;
            label1.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(935, 193);
            label1.Name = "label1";
            label1.Size = new Size(269, 20);
            label1.TabIndex = 8;
            label1.Text = "Выберите должность сотрудника:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.GradientActiveCaption;
            label2.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(932, 79);
            label2.Name = "label2";
            label2.Size = new Size(182, 20);
            label2.TabIndex = 9;
            label2.Text = "Выберите сотрудника:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.GradientActiveCaption;
            label3.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(932, 335);
            label3.Name = "label3";
            label3.Size = new Size(166, 20);
            label3.TabIndex = 10;
            label3.Text = "Придумайте пароль:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.GradientActiveCaption;
            label4.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(935, 267);
            label4.Name = "label4";
            label4.Size = new Size(158, 20);
            label4.TabIndex = 11;
            label4.Text = "Придумайте логин:";
            // 
            // txtLogin
            // 
            txtLogin.BackColor = Color.SeaShell;
            txtLogin.Location = new Point(933, 290);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(260, 27);
            txtLogin.TabIndex = 12;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Location = new Point(916, 53);
            panel1.Name = "panel1";
            panel1.Size = new Size(293, 399);
            panel1.TabIndex = 13;
            // 
            // button1
            // 
            button1.BackColor = Color.SeaShell;
            button1.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(1231, 423);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 14;
            button1.Text = "Выход";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1337, 467);
            Controls.Add(button1);
            Controls.Add(txtLogin);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDeleteUser);
            Controls.Add(dgvUsers);
            Controls.Add(btnOpenNotifications);
            Controls.Add(btnAddUser);
            Controls.Add(txtPassword);
            Controls.Add(txtEmployeeTabNum);
            Controls.Add(cmbEmployeeNames);
            Controls.Add(cmbPosition);
            Controls.Add(panel1);
            Name = "Form4";
            Text = "Форма администратора";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbPosition;
        private ComboBox cmbEmployeeNames;
        private TextBox txtEmployeeTabNum;
        private TextBox txtPassword;
        private Button btnAddUser;
        private Button btnOpenNotifications;
        private DataGridView dgvUsers;
        private Button btnDeleteUser;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtLogin;
        private Panel panel1;
        private Button button1;
    }
}