using System;

namespace SportClubManager.Models
{
    public class Subscription
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ServiceId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalVisits { get; set; }
        public int UsedVisits { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; } // Активен, Заморожен, Завершен

        public int RemainingVisits => TotalVisits - UsedVisits;

        // Для отображения
        public string ClientName { get; set; }
        public string ServiceName { get; set; }
    }
}