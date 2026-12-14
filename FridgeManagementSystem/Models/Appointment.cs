using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FridgeManagementSystem.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }
        [Required]
        public DateTime Date { get; set; }

        [Required]
        [ForeignKey(nameof(FridgeOb))]
        public int Fridge { get; set; }

        public virtual Fridge? FridgeOb { get; set; }

        [Required]
        [ForeignKey(nameof(CustomerA))]
        public int CustomerModel { get; set; }
        public virtual CustomerModel? CustomerA { get; set; }
        //public AppointmentStatus AppointmentStatus { get; set; }


    }
    //public enum AppointmentStatus
    //{
    //   Sent,
    //   CouldNotSend,
    //}
}
