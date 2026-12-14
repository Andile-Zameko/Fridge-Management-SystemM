using System.ComponentModel.DataAnnotations;
using System.Configuration;
namespace FridgeManagementSystem.Models
{
    public class SuburbModel: UserActivity
    {
        [Key]
        public int SuburbId { get; set; }
        [Required]
        public int SuburbNo { get; set; }
        [Required]
        public int CityId { get; set; }
        [Required]
        public CityModel CityModel { get; set; }

    }
}
