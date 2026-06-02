using System;

namespace EquipmentAccountingSystem.Models
{
    // Клас для зберігання інформації про одиницю комп'ютерної техніки
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; }           // Назва 
        public string Type { get; set; }           // Тип
        public string SerialNumber { get; set; }   // Серійний номер
        public string Manufacturer { get; set; }   // Виробник
        public int Year { get; set; }              // Рік випуску
        public string Status { get; set; }         // Доступне / Використовується / На ремонті

        public Equipment()
        {
            Name = "";
            Type = "";
            SerialNumber = "";
            Manufacturer = "";
            Status = "Доступне";
        }
    }
}
