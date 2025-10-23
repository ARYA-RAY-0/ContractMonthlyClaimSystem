using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ContractMonthlyClaimSystem.Services
{
    public interface IFileService
    {
        Task<string> EncryptAndStoreFileAsync(IFormFile file, int claimId);
        Task<byte[]> DecryptFileAsync(string encryptedFileName);
        bool DeleteFile(string encryptedFileName);
        string GetContentType(string fileName);
    }
}