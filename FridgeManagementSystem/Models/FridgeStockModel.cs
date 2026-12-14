using System.ComponentModel.DataAnnotations;
using System.Configuration;


namespace FridgeManagementSystem.Models
{
    public class FridgeStockModel: UserActivity
    {
        [Key]
        public int FridgeStockId { get; set; }
        [Required]
        public int FridgeStockNo { get; set; }
        [Required]
        public string FridgeCondition { get; set; }
        [Required]
        public int QtyOnHand { get; set; }
        [Required]
        public int FridgeAvailability { get;set; }
    }
}
