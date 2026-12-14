using System.ComponentModel.DataAnnotations;
using System.Configuration;


namespace FridgeManagementSystem.Models
{
    public class FridgeServiceModel: UserActivity
    {
        [Key]
        public int FridgeServId { get; set; }
        [Required]
        public int FridgeServNo { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public DateOnly Date {  get; set; }
        [Required]
        public TimeOnly Time { get; set; }
        [Required]
        public DateTime ArrivalTime { get; set; }
        [Required]
        public DateTime DepartureTime { get; set; }
        [Required]
        public string Notes { get; set; }
    }
}
