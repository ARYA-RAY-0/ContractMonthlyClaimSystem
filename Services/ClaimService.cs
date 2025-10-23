using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Services
{
    public class ClaimService : IClaimService
    {
        private List<Claim> _claims;
        private readonly string _dataFilePath;
        private int _nextClaimId = 1;
        private int _nextDocumentId = 1;

        public ClaimService()
        {
            _dataFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "claims.json");
            Directory.CreateDirectory(Path.GetDirectoryName(_dataFilePath)!);
            _claims = LoadClaimsFromFile();
            UpdateNextIds();
        }

        public List<Claim> GetAllClaims()
        {
            return _claims.OrderByDescending(c => c.CreatedDate).ToList();
        }

        public Claim GetClaimById(int id)
        {
            return _claims.FirstOrDefault(c => c.ClaimId == id);
        }

        public void AddClaim(Claim claim)
        {
            claim.ClaimId = _nextClaimId++;
            claim.CreatedDate = DateTime.Now;
            claim.Status = ClaimStatus.Submitted;
            _claims.Add(claim);
            SaveChanges();
        }

        public void UpdateClaimStatus(int claimId, ClaimStatus newStatus)
        {
            var claim = GetClaimById(claimId);
            if (claim != null)
            {
                claim.Status = newStatus;
                SaveChanges();
            }
        }

        public List<Claim> GetClaimsByStatus(ClaimStatus status)
        {
            return _claims.Where(c => c.Status == status)
                         .OrderByDescending(c => c.CreatedDate)
                         .ToList();
        }

        public List<Claim> GetClaimsByLecturer(string lecturerEmail)
        {
            return _claims.Where(c => c.LecturerEmail == lecturerEmail)
                         .OrderByDescending(c => c.CreatedDate)
                         .ToList();
        }

        public void SaveChanges()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_claims, options);
            File.WriteAllText(_dataFilePath, json);
        }

        private List<Claim> LoadClaimsFromFile()
        {
            if (!File.Exists(_dataFilePath))
                return new List<Claim>();

            try
            {
                var json = File.ReadAllText(_dataFilePath);
                var claims = JsonSerializer.Deserialize<List<Claim>>(json) ?? new List<Claim>();
                return claims;
            }
            catch (Exception)
            {
                return new List<Claim>();
            }
        }

        private void UpdateNextIds()
        {
            if (_claims.Any())
            {
                _nextClaimId = _claims.Max(c => c.ClaimId) + 1;
                _nextDocumentId = _claims.SelectMany(c => c.SupportingDocuments)
                                       .Max(d => d?.SupportingDocumentId ?? 0) + 1;
            }
        }
    }
}