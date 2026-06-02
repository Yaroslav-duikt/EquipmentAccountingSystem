using System;

namespace EquipmentAccountingSystem.Models
{
    // Клас для обліку видачі техніки
    public class EquipmentAssignment
    {
        public int Id { get; set; }
        public int EquipmentId { get; set; }       // Яку техніку видали
        public int EmployeeId { get; set; }        // Кому видали
        public DateTime AssignedDate { get; set; } // Коли видали
        public DateTime? ReturnDate { get; set; }  // Коли повернули 
        public string Notes { get; set; }          // Примітки

        public EquipmentAssignment()
        {
            AssignedDate = DateTime.Now;
            Notes = "";
        }
    }
}
