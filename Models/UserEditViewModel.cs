using System.ComponentModel.DataAnnotations;

namespace Wits_ehub.Models
{
    public class UserEditViewModel
    {
        public string Email { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string CellNumber { get; set; }

        public string StudentNumber { get; set; }

        public string BusinessName { get; set; }

        public bool IsBusinessRegistered { get; set; }

        public string BusinessSector { get; set; }
    }
}