using System;

namespace SportClubManager.Models
{
    public class Visit
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ScheduleId { get; set; }
        public DateTime VisitDate { get; set; }
        public bool Attended { get; set; }
        public string Notes { get; set; }
    }
}