using System;
using System.ComponentModel.DataAnnotations;

namespace ContractMonthlyClaimSystem.Models
{
    public class SupportingDocument
    {
        public int SupportingDocumentId { get; set; }

        [Required]
        public string OriginalFileName { get; set; }

        [Required]
        public string EncryptedFileName { get; set; } // Encrypted file name on disk
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public DateTime UploadDate { get; set; } = DateTime.Now;

        // Foreign Key
        public int ClaimId { get; set; }
        public Claim Claim { get; set; }
    }
}