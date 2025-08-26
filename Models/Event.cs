using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wits_ehub.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        [Required]
        public string Venue { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }
        public int MaxCapacity { get; set; }

        [Required]  // ✅ This is the actual required field
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }  // ❌ No [Required] here

        public bool IsDeleted { get; set; } = false;
    }
}