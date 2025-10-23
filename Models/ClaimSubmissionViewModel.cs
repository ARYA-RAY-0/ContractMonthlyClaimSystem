using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ContractMonthlyClaimSystem.Models
{
    public class ClaimSubmissionViewModel
    {
        [Required(ErrorMessage = "Claim month is required")]
        [Display(Name = "Claim Month")]
        [DataType(DataType.Date)]
        public DateTime ClaimMonth { get; set; } = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        [Required(ErrorMessage = "Hours worked is required")]
        [Range(0.1, 744, ErrorMessage = "Hours must be between 0.1 and 744")]
        [Display(Name = "Hours Worked")]
        public double HoursWorked { get; set; }

        [Required(ErrorMessage = "Hourly rate is required")]
        [Range(0.01, 10000, ErrorMessage = "Hourly rate must be between 0.01 and 10,000")]
        [Display(Name = "Hourly Rate")]
        [DataType(DataType.Currency)]
        public decimal HourlyRate { get; set; }

        [Display(Name = "Additional Notes")]
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string Notes { get; set; }

        [Required(ErrorMessage = "Please upload a supporting document")]
        [FileExtensions(Extensions = "pdf,docx,xlsx", ErrorMessage = "Only PDF, DOCX, and XLSX files are allowed")]
        [MaxFileSize(5 * 1024 * 1024, ErrorMessage = "File size cannot exceed 5MB")]
        [Display(Name = "Supporting Document")]
        public IFormFile SupportingDocument { get; set; }

        // Lecturer info (in real app this would come from authentication)
        [Required]
        [Display(Name = "Your Name")]
        [StringLength(100)]
        public string LecturerName { get; set; } = "Demo Lecturer";

        [Required]
        [EmailAddress]
        [Display(Name = "Your Email")]
        public string LecturerEmail { get; set; } = "lecturer@demo.com";
    }
}