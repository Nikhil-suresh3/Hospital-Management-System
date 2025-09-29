using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace CureHospital.Models

{

    public class LabReport

    {

        [Key]
        public int ReportId { get; set; }

        [Required]
        [Display(Name = "Patient")]
        public int PatientId { get; set; }

        [Required]
        [Display(Name = "Doctor")]
        public int DoctorId { get; set; }
        //
        [Required]
        [MaxLength(100)]
        [Display(Name = "Test Type")]
        public string TestType { get; set; } = string.Empty;

       
        [Required]
        [Display(Name = "Report File (PDF)")]
        public byte[] ReportFileData { get; set; } = Array.Empty<byte>();

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Uploaded On")]
        public DateTime UploadedOn { get; set; }

        [ForeignKey(nameof(PatientId))]
        public Patient Patient { get; set; } = null!;

        [ForeignKey(nameof(DoctorId))]
        public Doctor Doctor { get; set; } = null!;
        [NotMapped]
        public string? FileName { get; set; }

    }

}



