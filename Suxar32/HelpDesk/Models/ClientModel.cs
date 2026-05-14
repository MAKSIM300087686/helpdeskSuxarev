using System;

namespace HelpDesk.Models
{
    public class ClientModel
    {
        public int ClientId { get; set; }
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }
        public string EmployeeNumber { get; set; }
        public string Department { get; set; }
        public DateTime CreatedAt { get; set; }

        public override string ToString() => $"{FullName} ({EmployeeNumber})";
    }
}
