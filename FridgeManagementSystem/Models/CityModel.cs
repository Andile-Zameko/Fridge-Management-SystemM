using System.ComponentModel.DataAnnotations;
using System.Configuration;


namespace FridgeManagementSystem.Models
{
    public class CityModel:UserActivity
    {
        [Key]
        public int CityId { get; set; }
        [Required]
        public int CityNo { get; set; }
        [Required]
        public string CityCode { get; set; }
        [Required]
        public string Name { get; set; }

    }
}
