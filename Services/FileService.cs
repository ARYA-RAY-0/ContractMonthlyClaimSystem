using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace ContractMonthlyClaimSystem.Services
{
    public class FileService : IFileService
    {
        private readonly string _uploadPath;
        private readonly byte[] _encryptionKey;
        private readonly byte[] _iv;

        public FileService(IWebHostEnvironment environment)
        {
            _uploadPath = Path.Combine(environment.WebRootPath, "uploads", "encrypted");
            Directory.CreateDirectory(_uploadPath);

            // For demo purposes - in production, use proper key management
            _encryptionKey = new byte[32] {
                0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08,
                0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10,
                0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17, 0x18,
                0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F, 0x20
            };

            _iv = new byte[16] {
                0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x27, 0x28,
                0x29, 0x2A, 0x2B, 0x2C, 0x2D, 0x2E, 0x2F, 0x30
            };
        }

        public async Task<string> EncryptAndStoreFileAsync(IFormFile file, int claimId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            // Generate unique encrypted file name
            var fileExtension = Path.GetExtension(file.FileName);
            var encryptedFileName = $"{claimId}_{Guid.NewGuid()}{fileExtension}.encrypted";
            var encryptedFilePath = Path.Combine(_uploadPath, encryptedFileName);

            using (var inputStream = file.OpenReadStream())
            using (var outputStream = new FileStream(encryptedFilePath, FileMode.Create))
            using (var aes = Aes.Create())
            {
                aes.Key = _encryptionKey;
                aes.IV = _iv;

                using (var cryptoStream = new CryptoStream(outputStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    await inputStream.CopyToAsync(cryptoStream);
                }
            }

            return encryptedFileName;
        }

        public async Task<byte[]> DecryptFileAsync(string encryptedFileName)
        {
            var encryptedFilePath = Path.Combine(_uploadPath, encryptedFileName);

            if (!File.Exists(encryptedFilePath))
                throw new FileNotFoundException("Encrypted file not found");

            using (var inputStream = new FileStream(encryptedFilePath, FileMode.Open))
            using (var aes = Aes.Create())
            using (var memoryStream = new MemoryStream())
            {
                aes.Key = _encryptionKey;
                aes.IV = _iv;

                using (var cryptoStream = new CryptoStream(inputStream, aes.CreateDecryptor(), CryptoStreamMode.Read))
                {
                    await cryptoStream.CopyToAsync(memoryStream);
                }

                return memoryStream.ToArray();
            }
        }

        public bool DeleteFile(string encryptedFileName)
        {
            var filePath = Path.Combine(_uploadPath, encryptedFileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }

            return false;
        }

        public string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream"
            };
        }
    }
}