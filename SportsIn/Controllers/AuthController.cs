using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs; // <-- عشان الـ DTOs
using SportsInBLL.Interfaces; // <-- عشان IAuthService
using System.Threading.Tasks;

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
    }
}