using AutoMapper;
using SportsInBLL.DTOs.Achievements;
using SportsInBLL.DTOs.Shared;
using SportsInDAL.Data.Entities;

namespace SportsInBLL.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<AppUser, UserSummaryDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.Name.FirstName} {src.Name.SecondName}"))
                .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePicture));


            CreateMap<Achievement, AchievementResponseDto>()
                .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => src.AppUser));


            CreateMap<AchievementDetailsFormDto, Achievement>()
                .ForMember(dest => dest.MediaUrl, opt => opt.Ignore());
        }
    }
}
