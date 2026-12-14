using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace FridgeManagementSystem.Models
{
    public class FridgeAllocationModel: UserActivity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int FridgeAllNo { get; set; }
        [Required]
        public DateTime ServiceDate { get; set; }
    }
}
