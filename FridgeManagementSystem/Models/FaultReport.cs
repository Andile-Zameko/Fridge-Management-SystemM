using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FridgeManagementSystem.Models
{
    public class FaultReport
    {
        [Key]
        public int FaultReportId { get; set; }
        [Required]
        public string FaultDescription { get; set; }
        public FaultStatus FaultStatus { get; set; }
        [Required]
        [ForeignKey(nameof(FridgeOb))]
        public int Fridge { get; set; }

        public virtual Fridge? FridgeOb { get; set; }
        public DateTime Date { get; set; }

    }
}
