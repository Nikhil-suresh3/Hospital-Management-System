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

        [Required]

        [MaxLength(100)]

        [Display(Name = "Test Type")]

        public string TestType { get; set; } = string.Empty;


        [Display(Name = "Report File")]

        public byte[]? ReportFile { get; set; }


        [MaxLength(255)]

        public string? FileName { get; set; }

        [MaxLength(100)]

        public string? ContentType { get; set; }
        
        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Uploaded On")]
        public DateTime UploadedOn { get; set; }


        [ForeignKey("PatientId")]

        public Patient Patient { get; set; } = null!;

        [ForeignKey("DoctorId")]

        public Doctor Doctor { get; set; } = null!;

    }

}

