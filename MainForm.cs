using System;
using System.Windows.Forms;
using EquipmentAccountingSystem.Data;
using EquipmentAccountingSystem.Models;

namespace EquipmentAccountingSystem
{
    public partial class MainForm : Form
    {
        private EquipmentStore store;
        private User currentUser;

        public MainForm(EquipmentStore store, User currentUser)
        {
            InitializeComponent();
            this.store = store;
            this.currentUser = currentUser;

            // Прив'язуємо події для всіх кнопок 
            btnAddEquipment.Click += btnAddEquipment_Click;
            btnDeleteEquipment.Click += btnDeleteEquipment_Click;
            btnAddEmployee.Click += btnAddEmployee_Click;
            btnDeleteEmployee.Click += btnDeleteEmployee_Click;
            btnAssignTech.Click += btnAssignTech_Click;
            btnReturnTech.Click += btnReturnTech_Click;

            // Прив'язуємо подію для кнопки редагування, доданої через конструктор
            btnEditAssignment.Click += btnEditAssignment_Click;

            // Реєструємо подію для збереження змін при редагуванні в самій таблиці
            dgvAssignments.CellEndEdit += dgvAssignments_CellEndEdit;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Облік техніки | Користувач: {currentUser.Username} ({currentUser.Role})";
            labelUser.Text = $"Користувач: {currentUser.Username}";
            RefreshTables();
        }

        private void RefreshTables()
        {
            // Очищення старих даних у таблицях
            dgvEquipment.DataSource = null;
            dgvEmployees.DataSource = null;
            dgvAssignments.DataSource = null;

            // Прив'язуємо списки з пам'яті до таблиць
            dgvEquipment.DataSource = store.Equipments;
            dgvEmployees.DataSource = store.Employees;
            dgvAssignments.DataSource = store.Assignments;

            // --- Перейменування колонок (Техніка) ---
            if (dgvEquipment.Columns.Count > 0)
            {
                if (dgvEquipment.Columns["Id"] != null) dgvEquipment.Columns["Id"].HeaderText = "ID";
                if (dgvEquipment.Columns["Name"] != null) dgvEquipment.Columns["Name"].HeaderText = "Назва техніки";
                if (dgvEquipment.Columns["Type"] != null) dgvEquipment.Columns["Type"].HeaderText = "Тип";
                if (dgvEquipment.Columns["SerialNumber"] != null) dgvEquipment.Columns["SerialNumber"].HeaderText = "Серійний номер";
                if (dgvEquipment.Columns["Manufacturer"] != null) dgvEquipment.Columns["Manufacturer"].HeaderText = "Виробник";
                if (dgvEquipment.Columns["Year"] != null) dgvEquipment.Columns["Year"].HeaderText = "Рік випуску";
                if (dgvEquipment.Columns["Status"] != null) dgvEquipment.Columns["Status"].HeaderText = "Статус";
            }

            // --- Перейменування колонок (Працівники) ---
            if (dgvEmployees.Columns.Count > 0)
            {
                if (dgvEmployees.Columns["Id"] != null) dgvEmployees.Columns["Id"].HeaderText = "ID";
                if (dgvEmployees.Columns["FullName"] != null) dgvEmployees.Columns["FullName"].HeaderText = "ПІБ Працівника";
                if (dgvEmployees.Columns["Department"] != null) dgvEmployees.Columns["Department"].HeaderText = "Відділ";
                if (dgvEmployees.Columns["Position"] != null) dgvEmployees.Columns["Position"].HeaderText = "Посада";
                if (dgvEmployees.Columns["Email"] != null) dgvEmployees.Columns["Email"].HeaderText = "Email";
                if (dgvEmployees.Columns["Phone"] != null) dgvEmployees.Columns["Phone"].HeaderText = "Телефон";
            }

            // --- Перейменування колонок (Облік видачі) ---
            if (dgvAssignments.Columns.Count > 0)
            {
                if (dgvAssignments.Columns["Id"] != null) dgvAssignments.Columns["Id"].HeaderText = "ID";
                if (dgvAssignments.Columns["EquipmentId"] != null) dgvAssignments.Columns["EquipmentId"].HeaderText = "ID Техніки";
                if (dgvAssignments.Columns["EmployeeId"] != null) dgvAssignments.Columns["EmployeeId"].HeaderText = "ID Співробітника";
                if (dgvAssignments.Columns["AssignedDate"] != null) dgvAssignments.Columns["AssignedDate"].HeaderText = "Дата видачі";
                if (dgvAssignments.Columns["ReturnDate"] != null) dgvAssignments.Columns["ReturnDate"].HeaderText = "Дата повернення";
                if (dgvAssignments.Columns["Notes"] != null) dgvAssignments.Columns["Notes"].HeaderText = "Примітки";
            }

            // Розтягуємо колонки на всю ширину
            dgvEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAssignments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // --- Оновлення ComboBox ---
            // Якщо контролів ще немає, пропускаємо, щоб не було помилки
            if (cbEquipment != null && cbEmployees != null)
            {
                cbEquipment.Items.Clear();
                foreach (Equipment tech in store.Equipments)
                {
                    // Показуємо лише ту техніку, яку ще не видали
                    if (tech.Status == "Доступне")
                    {
                        cbEquipment.Items.Add(tech);
                    }
                }
                cbEquipment.DisplayMember = "Name"; // що показувати користувачу

                cbEmployees.Items.Clear();
                foreach (Employee emp in store.Employees)
                {
                    cbEmployees.Items.Add(emp);
                }
                cbEmployees.DisplayMember = "FullName";
            }
        }

            // Вкладка "Комп'ютерна техніка"
        
        private void btnAddEquipment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTechName.Text) || string.IsNullOrWhiteSpace(txtTechType.Text))
            {
                MessageBox.Show("Будь ласка, заповніть обов'язкові поля (Назва та Тип)!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Шукаємо максимальний Id у циклі
            int maxId = 0;
            foreach (var eq in store.Equipments)
            {
                if (eq.Id > maxId) maxId = eq.Id;
            }

            // Безпечний розбір року — якщо поле порожнє або некоректне, береться поточний рік
            int yearValue = DateTime.Now.Year;
            if (!string.IsNullOrWhiteSpace(txtTechYear.Text))
            {
                int.TryParse(txtTechYear.Text, out yearValue);
            }

            Equipment newTech = new Equipment();
            newTech.Id = maxId + 1;
            newTech.Name = txtTechName.Text.Trim();
            newTech.Type = txtTechType.Text.Trim();
            newTech.SerialNumber = txtTechSerial.Text.Trim();
            newTech.Manufacturer = txtTechManufacturer.Text.Trim();
            newTech.Year = yearValue;
            newTech.Status = "Доступне";

            store.Equipments.Add(newTech);
            store.SaveChanges();
            RefreshTables();

            // Очищаємо всі поля після додавання
            txtTechName.Clear();
            txtTechType.Clear();
            txtTechSerial.Clear();
            txtTechManufacturer.Clear();
            txtTechYear.Clear();
        }

        private void btnDeleteEquipment_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.SelectedRows.Count > 0)
            {
                // Беремо об'єкт з виділеного рядка
                Equipment selectedTech = (Equipment)dgvEquipment.SelectedRows[0].DataBoundItem;
                store.Equipments.Remove(selectedTech);
                store.SaveChanges();
                RefreshTables();
            }
            else
            {
                MessageBox.Show("Спочатку виберіть рядок для видалення!");
            }
        }

           // Вкладка "Співробітники"

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmpName.Text))
            {
                MessageBox.Show("Будь ласка, введіть ПІБ співробітника!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Шукаємо максимальний Id
            int maxId = 0;
            foreach (var emp in store.Employees)
            {
                if (emp.Id > maxId) maxId = emp.Id;
            }

            Employee newEmp = new Employee();
            newEmp.Id = maxId + 1;
            newEmp.FullName = txtEmpName.Text.Trim();
            newEmp.Department = txtEmpDept.Text.Trim();
            newEmp.Position = txtEmpPos.Text.Trim();
            newEmp.Email = txtEmpEmail.Text.Trim();
            newEmp.Phone = txtEmpPhone.Text.Trim();

            store.Employees.Add(newEmp);
            store.SaveChanges();
            RefreshTables();

            // Очищаємо всі поля після додавання
            txtEmpName.Clear();
            txtEmpDept.Clear();
            txtEmpPos.Clear();
            txtEmpEmail.Clear();
            txtEmpPhone.Clear();
        }

        private void btnDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count > 0)
            {
                Employee selectedEmp = (Employee)dgvEmployees.SelectedRows[0].DataBoundItem;
                store.Employees.Remove(selectedEmp);
                store.SaveChanges();
                RefreshTables();
            }
            else
            {
                MessageBox.Show("Спочатку виберіть працівника для видалення!");
            }
        }

        // Вкладка "Облік видачі"

        private void btnAssignTech_Click(object sender, EventArgs e)
        {
            if (cbEquipment.SelectedItem == null || cbEmployees.SelectedItem == null)
            {
                MessageBox.Show("Оберіть техніку та співробітника зі списку!");
                return;
            }

            Equipment selectedTech = (Equipment)cbEquipment.SelectedItem;
            Employee selectedEmp = (Employee)cbEmployees.SelectedItem;

            // Шукаємо максимальний Id
            int maxId = 0;
            foreach (EquipmentAssignment assign in store.Assignments)
            {
                if (assign.Id > maxId)
                {
                    maxId = assign.Id;
                }
            }

            EquipmentAssignment newAssign = new EquipmentAssignment();
            newAssign.Id = maxId + 1;
            newAssign.EquipmentId = selectedTech.Id;
            newAssign.EmployeeId = selectedEmp.Id;
            newAssign.AssignedDate = DateTime.Now;
            // ReturnDate залишається порожньою (null)

            store.Assignments.Add(newAssign);

            // Шукаємо техніку в списку і міняємо статус
            foreach (Equipment eq in store.Equipments)
            {
                if (eq.Id == selectedTech.Id)
                {
                    eq.Status = "Використовується";
                }
            }

            store.SaveChanges();
            RefreshTables();
        }

        private void btnReturnTech_Click(object sender, EventArgs e)
        {
            if (dgvAssignments.SelectedRows.Count > 0)
            {
                EquipmentAssignment selectedAssign = (EquipmentAssignment)dgvAssignments.SelectedRows[0].DataBoundItem;

                if (selectedAssign.ReturnDate != null)
                {
                    MessageBox.Show("Ця техніка вже була повернута раніше!");
                    return;
                }

                // Ставимо дату повернення
                selectedAssign.ReturnDate = DateTime.Now;

                // Міняємо статус техніки назад на доступну
                foreach (Equipment eq in store.Equipments)
                {
                    if (eq.Id == selectedAssign.EquipmentId)
                    {
                        eq.Status = "Доступне";
                    }
                }

                store.SaveChanges();
                RefreshTables();
            }
            else
            {
                MessageBox.Show("Виберіть запис для повернення!");
            }
        }

        private void btnEditAssignment_Click(object sender, EventArgs e)
        {
            if (dgvAssignments.SelectedRows.Count > 0)
            {
                EquipmentAssignment selectedAssign = (EquipmentAssignment)dgvAssignments.SelectedRows[0].DataBoundItem;
                
                // Просте студентське діалогове вікно для редагування примітки
                // Створюємо діалогове вікно для редагування примітки
                Form prompt = new Form();
                prompt.Width = 400;
                prompt.Height = 185;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = "Редагування примітки";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label textLabel = new Label();
                textLabel.Left = 20;
                textLabel.Top = 20;
                textLabel.Width = 350;
                textLabel.Text = "Введіть нову примітку:";

                TextBox textBox = new TextBox();
                textBox.Left = 20;
                textBox.Top = 45;
                textBox.Width = 350;
                textBox.Text = selectedAssign.Notes;

                Button confirmation = new Button();
                confirmation.Text = "Зберегти";
                confirmation.Left = 270;
                confirmation.Width = 100;
                confirmation.Top = 85;
                confirmation.DialogResult = DialogResult.OK;
                
                confirmation.Click += (senderPrompt, ePrompt) => { prompt.Close(); };
                prompt.Controls.Add(textBox);
                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(confirmation);
                prompt.AcceptButton = confirmation;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    // Знаходимо об'єкт у списку та оновлюємо
                    foreach (var assign in store.Assignments)
                    {
                        if (assign.Id == selectedAssign.Id)
                        {
                            assign.Notes = textBox.Text;
                            break;
                        }
                    }

                    // Зберігаємо у SQLite та оновлюємо таблиці
                    store.SaveChanges();
                    RefreshTables();
                }
            }
            else
            {
                MessageBox.Show("Виберіть запис у таблиці для редагування!");
            }
        }

        private void dgvAssignments_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvAssignments.Rows[e.RowIndex];
                EquipmentAssignment selectedAssign = (EquipmentAssignment)row.DataBoundItem;

                if (selectedAssign != null)
                {
                    // Переносимо відредаговані значення у список в пам'яті
                    foreach (var assign in store.Assignments)
                    {
                        if (assign.Id == selectedAssign.Id)
                        {
                            assign.Notes = selectedAssign.Notes;
                            break;
                        }
                    }

                    // Зберігаємо в базу та оновлюємо
                    store.SaveChanges();
                    // Відкладений виклик, щоб уникнути конфлікту Grid-а
                    BeginInvoke(new Action(() => { RefreshTables(); }));
                }
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Закриваємо програму повністю
            Application.Exit();
        }

    }
}
