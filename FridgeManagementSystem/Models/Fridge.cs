using System.ComponentModel.DataAnnotations;
using System.Configuration;


namespace FridgeManagementSystem.Models
{
    public class Fridge
    {

        [Key]
        public int Id { get; set; }
        [Required]
        public string FridgeNo { get; set; }
        public string FridgeName { get; set; }
    }
}
