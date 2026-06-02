using System;

namespace EquipmentAccountingSystem.Models
{
    // Клас для співробітників
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }     // ПІБ співробітника
        public string Department { get; set; }   // Відділ
        public string Position { get; set; }     // Посада
        public string Email { get; set; }
        public string Phone { get; set; }

        public Employee()
        {
            FullName = "";
            Department = "";
            Position = "";
            Email = "";
            Phone = "";
        }
    }
}
