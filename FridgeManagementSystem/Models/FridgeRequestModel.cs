using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration;

namespace FridgeManagementSystem.Models
{
    public class FridgeRequestModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; } // Foreign key

        public virtual CustomerModel? Customer { get; set; } // Navigation property, not part of the form

        public DateTime RequestDate { get; set; }
        public string Reason { get; set; }

        public RequestStatus Status { get; set; }

        public enum RequestStatus
        {
            Requested,
            Approved,
            Denied
        }

    }
}
