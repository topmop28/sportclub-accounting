namespace SportClubManager.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } // Групповая, Индивидуальная
        public decimal Price { get; set; }
        public int Duration { get; set; } // в минутах
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public override string ToString() => Name;
    }
}