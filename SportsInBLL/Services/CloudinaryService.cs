using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SportsInBLL.DTOs.Auth;
using SportsInBLL.Interfaces;
using SportsInBLL.Settings;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace SportsInBLL.Services
{

    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;
        private readonly CloudinarySettings _config;

        public CloudinaryService(IOptions<CloudinarySettings> config)
        {
            _config = config.Value;
            var acc = new Account(_config.CloudName, _config.ApiKey, _config.ApiSecret);
            _cloudinary = new Cloudinary(acc);
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            var uploadResult = new ImageUploadResult();
            if (file.Length > 0)
            {
                using var stream = file.OpenReadStream();
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    // Use 'Limit' to resize only if larger, and 'Quality("auto")' for best compression
                    Transformation = new Transformation().Quality("auto").FetchFormat("auto")
                    //Transformation = new Transformation().Width(800).Height(800).Crop("fill") // تحسين الصورة تلقائياً
                };
                uploadResult = await _cloudinary.UploadAsync(uploadParams);
            }
            return uploadResult.SecureUrl.ToString();
        }

        public async Task<string> UploadVideoAsync(IFormFile file)
        {
            var uploadResult = new VideoUploadResult();
            if (file.Length > 0)
            {
                using var stream = file.OpenReadStream();
                var uploadParams = new VideoUploadParams
                {
                    File = new FileDescription(file.FileName, stream)
                };
                uploadResult = await _cloudinary.UploadLargeAsync(uploadParams);
            }
            return uploadResult.SecureUrl.ToString();
        }

        public CloudinarySignatureDto GetUploadSignature()
        {
            // Step A: Get current Unix Timestamp (Required by Cloudinary to prevent expired requests)
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            // Step B: Define parameters that need to be signed. 
            // We only need the timestamp for basic secure uploads.
            var parameters = new Dictionary<string, object>
            {
                { "timestamp", timestamp }
            };

            // Step C: Generate the cryptographic signature using the hidden ApiSecret
            string signature = _cloudinary.Api.SignParameters(parameters);

            // Step D: Return the public data + the generated signature to the mobile app
            return new CloudinarySignatureDto
            {
                Signature = signature,
                Timestamp = timestamp,
                ApiKey = _config.ApiKey,
                CloudName = _config.CloudName
            };
        }

    }
}
