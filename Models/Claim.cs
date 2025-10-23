using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace ContractMonthlyClaimSystem.Models
{
    public class Claim
    {
        public int ClaimId { get; set; }

        [Required]
        [Display(Name = "Claim Month")]
        public DateTime ClaimMonth { get; set; } = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        [Required]
        [Range(0.1, 744, ErrorMessage = "Hours must be between 0.1 and 744")]
        [Display(Name = "Total Hours")]
        public double TotalHours { get; set; }

        [Required]
        [Range(0.01, 10000, ErrorMessage = "Hourly rate must be reasonable")]
        [Display(Name = "Hourly Rate")]
        public decimal HourlyRate { get; set; }

        [Display(Name = "Total Amount")]
        public decimal TotalAmount => (decimal)TotalHours * HourlyRate;

        [Display(Name = "Additional Notes")]
        [StringLength(500)]
        public string? Notes { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string LecturerName { get; set; } = "Demo Lecturer";
        public string LecturerEmail { get; set; } = "lecturer@demo.com";

        public virtual List<SupportingDocument> SupportingDocuments { get; set; } = new List<SupportingDocument>();

        [NotMapped]
        public IFormFile? UploadedFile { get; set; }
    }
}