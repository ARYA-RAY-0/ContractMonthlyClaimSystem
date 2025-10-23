using System.Collections.Generic;
using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Services
{
	public interface IClaimService
	{
		List<Claim> GetAllClaims();
		Claim GetClaimById(int id);
		void AddClaim(Claim claim);
		void UpdateClaimStatus(int claimId, ClaimStatus newStatus);
		List<Claim> GetClaimsByStatus(ClaimStatus status);
		List<Claim> GetClaimsByLecturer(string lecturerEmail);
		void SaveChanges();
	}
}