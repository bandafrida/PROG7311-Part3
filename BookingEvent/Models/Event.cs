using System.ComponentModel.DataAnnotations;

namespace BookingEvent.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }

        [Required]
        public string EventName { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public DateTime EventTime { get; set; }

        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Please select an event type.")]
        public int EventTypeId { get; set; }

        public EventType? EventType { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}