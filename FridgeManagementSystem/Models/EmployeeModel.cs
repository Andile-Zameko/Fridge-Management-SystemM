using System.ComponentModel.DataAnnotations;
using System.Configuration;


namespace FridgeManagementSystem.Models
{
    public class EmployeeModel: UserActivity
    {
        [Key]
        public int EmplopyeeId { get; set; }
        [Required]
        public string EmployeeNo {  get; set; }
        [Required]
        public string Role { get; set; }
    }
}
