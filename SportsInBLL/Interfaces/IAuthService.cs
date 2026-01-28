using SportsInBLL.DTOs;

namespace SportsInBLL.Interfaces
{
    // ده الـ Interface اللي الـ Controller هيتعامل معاه
    public interface IAuthService
    {
        // كل فانكشن بتاخد الـ DTO بتاعها وبترجع الرد الموحد
        Task<AuthResponseDto> RegisterPlayerAsync(PlayerRegisterDto model);
        Task<AuthResponseDto> RegisterCoachAsync(CoachRegisterDto model);
        Task<AuthResponseDto> RegisterScoutAsync(ScoutRegisterDto model);
        Task<AuthResponseDto> RegisterClubAsync(ClubRegisterDto model);
        Task<AuthResponseDto> RegisterInstituteAsync(InstituteRegisterDto model);
        Task<AuthResponseDto> RegisterOtherAsync(OtherRegisterDto model);

        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);

        Task<AuthResponseDto> ForgotPasswordAsync(string email);
        Task<AuthResponseDto> VerifyPasswordResetCodeAsync(VerifyCodeDto model);
        Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto model);

        Task<AuthResponseDto> GoogleLoginAsync(string idToken);

        Task<AuthResponseDto> SendVerificationCodeToGmailAsync(string email);
        Task<AuthResponseDto> ConfirmGmailCodeAsync(string email, string code);
        // ملاحظة: فانكشن GenerateJwtToken مش بنحطها في الإنترفيس
        // لأنها "فانكشن مساعدة" داخلية بيستخدمها اللوجين، 
        // مش وظيفة أساسية بنقدمها لباقي أجزاء البرنامج.
    }
}