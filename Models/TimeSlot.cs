using System.ComponentModel.DataAnnotations;

namespace ResturantBooking.Models
{
    public class TimeSlot
    {
        public int Id { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        public ICollection<Booking>? Bookings { get; set; }

        public string DisplayTime => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
    }
}