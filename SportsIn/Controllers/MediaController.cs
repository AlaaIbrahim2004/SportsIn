using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.Interfaces;

namespace SportsInPL.Controllers
{
    // 4. The Controller Endpoint exposed to the Mobile App
    [Route("api/[controller]")]
    [ApiController]
    public class MediaController : ControllerBase
    {
        private readonly ICloudinaryService _cloudinaryService;

        public MediaController(ICloudinaryService cloudinaryService)
        {
            _cloudinaryService = cloudinaryService;
        }

        /// <summary>
        /// Generates a secure signature allowing the mobile app to upload files directly to Cloudinary.
        /// </summary>
        [HttpGet("upload-signature")]
        [AllowAnonymous] // Anyone attempting to register can get a signature
        public IActionResult GetSignature()
        {
            // Call the service to generate the signature
            var signatureData = _cloudinaryService.GetUploadSignature();

            // Return 200 OK with the data
            return Ok(new
            {
                message = "Signature generated successfully",
                data = signatureData
            });
        }
    }
}
