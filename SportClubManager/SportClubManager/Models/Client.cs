using System;

namespace SportClubManager.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Notes { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }
}