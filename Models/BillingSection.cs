using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CureHospital.Models
{
    public class BillingSection
    {
        [Key]
        public int BillId { get; set; }

        public int PatientId { get; set; }

        [EnumDataType(typeof(BillType))]
        [Required]
        public string PatientName { get; set; } = string.Empty;
        public string BillType { get; set; } = string.Empty;

        [EnumDataType(typeof(PaymentMethod))]
        [Required]
        public string PaymentMethod { get; set; } = string.Empty;

        [EnumDataType(typeof(PayStatus))]
        [Required]
        public string PayStatus { get; set; } = string.Empty;

        [Precision(10, 2)]
        public decimal Amount { get; set; }


        public DateTime BillDate { get; set; }
        [ForeignKey("PatientId")]
        public Patient Patient { get; set; } = null!;
    }

    public enum BillType { Lab, Pharmacy, Appointment }
    public enum PaymentMethod { Card, Cash, Upi }
    public enum PayStatus { Paid, Pending, Refunded }

}