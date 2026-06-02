namespace EquipmentAccountingSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {

            this.labelUser = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblTechName = new System.Windows.Forms.Label();
            this.txtTechName = new System.Windows.Forms.TextBox();
            this.lblTechType = new System.Windows.Forms.Label();
            this.txtTechType = new System.Windows.Forms.TextBox();
            this.lblTechSerial = new System.Windows.Forms.Label();
            this.txtTechSerial = new System.Windows.Forms.TextBox();
            this.lblTechManufacturer = new System.Windows.Forms.Label();
            this.txtTechManufacturer = new System.Windows.Forms.TextBox();
            this.lblTechYear = new System.Windows.Forms.Label();
            this.txtTechYear = new System.Windows.Forms.TextBox();
            this.btnEditEquipment = new System.Windows.Forms.Button();
            this.btnDeleteEquipment = new System.Windows.Forms.Button();
            this.btnAddEquipment = new System.Windows.Forms.Button();
            this.dgvEquipment = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblEmpName = new System.Windows.Forms.Label();
            this.txtEmpName = new System.Windows.Forms.TextBox();
            this.lblEmpDept = new System.Windows.Forms.Label();
            this.txtEmpDept = new System.Windows.Forms.TextBox();
            this.lblEmpPos = new System.Windows.Forms.Label();
            this.txtEmpPos = new System.Windows.Forms.TextBox();
            this.lblEmpEmail = new System.Windows.Forms.Label();
            this.txtEmpEmail = new System.Windows.Forms.TextBox();
            this.lblEmpPhone = new System.Windows.Forms.Label();
            this.txtEmpPhone = new System.Windows.Forms.TextBox();
            this.btnDeleteEmployee = new System.Windows.Forms.Button();
            this.btnEditEmployee = new System.Windows.Forms.Button();
            this.btnAddEmployee = new System.Windows.Forms.Button();
            this.dgvEmployees = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblCbEquip = new System.Windows.Forms.Label();
            this.cbEquipment = new System.Windows.Forms.ComboBox();
            this.lblCbEmp = new System.Windows.Forms.Label();
            this.cbEmployees = new System.Windows.Forms.ComboBox();
            this.btnReturnTech = new System.Windows.Forms.Button();
            this.btnAssignTech = new System.Windows.Forms.Button();
            this.btnEditAssignment = new System.Windows.Forms.Button();
            this.dgvAssignments = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipment)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignments)).BeginInit();
            this.SuspendLayout();
            // 
            // labelUser
            // 
            this.labelUser.AutoSize = true;
            this.labelUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelUser.Location = new System.Drawing.Point(16, 11);
            this.labelUser.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelUser.Name = "labelUser";
            this.labelUser.Size = new System.Drawing.Size(117, 20);
            this.labelUser.TabIndex = 0;
            this.labelUser.Text = "Користувач: ";
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(0, 35);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1067, 519);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lblTechName);
            this.tabPage1.Controls.Add(this.txtTechName);
            this.tabPage1.Controls.Add(this.lblTechType);
            this.tabPage1.Controls.Add(this.txtTechType);
            this.tabPage1.Controls.Add(this.lblTechSerial);
            this.tabPage1.Controls.Add(this.txtTechSerial);
            this.tabPage1.Controls.Add(this.lblTechManufacturer);
            this.tabPage1.Controls.Add(this.txtTechManufacturer);
            this.tabPage1.Controls.Add(this.lblTechYear);
            this.tabPage1.Controls.Add(this.txtTechYear);
            this.tabPage1.Controls.Add(this.btnEditEquipment);
            this.tabPage1.Controls.Add(this.btnDeleteEquipment);
            this.tabPage1.Controls.Add(this.btnAddEquipment);
            this.tabPage1.Controls.Add(this.dgvEquipment);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1059, 490);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Комп\'ютерна техніка";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblTechName
            // 
            this.lblTechName.AutoSize = true;
            this.lblTechName.Location = new System.Drawing.Point(8, 9);
            this.lblTechName.Name = "lblTechName";
            this.lblTechName.Size = new System.Drawing.Size(52, 16);
            this.lblTechName.TabIndex = 0;
            this.lblTechName.Text = "Назва:";
            // 
            // txtTechName
            // 
            this.txtTechName.Location = new System.Drawing.Point(10, 28);
            this.txtTechName.Name = "txtTechName";
            this.txtTechName.Size = new System.Drawing.Size(130, 22);
            this.txtTechName.TabIndex = 1;
            // 
            // lblTechType
            // 
            this.lblTechType.AutoSize = true;
            this.lblTechType.Location = new System.Drawing.Point(148, 9);
            this.lblTechType.Name = "lblTechType";
            this.lblTechType.Size = new System.Drawing.Size(35, 16);
            this.lblTechType.TabIndex = 2;
            this.lblTechType.Text = "Тип:";
            // 
            // txtTechType
            // 
            this.txtTechType.Location = new System.Drawing.Point(150, 28);
            this.txtTechType.Name = "txtTechType";
            this.txtTechType.Size = new System.Drawing.Size(130, 22);
            this.txtTechType.TabIndex = 3;
            // 
            // lblTechSerial
            // 
            this.lblTechSerial.AutoSize = true;
            this.lblTechSerial.Location = new System.Drawing.Point(288, 9);
            this.lblTechSerial.Name = "lblTechSerial";
            this.lblTechSerial.Size = new System.Drawing.Size(69, 16);
            this.lblTechSerial.TabIndex = 4;
            this.lblTechSerial.Text = "Серійний номер:";
            // 
            // txtTechSerial
            // 
            this.txtTechSerial.Location = new System.Drawing.Point(290, 28);
            this.txtTechSerial.Name = "txtTechSerial";
            this.txtTechSerial.Size = new System.Drawing.Size(130, 22);
            this.txtTechSerial.TabIndex = 5;
            // 
            // lblTechManufacturer
            // 
            this.lblTechManufacturer.AutoSize = true;
            this.lblTechManufacturer.Location = new System.Drawing.Point(428, 9);
            this.lblTechManufacturer.Name = "lblTechManufacturer";
            this.lblTechManufacturer.Size = new System.Drawing.Size(72, 16);
            this.lblTechManufacturer.TabIndex = 10;
            this.lblTechManufacturer.Text = "Виробник:";
            // 
            // txtTechManufacturer
            // 
            this.txtTechManufacturer.Location = new System.Drawing.Point(430, 28);
            this.txtTechManufacturer.Name = "txtTechManufacturer";
            this.txtTechManufacturer.Size = new System.Drawing.Size(130, 22);
            this.txtTechManufacturer.TabIndex = 11;
            // 
            // lblTechYear
            // 
            this.lblTechYear.AutoSize = true;
            this.lblTechYear.Location = new System.Drawing.Point(568, 9);
            this.lblTechYear.Name = "lblTechYear";
            this.lblTechYear.Size = new System.Drawing.Size(85, 16);
            this.lblTechYear.TabIndex = 12;
            this.lblTechYear.Text = "Рік випуску:";
            // 
            // txtTechYear
            // 
            this.txtTechYear.Location = new System.Drawing.Point(570, 28);
            this.txtTechYear.Name = "txtTechYear";
            this.txtTechYear.Size = new System.Drawing.Size(80, 22);
            this.txtTechYear.TabIndex = 13;
            // 
            // btnEditEquipment
            // 
            this.btnEditEquipment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditEquipment.Location = new System.Drawing.Point(842, 27);
            this.btnEditEquipment.Name = "btnEditEquipment";
            this.btnEditEquipment.Size = new System.Drawing.Size(100, 24);
            this.btnEditEquipment.TabIndex = 6;
            this.btnEditEquipment.Text = "Редагувати";
            this.btnEditEquipment.UseVisualStyleBackColor = true;
            // 
            // btnDeleteEquipment
            // 
            this.btnDeleteEquipment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteEquipment.Location = new System.Drawing.Point(952, 27);
            this.btnDeleteEquipment.Name = "btnDeleteEquipment";
            this.btnDeleteEquipment.Size = new System.Drawing.Size(100, 24);
            this.btnDeleteEquipment.TabIndex = 7;
            this.btnDeleteEquipment.Text = "Видалити";
            this.btnDeleteEquipment.UseVisualStyleBackColor = true;
            // 
            // btnAddEquipment
            // 
            this.btnAddEquipment.Location = new System.Drawing.Point(660, 27);
            this.btnAddEquipment.Name = "btnAddEquipment";
            this.btnAddEquipment.Size = new System.Drawing.Size(100, 24);
            this.btnAddEquipment.TabIndex = 8;
            this.btnAddEquipment.Text = "Додати";
            this.btnAddEquipment.UseVisualStyleBackColor = true;
            // 
            // dgvEquipment
            // 
            this.dgvEquipment.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEquipment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEquipment.Location = new System.Drawing.Point(3, 60);
            this.dgvEquipment.Name = "dgvEquipment";
            this.dgvEquipment.RowHeadersWidth = 51;
            this.dgvEquipment.Size = new System.Drawing.Size(1053, 427);
            this.dgvEquipment.TabIndex = 9;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.lblEmpName);
            this.tabPage2.Controls.Add(this.txtEmpName);
            this.tabPage2.Controls.Add(this.lblEmpDept);
            this.tabPage2.Controls.Add(this.txtEmpDept);
            this.tabPage2.Controls.Add(this.lblEmpPos);
            this.tabPage2.Controls.Add(this.txtEmpPos);
            this.tabPage2.Controls.Add(this.lblEmpEmail);
            this.tabPage2.Controls.Add(this.txtEmpEmail);
            this.tabPage2.Controls.Add(this.lblEmpPhone);
            this.tabPage2.Controls.Add(this.txtEmpPhone);
            this.tabPage2.Controls.Add(this.btnDeleteEmployee);
            this.tabPage2.Controls.Add(this.btnEditEmployee);
            this.tabPage2.Controls.Add(this.btnAddEmployee);
            this.tabPage2.Controls.Add(this.dgvEmployees);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1059, 490);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Співробітники";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblEmpName
            // 
            this.lblEmpName.AutoSize = true;
            this.lblEmpName.Location = new System.Drawing.Point(8, 9);
            this.lblEmpName.Name = "lblEmpName";
            this.lblEmpName.Size = new System.Drawing.Size(32, 16);
            this.lblEmpName.TabIndex = 0;
            this.lblEmpName.Text = "ПІБ:";
            // 
            // txtEmpName
            // 
            this.txtEmpName.Location = new System.Drawing.Point(10, 28);
            this.txtEmpName.Name = "txtEmpName";
            this.txtEmpName.Size = new System.Drawing.Size(180, 22);
            this.txtEmpName.TabIndex = 1;
            // 
            // lblEmpDept
            // 
            this.lblEmpDept.AutoSize = true;
            this.lblEmpDept.Location = new System.Drawing.Point(198, 9);
            this.lblEmpDept.Name = "lblEmpDept";
            this.lblEmpDept.Size = new System.Drawing.Size(49, 16);
            this.lblEmpDept.TabIndex = 2;
            this.lblEmpDept.Text = "Відділ:";
            // 
            // txtEmpDept
            // 
            this.txtEmpDept.Location = new System.Drawing.Point(200, 28);
            this.txtEmpDept.Name = "txtEmpDept";
            this.txtEmpDept.Size = new System.Drawing.Size(130, 22);
            this.txtEmpDept.TabIndex = 3;
            // 
            // lblEmpPos
            // 
            this.lblEmpPos.AutoSize = true;
            this.lblEmpPos.Location = new System.Drawing.Point(338, 9);
            this.lblEmpPos.Name = "lblEmpPos";
            this.lblEmpPos.Size = new System.Drawing.Size(59, 16);
            this.lblEmpPos.TabIndex = 4;
            this.lblEmpPos.Text = "Посада:";
            // 
            // txtEmpPos
            // 
            this.txtEmpPos.Location = new System.Drawing.Point(340, 28);
            this.txtEmpPos.Name = "txtEmpPos";
            this.txtEmpPos.Size = new System.Drawing.Size(130, 22);
            this.txtEmpPos.TabIndex = 5;
            // 
            // lblEmpEmail
            // 
            this.lblEmpEmail.AutoSize = true;
            this.lblEmpEmail.Location = new System.Drawing.Point(478, 9);
            this.lblEmpEmail.Name = "lblEmpEmail";
            this.lblEmpEmail.Size = new System.Drawing.Size(46, 16);
            this.lblEmpEmail.TabIndex = 10;
            this.lblEmpEmail.Text = "Email:";
            // 
            // txtEmpEmail
            // 
            this.txtEmpEmail.Location = new System.Drawing.Point(480, 28);
            this.txtEmpEmail.Name = "txtEmpEmail";
            this.txtEmpEmail.Size = new System.Drawing.Size(140, 22);
            this.txtEmpEmail.TabIndex = 11;
            // 
            // lblEmpPhone
            // 
            this.lblEmpPhone.AutoSize = true;
            this.lblEmpPhone.Location = new System.Drawing.Point(628, 9);
            this.lblEmpPhone.Name = "lblEmpPhone";
            this.lblEmpPhone.Size = new System.Drawing.Size(68, 16);
            this.lblEmpPhone.TabIndex = 12;
            this.lblEmpPhone.Text = "Телефон:";
            // 
            // txtEmpPhone
            // 
            this.txtEmpPhone.Location = new System.Drawing.Point(630, 28);
            this.txtEmpPhone.Name = "txtEmpPhone";
            this.txtEmpPhone.Size = new System.Drawing.Size(130, 22);
            this.txtEmpPhone.TabIndex = 13;
            // 
            // btnDeleteEmployee
            // 
            this.btnDeleteEmployee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteEmployee.Location = new System.Drawing.Point(952, 27);
            this.btnDeleteEmployee.Name = "btnDeleteEmployee";
            this.btnDeleteEmployee.Size = new System.Drawing.Size(100, 24);
            this.btnDeleteEmployee.TabIndex = 6;
            this.btnDeleteEmployee.Text = "Видалити";
            this.btnDeleteEmployee.UseVisualStyleBackColor = true;
            // 
            // btnEditEmployee
            // 
            this.btnEditEmployee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditEmployee.Location = new System.Drawing.Point(842, 27);
            this.btnEditEmployee.Name = "btnEditEmployee";
            this.btnEditEmployee.Size = new System.Drawing.Size(100, 24);
            this.btnEditEmployee.TabIndex = 7;
            this.btnEditEmployee.Text = "Редагувати";
            this.btnEditEmployee.UseVisualStyleBackColor = true;
            // 
            // btnAddEmployee
            // 
            this.btnAddEmployee.Location = new System.Drawing.Point(770, 27);
            this.btnAddEmployee.Name = "btnAddEmployee";
            this.btnAddEmployee.Size = new System.Drawing.Size(100, 24);
            this.btnAddEmployee.TabIndex = 8;
            this.btnAddEmployee.Text = "Додати";
            this.btnAddEmployee.UseVisualStyleBackColor = true;
            // 
            // dgvEmployees
            // 
            this.dgvEmployees.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEmployees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmployees.Location = new System.Drawing.Point(3, 60);
            this.dgvEmployees.Name = "dgvEmployees";
            this.dgvEmployees.RowHeadersWidth = 51;
            this.dgvEmployees.Size = new System.Drawing.Size(1053, 427);
            this.dgvEmployees.TabIndex = 9;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lblCbEquip);
            this.tabPage3.Controls.Add(this.cbEquipment);
            this.tabPage3.Controls.Add(this.lblCbEmp);
            this.tabPage3.Controls.Add(this.cbEmployees);
            this.tabPage3.Controls.Add(this.btnReturnTech);
            this.tabPage3.Controls.Add(this.btnAssignTech);
            this.tabPage3.Controls.Add(this.btnEditAssignment);
            this.tabPage3.Controls.Add(this.dgvAssignments);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1059, 490);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Облік видачі";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblCbEquip
            // 
            this.lblCbEquip.AutoSize = true;
            this.lblCbEquip.Location = new System.Drawing.Point(8, 9);
            this.lblCbEquip.Name = "lblCbEquip";
            this.lblCbEquip.Size = new System.Drawing.Size(123, 16);
            this.lblCbEquip.TabIndex = 0;
            this.lblCbEquip.Text = "Доступна техніка:";
            // 
            // cbEquipment
            // 
            this.cbEquipment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEquipment.Location = new System.Drawing.Point(10, 28);
            this.cbEquipment.Name = "cbEquipment";
            this.cbEquipment.Size = new System.Drawing.Size(200, 24);
            this.cbEquipment.TabIndex = 1;
            // 
            // lblCbEmp
            // 
            this.lblCbEmp.AutoSize = true;
            this.lblCbEmp.Location = new System.Drawing.Point(218, 9);
            this.lblCbEmp.Name = "lblCbEmp";
            this.lblCbEmp.Size = new System.Drawing.Size(78, 16);
            this.lblCbEmp.TabIndex = 2;
            this.lblCbEmp.Text = "Працівник:";
            // 
            // cbEmployees
            // 
            this.cbEmployees.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEmployees.Location = new System.Drawing.Point(220, 28);
            this.cbEmployees.Name = "cbEmployees";
            this.cbEmployees.Size = new System.Drawing.Size(200, 24);
            this.cbEmployees.TabIndex = 3;
            // 
            // btnReturnTech
            // 
            this.btnReturnTech.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReturnTech.Location = new System.Drawing.Point(902, 27);
            this.btnReturnTech.Name = "btnReturnTech";
            this.btnReturnTech.Size = new System.Drawing.Size(150, 24);
            this.btnReturnTech.TabIndex = 4;
            this.btnReturnTech.Text = "Повернути техніку";
            this.btnReturnTech.UseVisualStyleBackColor = true;
            // 
            // btnAssignTech
            // 
            this.btnAssignTech.Location = new System.Drawing.Point(430, 27);
            this.btnAssignTech.Name = "btnAssignTech";
            this.btnAssignTech.Size = new System.Drawing.Size(130, 24);
            this.btnAssignTech.TabIndex = 5;
            this.btnAssignTech.Text = "Видати техніку";
            this.btnAssignTech.UseVisualStyleBackColor = true;
            // 
            // btnEditAssignment
            // 
            this.btnEditAssignment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditAssignment.Location = new System.Drawing.Point(792, 27);
            this.btnEditAssignment.Name = "btnEditAssignment";
            this.btnEditAssignment.Size = new System.Drawing.Size(100, 24);
            this.btnEditAssignment.TabIndex = 6;
            this.btnEditAssignment.Text = "Редагувати";
            this.btnEditAssignment.UseVisualStyleBackColor = true;
            // 
            // dgvAssignments
            // 
            this.dgvAssignments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAssignments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAssignments.Location = new System.Drawing.Point(3, 60);
            this.dgvAssignments.Name = "dgvAssignments";
            this.dgvAssignments.RowHeadersWidth = 51;
            this.dgvAssignments.Size = new System.Drawing.Size(1053, 427);
            this.dgvAssignments.TabIndex = 7;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.labelUser);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "Облік комп\'ютерної техніки";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipment)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label labelUser;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnDeleteEquipment;
        private System.Windows.Forms.Button btnEditEquipment;
        private System.Windows.Forms.Button btnAddEquipment;
        private System.Windows.Forms.DataGridView dgvEquipment;
        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.Button btnDeleteEmployee;
        private System.Windows.Forms.Button btnEditEmployee;
        private System.Windows.Forms.Button btnAddEmployee;
        private System.Windows.Forms.Button btnReturnTech;
        private System.Windows.Forms.Button btnAssignTech;
        private System.Windows.Forms.Button btnEditAssignment;
        private System.Windows.Forms.DataGridView dgvAssignments;

        private System.Windows.Forms.TextBox txtTechName;
        private System.Windows.Forms.TextBox txtTechType;
        private System.Windows.Forms.TextBox txtTechSerial;
        private System.Windows.Forms.TextBox txtTechManufacturer;
        private System.Windows.Forms.TextBox txtTechYear;
        private System.Windows.Forms.Label lblTechName;
        private System.Windows.Forms.Label lblTechType;
        private System.Windows.Forms.Label lblTechSerial;
        private System.Windows.Forms.Label lblTechManufacturer;
        private System.Windows.Forms.Label lblTechYear;

        private System.Windows.Forms.TextBox txtEmpName;
        private System.Windows.Forms.TextBox txtEmpDept;
        private System.Windows.Forms.TextBox txtEmpPos;
        private System.Windows.Forms.TextBox txtEmpEmail;
        private System.Windows.Forms.TextBox txtEmpPhone;
        private System.Windows.Forms.Label lblEmpName;
        private System.Windows.Forms.Label lblEmpDept;
        private System.Windows.Forms.Label lblEmpPos;
        private System.Windows.Forms.Label lblEmpEmail;
        private System.Windows.Forms.Label lblEmpPhone;

        private System.Windows.Forms.ComboBox cbEquipment;
        private System.Windows.Forms.ComboBox cbEmployees;
        private System.Windows.Forms.Label lblCbEquip;
        private System.Windows.Forms.Label lblCbEmp;
    }
}
