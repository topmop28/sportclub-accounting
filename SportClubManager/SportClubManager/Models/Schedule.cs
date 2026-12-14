using System;

namespace SportClubManager.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public int TrainerId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Hall { get; set; }
        public int MaxParticipants { get; set; }
        public int CurrentParticipants { get; set; }

        // Для отображения в таблице
        public string ServiceName { get; set; }
        public string TrainerName { get; set; }
        public string TimeRange => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
    }
}