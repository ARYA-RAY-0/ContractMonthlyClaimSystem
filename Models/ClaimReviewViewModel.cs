using System;
using System.Collections.Generic;

namespace ContractMonthlyClaimSystem.Models
{
    public class ClaimReviewViewModel
    {
        public int ClaimId { get; set; }
        public string LecturerName { get; set; }
        public string LecturerEmail { get; set; }
        public DateTime ClaimMonth { get; set; }
        public double TotalHours { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Notes { get; set; }
        public ClaimStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<SupportingDocument> Documents { get; set; } = new List<SupportingDocument>();
        public string StatusBadgeClass => Status switch
        {
            ClaimStatus.Submitted => "badge bg-warning",
            ClaimStatus.ApprovedByCoordinator => "badge bg-info",
            ClaimStatus.ApprovedByManager => "badge bg-success",
            ClaimStatus.Rejected => "badge bg-danger",
            _ => "badge bg-secondary"
        };
    }
}