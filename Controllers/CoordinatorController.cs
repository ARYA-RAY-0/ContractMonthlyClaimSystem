using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Services;

namespace ContractMonthlyClaimSystem.Controllers
{
	public class CoordinatorController : Controller
	{
		private readonly IClaimService _claimService;
		private readonly IFileService _fileService;

		public CoordinatorController(IClaimService claimService, IFileService fileService)
		{
			_claimService = claimService;
			_fileService = fileService;
		}

		// GET: Coordinator
		public IActionResult Index()
		{
			var pendingClaims = _claimService.GetClaimsByStatus(ClaimStatus.Submitted);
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

		// POST: Coordinator/ApproveClaim/{id}
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult ApproveClaim(int id)
		{
			try
			{
				_claimService.UpdateClaimStatus(id, ClaimStatus.ApprovedByCoordinator);
				TempData["SuccessMessage"] = "Claim approved successfully! It has been sent to the Academic Manager for final approval.";
			}
			catch (Exception ex)
			{
				TempData["ErrorMessage"] = $"Error approving claim: {ex.Message}";
			}

			return RedirectToAction("Index");
		}

		// POST: Coordinator/RejectClaim/{id}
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

		// GET: Coordinator/ViewDocument/{id}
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