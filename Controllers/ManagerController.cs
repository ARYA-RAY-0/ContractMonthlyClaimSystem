using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Services;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class ManagerController : Controller
    {
        private readonly IClaimService _claimService;
        private readonly IFileService _fileService;

        public ManagerController(IClaimService claimService, IFileService fileService)
        {
            _claimService = claimService;
            _fileService = fileService;
        }

        // GET: Manager
        public IActionResult Index()
        {
            var pendingClaims = _claimService.GetClaimsByStatus(ClaimStatus.ApprovedByCoordinator);
            var viewModels = pendingClaims.Select(c => new ClaimReviewViewModel
            {
                ClaimId = c.ClaimId,
                LecturerName = c.LecturerName,
                LecturerEmail = c.LecturerEmail,
                ClaimMonth = c.ClaimMonth,
                TotalHours = c.TotalHours,
                HourlyRate = c.HourlyRate,
                TotalAmount = c.TotalAmount,
                Notes = c.Notes,
                Status = c.Status,
                CreatedDate = c.CreatedDate,
                Documents = c.SupportingDocuments.ToList()
            }).ToList();

            return View(viewModels);
        }

        // POST: Manager/ApproveClaim/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveClaim(int id)
        {
            try
            {
                _claimService.UpdateClaimStatus(id, ClaimStatus.ApprovedByManager);
                TempData["SuccessMessage"] = "Claim approved successfully! The claim process is now complete.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error approving claim: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // POST: Manager/RejectClaim/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectClaim(int id)
        {
            try
            {
                _claimService.UpdateClaimStatus(id, ClaimStatus.Rejected);
                TempData["SuccessMessage"] = "Claim rejected successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error rejecting claim: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // GET: Manager/ViewDocument/{id}
        public async Task<IActionResult> ViewDocument(int id)
        {
            var claim = _claimService.GetClaimById(id);

            if (claim == null)
            {
                return NotFound();
            }

            if (claim.SupportingDocuments.Count == 0)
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
                TempData["ErrorMessage"] = $"Error viewing file: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}