using Microsoft.AspNetCore.Http;
using SportsInBLL.DTOs.Auth;

namespace SportsInBLL.Interfaces
{
    public interface ICloudinaryService
    {
        Task<string> UploadImageAsync(IFormFile file);
        Task<string> UploadVideoAsync(IFormFile file);
        CloudinarySignatureDto GetUploadSignature();
    }
}
