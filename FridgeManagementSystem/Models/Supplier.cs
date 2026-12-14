using System.ComponentModel.DataAnnotations;

namespace FridgeManagementSystem.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string ContractType { get; set; }
    }
}
