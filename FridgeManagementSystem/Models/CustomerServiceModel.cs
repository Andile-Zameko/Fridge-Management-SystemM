using System.ComponentModel.DataAnnotations;
using System.Configuration;


namespace FridgeManagementSystem.Models
{
    public class CustomerServiceModel: UserActivity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int CustServNo { get; set; }
        [Required]
        public string name { get; set; }
        [Required]
        public string surname { get; set; }
        [Required]
        public string email { get; set; } = string.Empty;
    }
}
