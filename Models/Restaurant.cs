using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResturantBooking.Models
{
    public class Restaurant
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        [Required]
        [StringLength(250)]
        public string Address { get; set; }

        public string? PhoneNumber { get; set; }
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public int OwnerId { get; set; }

        [ForeignKey(nameof(OwnerId))]
        public User Owner { get; set; }

        public ICollection<Table>? Tables { get; set; }
        public ICollection<MenuItem>? MenuItems { get; set; }
        public ICollection<Review>? Reviews { get; set; }
    }
}