using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs; // <-- عشان الـ DTOs
using SportsInBLL.Interfaces; // <-- عشان IAuthService

namespace SportsInPL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService; // بنعمل Inject للـ Service

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // --- Endpoint تسجيل اللاعب ---
        [HttpPost("register/player")]
        public async Task<IActionResult> RegisterPlayer([FromBody] PlayerRegisterDto model)
        {
            // الـ Validation هيشتغل أوتوماتيك بسبب [ApiController]
            // بننادي الـ Service وهو اللي بيعمل كل الشغل
            var response = await _authService.RegisterPlayerAsync(model);

            // بنرجع الرد اللي جاي من الـ Service زي ما هو
            if (response.IsSuccess)
                return Ok(response); // بيرجع 200 OK ومعاه الـ JSON بتاع النجاح

            return BadRequest(response); // بيرجع 400 Bad Request ومعاه الـ JSON بتاع الفشل
        }

        // --- Endpoint تسجيل المدرب ---
        [HttpPost("register/coach")]
        public async Task<IActionResult> RegisterCoach([FromBody] CoachRegisterDto model)
        {
            var response = await _authService.RegisterCoachAsync(model);
            if (response.IsSuccess)
                return Ok(response);
            return BadRequest(response);
        }

        // --- Endpoint تسجيل السكوت ---
        [HttpPost("register/scout")]
        public async Task<IActionResult> RegisterScout([FromBody] ScoutRegisterDto model)
        {
            var response = await _authService.RegisterScoutAsync(model);
            if (response.IsSuccess)
                return Ok(response);
            return BadRequest(response);
        }

        // --- Endpoint تسجيل النادي ---
        [HttpPost("register/club")]
        public async Task<IActionResult> RegisterClub([FromBody] ClubRegisterDto model)
        {
            var response = await _authService.RegisterClubAsync(model);
            if (response.IsSuccess)
                return Ok(response);
            return BadRequest(response);
        }

        // --- Endpoint تسجيل المؤسسة ---
        [HttpPost("register/institute")]
        public async Task<IActionResult> RegisterInstitute([FromBody] InstituteRegisterDto model)
        {
            var response = await _authService.RegisterInstituteAsync(model);
            if (response.IsSuccess)
                return Ok(response);
            return BadRequest(response);
        }

        // --- Endpoint تسجيل الآخرين (اليوزر العادي) ---
        [HttpPost("register/other")]
        public async Task<IActionResult> RegisterOther([FromBody] OtherRegisterDto model)
        {
            var response = await _authService.RegisterOtherAsync(model);
            if (response.IsSuccess)
                return Ok(response);
            return BadRequest(response);
        }

        // TODO: هنا هنعمل الـ Endpoint بتاع اللوجين ([HttpPost("login")])
        // وده اللي زميلك هيعمله (أو ممكن نعمله بعدين)

        [HttpPost("login")]
        // شيلنا ActionResult<T> عشان هنرجع يا Ok يا BadRequest
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            // 1. نادي الـ Service عادي
            var response = await _authService.LoginAsync(loginDto);

            // 2. بص جوه "الظرف"
            if (!response.IsSuccess)
            {
                // 3. لو فشل، رجع Status 400 ومعاه الظرف (اللي فيه الأسباب)
                // دي بالظبط زي ما الـ Register شغالة
                return BadRequest(response);
            }

            // 4. لو نجح، رجع Status 200 ومعاه الظرف (اللي فيه التوكن)
            return Ok(response);
        }


        // --- Endpoint 1: طلب إعادة التعيين ---
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto model)
        {
            var response = await _authService.ForgotPasswordAsync(model.Email);

            // ★★★ التعديل هنا ★★★
            // بنشيك على الظرف زي اللوجين بالظبط
            if (response.IsSuccess)
                return Ok(response); // هيرجع 200 لو الإيميل موجود واتبعت

            return BadRequest(response); // هيرجع 400 لو الإيميل مش موجود
        }

        // --- Endpoint 2: التحقق من الكود (عشان فلاتر) ---
        [HttpPost("verify-reset-code")]
        public async Task<IActionResult> VerifyPasswordResetCode([FromBody] VerifyCodeDto model)
        {
            var response = await _authService.VerifyPasswordResetCodeAsync(model);

            if (response.IsSuccess)
                return Ok(response); // بيرجع 200 لو الكود صح

            return BadRequest(response); // بيرجع 400 لو الكود غلط أو منتهي
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
        {
            var response = await _authService.ResetPasswordAsync(model);

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response); // لو التوكن غلط أو الباسورد مش متطابق
        }

        // --- Endpoint 3: اللوجين بجوجل ---
        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto model)
        {
            var response = await _authService.GoogleLoginAsync(model.IdToken);

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response); // لو التوكن بتاع جوجل غلط
        }


        [HttpPost("send-gmail-code")]
        public async Task<IActionResult> SendCode([FromQuery] string email)
        {
            var result = await _authService.SendVerificationCodeToGmailAsync(email);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPost("confirm-gmail-code")]
        public async Task<IActionResult> ConfirmCode([FromQuery] string email, [FromQuery] string code)
        {
            var result = await _authService.ConfirmGmailCodeAsync(email, code);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}