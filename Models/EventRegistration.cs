using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wits_ehub.Models
{
    public class EventRegistration
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        [ForeignKey("EventId")]
        public Event Event { get; set; }

       
        
        public int UserId { get; set; } // 🔗 Foreign key

        [ForeignKey("UserId")]
        public User User { get; set; }  // 

        public DateTime RegisteredAt { get; set; }
    }
}