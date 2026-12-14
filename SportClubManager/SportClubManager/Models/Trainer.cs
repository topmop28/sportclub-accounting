namespace SportClubManager.Models
{
    public class Trainer
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Specialization { get; set; }
        public string Phone { get; set; }
        public decimal Salary { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        public override string ToString() => FullName;
    }
}