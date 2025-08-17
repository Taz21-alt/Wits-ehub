using System.ComponentModel.DataAnnotations;

namespace Wits_ehub.Models
{
    public class Consultation
    {
        public int Id { get; set; }
        public string Topic { get; set; }
        
        public DateTime Date { get; set; }
        public string TimeSlot { get; set; }
       

        // Foreign key
       
        public int UserId { get; set; }

        // Navigation property
        public User? User { get; set; }
    }
}