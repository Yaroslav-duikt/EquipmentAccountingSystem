using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using EquipmentAccountingSystem.Models;

namespace EquipmentAccountingSystem.Data
{
    // Головний клас для роботи з БД 
    public class EquipmentStore
    {
        // Публічні списки для зв'язування з DataGridView у формах
        public List<Equipment> Equipments { get; set; }
        public List<Employee> Employees { get; set; }
        public List<EquipmentAssignment> Assignments { get; set; }
        public List<User> Users { get; set; }

        private string connectionString;

        public EquipmentStore()
        {
            // Шлях до файлу бази даних в робочій папці програми
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "equipment_system.db");
            connectionString = $"Data Source={dbPath}";

            Equipments = new List<Equipment>();
            Employees = new List<Employee>();
            Assignments = new List<EquipmentAssignment>();
            Users = new List<User>();

            // Створення бази даних та заповнення тестовими даними при першому запуску
            InitializeDatabase(dbPath);

            // Завантаження всіх даних з бази в списки в пам'яті
            LoadAllData();
        }

        // Перевірка логіна та пароля через прямий запит до бази даних 
        public User CheckUser(string login, string password)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Users WHERE Username = @Username AND Password = @Password";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", login);
                    cmd.Parameters.AddWithValue("@Password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Створюємо об'єкт користувача та заповнюємо поля вручну
                            User foundUser = new User();
                            foundUser.Id = Convert.ToInt32(reader["Id"]);

                            if (reader["Username"] != DBNull.Value)
                                foundUser.Username = reader["Username"].ToString();
                            else
                                foundUser.Username = "";

                            if (reader["Password"] != DBNull.Value)
                                foundUser.Password = reader["Password"].ToString();
                            else
                                foundUser.Password = "";

                            if (reader["DisplayName"] != DBNull.Value)
                                foundUser.DisplayName = reader["DisplayName"].ToString();
                            else
                                foundUser.DisplayName = "";

                            if (reader["Role"] != DBNull.Value)
                                foundUser.Role = reader["Role"].ToString();
                            else
                                foundUser.Role = "Користувач";

                            return foundUser;
                        }
                    }
                }
            }
            return null; // Користувача не знайдено або пароль невірний
        }

        // Метод створення таблиць
        private void InitializeDatabase(string dbPath)
        {
            // SQLite автоматично створить файл при першому з'єднанні
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                // Таблиця користувачів
                string createUsers = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY,
                        Username TEXT NOT NULL,
                        Password TEXT NOT NULL,
                        DisplayName TEXT,
                        Role TEXT
                    );";
                using (var cmd = new SqliteCommand(createUsers, conn)) { cmd.ExecuteNonQuery(); }

                // Таблиця техніки
                string createEquipment = @"
                    CREATE TABLE IF NOT EXISTS Equipment (
                        Id INTEGER PRIMARY KEY,
                        Name TEXT NOT NULL,
                        Type TEXT NOT NULL,
                        SerialNumber TEXT,
                        Manufacturer TEXT,
                        Year INTEGER,
                        Status TEXT
                    );";
                using (var cmd = new SqliteCommand(createEquipment, conn)) { cmd.ExecuteNonQuery(); }

                // Таблиця працівників
                string createEmployees = @"
                    CREATE TABLE IF NOT EXISTS Employees (
                        Id INTEGER PRIMARY KEY,
                        FullName TEXT NOT NULL,
                        Department TEXT,
                        Position TEXT,
                        Email TEXT,
                        Phone TEXT
                    );";
                using (var cmd = new SqliteCommand(createEmployees, conn)) { cmd.ExecuteNonQuery(); }

                // Таблиця обліку видачі
                string createAssignments = @"
                    CREATE TABLE IF NOT EXISTS Assignments (
                        Id INTEGER PRIMARY KEY,
                        EquipmentId INTEGER NOT NULL,
                        EmployeeId INTEGER NOT NULL,
                        AssignedDate TEXT NOT NULL,
                        ReturnDate TEXT,
                        Notes TEXT
                    );";
                using (var cmd = new SqliteCommand(createAssignments, conn)) { cmd.ExecuteNonQuery(); }

                // Заповнення початковими даними, якщо таблиці порожні
                SeedDatabaseIfEmpty(conn);
            }
        }

        // Заповнення бази даних тестовими даними 
        private void SeedDatabaseIfEmpty(SqliteConnection conn)
        {
            // Перевіряємо та додаємо користувачів
            using (var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM Users", conn))
            {
                long count = (long)checkCmd.ExecuteScalar();
                if (count == 0)
                {
                    string seed = @"
                        INSERT INTO Users (Id, Username, Password, DisplayName, Role) VALUES 
                        (1, 'admin', 'admin', 'Адміністратор', 'Admin'),
                        (2, 'user', 'user', 'Іван Іванов', 'User');";
                    using (var cmd = new SqliteCommand(seed, conn)) { cmd.ExecuteNonQuery(); }
                }
            }

            // Перевіряємо та додаємо техніку
            using (var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM Equipment", conn))
            {
                long count = (long)checkCmd.ExecuteScalar();
                if (count == 0)
                {
                    string seed = @"
                        INSERT INTO Equipment (Id, Name, Type, SerialNumber, Manufacturer, Year, Status) VALUES 
                        (1, 'Ноутбук Dell Latitude', 'Ноутбук', 'DL12345', 'Dell', 2022, 'Доступне'),
                        (2, 'Монітор Asus 24', 'Монітор', 'AS98765', 'Asus', 2021, 'Доступне'),
                        (3, 'Принтер HP LaserJet', 'Принтер', 'HP55443', 'HP', 2020, 'Доступне');";
                    using (var cmd = new SqliteCommand(seed, conn)) { cmd.ExecuteNonQuery(); }
                }
            }

            // Перевіряємо та додаємо працівників
            using (var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM Employees", conn))
            {
                long count = (long)checkCmd.ExecuteScalar();
                if (count == 0)
                {
                    string seed = @"
                        INSERT INTO Employees (Id, FullName, Department, Position, Email, Phone) VALUES 
                        (1, 'Петро Петренко', 'ІТ відділ', 'Системний адміністратор', 'petro@company.com', '+380671112233'),
                        (2, 'Марія Сидоренко', 'Бухгалтерія', 'Головний бухгалтер', 'maria@company.com', '+380934445566');";
                    using (var cmd = new SqliteCommand(seed, conn)) { cmd.ExecuteNonQuery(); }
                }
            }

            // Перевіряємо та додаємо облік видачі
            using (var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM Assignments", conn))
            {
                long count = (long)checkCmd.ExecuteScalar();
                if (count == 0)
                {
                    string seed = @"
                        INSERT INTO Assignments (Id, EquipmentId, EmployeeId, AssignedDate, ReturnDate, Notes) VALUES 
                        (1, 1, 1, '2026-05-20 10:00:00', NULL, 'Видано для роботи в офісі');";
                    using (var cmd = new SqliteCommand(seed, conn)) { cmd.ExecuteNonQuery(); }

                    // Також оновлюємо статус першої одиниці техніки на "Використовується"
                    using (var updateCmd = new SqliteCommand("UPDATE Equipment SET Status = 'Використовується' WHERE Id = 1", conn))
                    {
                        updateCmd.ExecuteNonQuery();
                    }
                }
            }
        }

        // Завантаження всіх даних з SQLite у списки в оперативній пам'яті
        private void LoadAllData()
        {
            Equipments.Clear();
            Employees.Clear();
            Assignments.Clear();
            Users.Clear();

            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                // Завантажуємо користувачів
                using (var cmd = new SqliteCommand("SELECT * FROM Users", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        User loadedUser = new User();
                        loadedUser.Id = Convert.ToInt32(reader["Id"]);

                        if (reader["Username"] != DBNull.Value)
                            loadedUser.Username = reader["Username"].ToString();
                        else
                            loadedUser.Username = "";

                        if (reader["Password"] != DBNull.Value)
                            loadedUser.Password = reader["Password"].ToString();
                        else
                            loadedUser.Password = "";

                        if (reader["DisplayName"] != DBNull.Value)
                            loadedUser.DisplayName = reader["DisplayName"].ToString();
                        else
                            loadedUser.DisplayName = "";

                        if (reader["Role"] != DBNull.Value)
                            loadedUser.Role = reader["Role"].ToString();
                        else
                            loadedUser.Role = "Користувач";

                        Users.Add(loadedUser);
                    }
                }

                // Завантажуємо техніку
                using (var cmd = new SqliteCommand("SELECT * FROM Equipment", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Equipment loadedEq = new Equipment();
                        loadedEq.Id = Convert.ToInt32(reader["Id"]);

                        if (reader["Name"] != DBNull.Value)
                            loadedEq.Name = reader["Name"].ToString();
                        else
                            loadedEq.Name = "";

                        if (reader["Type"] != DBNull.Value)
                            loadedEq.Type = reader["Type"].ToString();
                        else
                            loadedEq.Type = "";

                        if (reader["SerialNumber"] != DBNull.Value)
                            loadedEq.SerialNumber = reader["SerialNumber"].ToString();
                        else
                            loadedEq.SerialNumber = "";

                        if (reader["Manufacturer"] != DBNull.Value)
                            loadedEq.Manufacturer = reader["Manufacturer"].ToString();
                        else
                            loadedEq.Manufacturer = "";

                        loadedEq.Year = Convert.ToInt32(reader["Year"]);

                        if (reader["Status"] != DBNull.Value)
                            loadedEq.Status = reader["Status"].ToString();
                        else
                            loadedEq.Status = "Доступне";

                        Equipments.Add(loadedEq);
                    }
                }

                // Завантажуємо працівників
                using (var cmd = new SqliteCommand("SELECT * FROM Employees", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Employee loadedEmp = new Employee();
                        loadedEmp.Id = Convert.ToInt32(reader["Id"]);

                        if (reader["FullName"] != DBNull.Value)
                            loadedEmp.FullName = reader["FullName"].ToString();
                        else
                            loadedEmp.FullName = "";

                        if (reader["Department"] != DBNull.Value)
                            loadedEmp.Department = reader["Department"].ToString();
                        else
                            loadedEmp.Department = "";

                        if (reader["Position"] != DBNull.Value)
                            loadedEmp.Position = reader["Position"].ToString();
                        else
                            loadedEmp.Position = "";

                        if (reader["Email"] != DBNull.Value)
                            loadedEmp.Email = reader["Email"].ToString();
                        else
                            loadedEmp.Email = "";

                        if (reader["Phone"] != DBNull.Value)
                            loadedEmp.Phone = reader["Phone"].ToString();
                        else
                            loadedEmp.Phone = "";

                        Employees.Add(loadedEmp);
                    }
                }

                // Завантажуємо облік видачі
                using (var cmd = new SqliteCommand("SELECT * FROM Assignments", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        EquipmentAssignment assign = new EquipmentAssignment();
                        assign.Id = Convert.ToInt32(reader["Id"]);
                        assign.EquipmentId = Convert.ToInt32(reader["EquipmentId"]);
                        assign.EmployeeId = Convert.ToInt32(reader["EmployeeId"]);

                        if (reader["Notes"] != DBNull.Value)
                            assign.Notes = reader["Notes"].ToString();
                        else
                            assign.Notes = "";

                        if (DateTime.TryParse(reader["AssignedDate"]?.ToString(), out DateTime aDate))
                        {
                            assign.AssignedDate = aDate;
                        }

                        if (!reader.IsDBNull(reader.GetOrdinal("ReturnDate")))
                        {
                            if (DateTime.TryParse(reader["ReturnDate"].ToString(), out DateTime rDate))
                            {
                                assign.ReturnDate = rDate;
                            }
                        }
                        else
                        {
                            assign.ReturnDate = null;
                        }

                        Assignments.Add(assign);
                    }
                }
            }
        }

        // Очищення та повне переписування всіх таблиць з пам'яті 
        public void SaveAllData()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Збереження техніки
                        using (var delCmd = new SqliteCommand("DELETE FROM Equipment", conn, trans)) { delCmd.ExecuteNonQuery(); }
                        foreach (var eq in Equipments)
                        {
                            using (var insCmd = new SqliteCommand("INSERT INTO Equipment (Id, Name, Type, SerialNumber, Manufacturer, Year, Status) VALUES (@Id, @Name, @Type, @SerialNumber, @Manufacturer, @Year, @Status)", conn, trans))
                            {
                                insCmd.Parameters.AddWithValue("@Id", eq.Id);
                                insCmd.Parameters.AddWithValue("@Name", eq.Name ?? "");
                                insCmd.Parameters.AddWithValue("@Type", eq.Type ?? "");
                                insCmd.Parameters.AddWithValue("@SerialNumber", eq.SerialNumber ?? "");
                                insCmd.Parameters.AddWithValue("@Manufacturer", eq.Manufacturer ?? "");
                                insCmd.Parameters.AddWithValue("@Year", eq.Year);
                                insCmd.Parameters.AddWithValue("@Status", eq.Status ?? "Доступне");
                                insCmd.ExecuteNonQuery();
                            }
                        }

                        // Збереження працівників
                        using (var delCmd = new SqliteCommand("DELETE FROM Employees", conn, trans)) { delCmd.ExecuteNonQuery(); }
                        foreach (var emp in Employees)
                        {
                            using (var insCmd = new SqliteCommand("INSERT INTO Employees (Id, FullName, Department, Position, Email, Phone) VALUES (@Id, @FullName, @Department, @Position, @Email, @Phone)", conn, trans))
                            {
                                insCmd.Parameters.AddWithValue("@Id", emp.Id);
                                insCmd.Parameters.AddWithValue("@FullName", emp.FullName ?? "");
                                insCmd.Parameters.AddWithValue("@Department", emp.Department ?? "");
                                insCmd.Parameters.AddWithValue("@Position", emp.Position ?? "");
                                insCmd.Parameters.AddWithValue("@Email", emp.Email ?? "");
                                insCmd.Parameters.AddWithValue("@Phone", emp.Phone ?? "");
                                insCmd.ExecuteNonQuery();
                            }
                        }

                        // Збереження обліку видачі
                        using (var delCmd = new SqliteCommand("DELETE FROM Assignments", conn, trans)) { delCmd.ExecuteNonQuery(); }
                        foreach (var assign in Assignments)
                        {
                            using (var insCmd = new SqliteCommand("INSERT INTO Assignments (Id, EquipmentId, EmployeeId, AssignedDate, ReturnDate, Notes) VALUES (@Id, @EquipmentId, @EmployeeId, @AssignedDate, @ReturnDate, @Notes)", conn, trans))
                            {
                                insCmd.Parameters.AddWithValue("@Id", assign.Id);
                                insCmd.Parameters.AddWithValue("@EquipmentId", assign.EquipmentId);
                                insCmd.Parameters.AddWithValue("@EmployeeId", assign.EmployeeId);
                                insCmd.Parameters.AddWithValue("@AssignedDate", assign.AssignedDate.ToString("yyyy-MM-dd HH:mm:ss"));
                                if (assign.ReturnDate.HasValue)
                                {
                                    insCmd.Parameters.AddWithValue("@ReturnDate", assign.ReturnDate.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                                }
                                else
                                {
                                    insCmd.Parameters.AddWithValue("@ReturnDate", DBNull.Value);
                                }
                                insCmd.Parameters.AddWithValue("@Notes", assign.Notes ?? "");
                                insCmd.ExecuteNonQuery();
                            }
                        }

                        // Збереження користувачів
                        using (var delCmd = new SqliteCommand("DELETE FROM Users", conn, trans)) { delCmd.ExecuteNonQuery(); }
                        foreach (var u in Users)
                        {
                            using (var insCmd = new SqliteCommand("INSERT INTO Users (Id, Username, Password, DisplayName, Role) VALUES (@Id, @Username, @Password, @DisplayName, @Role)", conn, trans))
                            {
                                insCmd.Parameters.AddWithValue("@Id", u.Id);
                                insCmd.Parameters.AddWithValue("@Username", u.Username ?? "");
                                insCmd.Parameters.AddWithValue("@Password", u.Password ?? "");
                                insCmd.Parameters.AddWithValue("@DisplayName", u.DisplayName ?? "");
                                insCmd.Parameters.AddWithValue("@Role", u.Role ?? "Користувач");
                                insCmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        System.Windows.Forms.MessageBox.Show("Помилка збереження змін в базу: " + ex.Message);
                    }
                }
            }
        }

        // Аліас для сумісності з MainForm
        public void SaveChanges()
        {
            SaveAllData();
        }

       
        // Додавання техніки
        public void AddEquipment(Equipment eq)
        {
            if (!Equipments.Contains(eq)) Equipments.Add(eq);
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Equipment (Id, Name, Type, SerialNumber, Manufacturer, Year, Status) VALUES (@Id, @Name, @Type, @SerialNumber, @Manufacturer, @Year, @Status)";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", eq.Id);
                    cmd.Parameters.AddWithValue("@Name", eq.Name ?? "");
                    cmd.Parameters.AddWithValue("@Type", eq.Type ?? "");
                    cmd.Parameters.AddWithValue("@SerialNumber", eq.SerialNumber ?? "");
                    cmd.Parameters.AddWithValue("@Manufacturer", eq.Manufacturer ?? "");
                    cmd.Parameters.AddWithValue("@Year", eq.Year);
                    cmd.Parameters.AddWithValue("@Status", eq.Status ?? "Доступне");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Видалення техніки
        public void DeleteEquipment(Equipment eq)
        {
            Equipments.Remove(eq);
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("DELETE FROM Equipment WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", eq.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Додавання працівника
        public void AddEmployee(Employee emp)
        {
            if (!Employees.Contains(emp)) Employees.Add(emp);
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Employees (Id, FullName, Department, Position, Email, Phone) VALUES (@Id, @FullName, @Department, @Position, @Email, @Phone)";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", emp.Id);
                    cmd.Parameters.AddWithValue("@FullName", emp.FullName ?? "");
                    cmd.Parameters.AddWithValue("@Department", emp.Department ?? "");
                    cmd.Parameters.AddWithValue("@Position", emp.Position ?? "");
                    cmd.Parameters.AddWithValue("@Email", emp.Email ?? "");
                    cmd.Parameters.AddWithValue("@Phone", emp.Phone ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Видалення працівника
        public void DeleteEmployee(Employee emp)
        {
            Employees.Remove(emp);
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("DELETE FROM Employees WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", emp.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Додавання призначення обліку
        public void AddAssignment(EquipmentAssignment assign)
        {
            if (!Assignments.Contains(assign)) Assignments.Add(assign);
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Assignments (Id, EquipmentId, EmployeeId, AssignedDate, ReturnDate, Notes) VALUES (@Id, @EquipmentId, @EmployeeId, @AssignedDate, @ReturnDate, @Notes)";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", assign.Id);
                    cmd.Parameters.AddWithValue("@EquipmentId", assign.EquipmentId);
                    cmd.Parameters.AddWithValue("@EmployeeId", assign.EmployeeId);
                    cmd.Parameters.AddWithValue("@AssignedDate", assign.AssignedDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    if (assign.ReturnDate.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@ReturnDate", assign.ReturnDate.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ReturnDate", DBNull.Value);
                    }
                    cmd.Parameters.AddWithValue("@Notes", assign.Notes ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Видалення призначення обліку
        public void DeleteAssignment(EquipmentAssignment assign)
        {
            Assignments.Remove(assign);
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("DELETE FROM Assignments WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", assign.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
