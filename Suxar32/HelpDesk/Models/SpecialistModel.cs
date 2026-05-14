namespace HelpDesk.Models
{
    public class SpecialistModel
    {
        public int SpecialistId { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string CategoryName { get; set; }
        public string OfficeNumber { get; set; }
        public int ExperienceYears { get; set; }

        public override string ToString() =>
            $"{FullName} — {CategoryName} (каб. {OfficeNumber})";
    }
}
