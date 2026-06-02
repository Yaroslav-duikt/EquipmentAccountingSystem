using System;

namespace EquipmentAccountingSystem.Models
{
    // Клас для користувачів системи 
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } // Логін
        public string Password { get; set; } // Пароль
        public string DisplayName { get; set; } // Ім'я користувача
        public string Role { get; set; } // Роль 

        public User()
        {
            Username = "";
            Password = "";
            DisplayName = "";
            Role = "Користувач";
        }
    }
}
