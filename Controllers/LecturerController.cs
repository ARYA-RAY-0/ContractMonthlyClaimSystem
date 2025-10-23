using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Services;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class LecturerController : Controller
    {
        private readonly IClaimService _claimService;
        private readonly IFileService _fileService;

        public LecturerController(IClaimService claimService, IFileService fileService)
        {
            _claimService = claimService;
            _fileService = fileService;
        }

        // GET: Lecturer/SubmitClaim
        public IActionResult SubmitClaim()
        {
            var model = new ClaimSubmissionViewModel();
            return View(model);
        }

        // POST: Lecturer/SubmitClaim
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitClaim(ClaimSubmissionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Convert ViewModel to Claim model
                var claim = new Claim { ClaimMonth = model.ClaimMonth, TotalHours = model.HoursWorked, HourlyRate = model.HourlyRate, Notes = model.Notes, LecturerName = model.LecturerName, LecturerEmail = model.LecturerEmail, Status = ClaimStatus.Submitted, CreatedDate = DateTime.Now, SupportingDocuments = new System.Collections.Generic.List<SupportingDocument>() };

                // Handle file upload
                if (model.SupportingDocument != null && model.SupportingDocument.Length > 0)
                {
                    // Add claim first to get ClaimId if the service assigns it on add
                    _claimService.AddClaim(claim);
                    _claimService.SaveChanges();

                    var encryptedFileName = await _fileService.EncryptAndStoreFileAsync(
                        model.SupportingDocument, claim.ClaimId);

                    var document = new SupportingDocument
                    {
                        OriginalFileName = model.SupportingDocument.FileName,
                        EncryptedFileName = encryptedFileName,
                        FileType = Path.GetExtension(model.SupportingDocument.FileName),
                        FileSize = model.SupportingDocument.Length,
                        UploadDate = DateTime.Now,
                        ClaimId = claim.ClaimId
                    };

                    claim.SupportingDocuments.Add(document);
                    _claimService.SaveChanges();
                }
                else
                {
                    _claimService.AddClaim(claim);
                    _claimService.SaveChanges();
                }

                TempData["SuccessMessage"] = "Claim submitted successfully! Your claim is now pending approval.";
                return RedirectToAction("MyClaims");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error submitting claim: {ex.Message}");
                return View(model);
            }
        }

        // GET: Lecturer/MyClaims
        public IActionResult MyClaims()
        {
            // For demo - using hardcoded email. In real app, get from authentication
            var lecturerEmail = "lecturer@demo.com";
            var claims = _claimService.GetClaimsByLecturer(lecturerEmail);
            return View(claims);
        }

        // GET: Lecturer/DownloadDocument/{id}
        public async Task<IActionResult> DownloadDocument(int id)
        {
            var claim = _claimService.GetClaimById(id);

            // For demo - check if claim belongs to current user
            if (claim == null || claim.LecturerEmail != "lecturer@demo.com")
            {
                return NotFound();
            }

            if (claim.SupportingDocuments == null || claim.SupportingDocuments.Count == 0)
            {
                return NotFound("No documents found for this claim.");
            }

            var document = claim.SupportingDocuments[0]; // Get first document
            try
            {
                var fileBytes = await _fileService.DecryptFileAsync(document.EncryptedFileName);
                var contentType = _fileService.GetContentType(document.OriginalFileName);

                return File(fileBytes, contentType, document.OriginalFileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error downloading file: {ex.Message}";
                return RedirectToAction("MyClaims");
            }
        }
    }
}