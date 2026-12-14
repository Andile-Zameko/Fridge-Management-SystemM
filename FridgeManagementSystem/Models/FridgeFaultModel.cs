using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FridgeManagementSystem.Models
{
    public class FridgeFaultModel
    {
        [Key]
        public int FridgeFaultId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string FaultDescription { get; set; }

        public string Address { get; set; }

        [Required]
        public FaultStatus FaultStatus { get; set; }

        public string Reporter { get; set; }

        [Required]
        [ForeignKey(nameof(FridgeOb))]
        public int Fridge { get; set; }

        public virtual Fridge? FridgeOb { get; set; }
    }

    public enum FaultStatus
    {
        Reported,
        InProgress,
        Resolved,
        UnableToRepair
    }
}
