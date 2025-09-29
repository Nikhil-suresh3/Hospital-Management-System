using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Medicine
    {
        [Key]
        public int MedicineId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        [MaxLength(200)]
        [Display(Name = "Medicine Name")]
        public string MedicineName { get; set; } = string.Empty;

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be non-negative")]
        [Display(Name = "Quantity Available")]
        public int QuantityAvailable { get; set; }

        [Required]
        [Precision(10, 2)]
        [Range(0.01, 100000.00, ErrorMessage = "Unit price must be greater than zero")]
        [Display(Name = "Unit Price (₹)")]
        public decimal UnitPrice { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Expiry Date")]
        public DateTime ExpiryDate { get; set; }

        [ForeignKey("PatientId")]
        [Display(Name = "Prescribed To")]
        public Patient Patient { get; set; } = null!;
    }


}