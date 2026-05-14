using System;

namespace HelpDesk.Models
{
    /// <summary>
    /// Полная информация по обращению (из VIEW v_request_full).
    /// </summary>
    public class RequestFull
    {
        public int RequestId { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public DateTime PlannedDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ClientName { get; set; }
        public string EmployeeNumber { get; set; }
        public string Department { get; set; }
        public string SpecialistName { get; set; }
        public string CategoryName { get; set; }
        public string OfficeNumber { get; set; }
    }
}
