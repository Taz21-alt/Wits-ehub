
using System.ComponentModel.DataAnnotations;

namespace Wits_ehub.ViewModels
{
    public class EventFormViewModel
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public DateTime StartTime { get; set; }


        [Required]
        public string Venue { get; set; }

        public int MaxCapacity { get; set; }
    }
}

