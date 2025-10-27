using SportsInBLL.DTOs;
using System.Threading.Tasks;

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
    }
}