using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResturantBooking.Models
{
    public class Table
    {
        public int Id { get; set; }

        [Required]
        public string TableNumber { get; set; }

        [Range(1,20)]
        public int Capacity { get; set; }

        public bool IsAvailable { get; set; } = true;

        public int RestaurantId { get; set; }

        [ForeignKey(nameof(RestaurantId))]
        public Restaurant Restaurant { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}