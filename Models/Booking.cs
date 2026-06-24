using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResturantBooking.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public User Customer { get; set; }

        public int TableId { get; set; }

        [ForeignKey(nameof(TableId))]
        public Table Table { get; set; }

        public int TimeSlotId { get; set; }

        [ForeignKey(nameof(TimeSlotId))]
        public TimeSlot TimeSlot { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        [Range(1,20)]
        public int NumberOfGuests { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;
    }
}