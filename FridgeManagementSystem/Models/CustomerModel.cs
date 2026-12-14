using System.ComponentModel.DataAnnotations;
using System.Configuration;


namespace FridgeManagementSystem.Models
{
    public class CustomerModel
    {
        [Key]
        public int CustomerId { get; set; }
        //[Required]
        //public int CustomerNo { get; set; }
        [Required]
        public string CustomerName { get; set; }
        [Required]
        public string CustomerEmail { get; set; }
        [Required]
        public string CustomerPhone { get; set; }
        [Required]
        public string BusinessName { get; set; }
        [Required]
        public string CustomerAddress { get; set; }

        //public ICollection< FridgeRequestModel> FridgeRequests { get; set; }
        //public ICollection<FridgeFaultModel> FridgeFaults { get;}
       
    }
}
