using AutoMapper;
using SportsInBLL.DTOs.Achievements;
using SportsInBLL.DTOs.Courses;
using SportsInBLL.DTOs.Shared;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Achievements;
using SportsInDAL.Data.Entities.Courses;

namespace SportsInBLL.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // --- Existing User & Achievement Mappings ---
            CreateMap<AppUser, UserSummaryDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.Name.FirstName} {src.Name.SecondName}"))
                .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePicture));


            CreateMap<Achievement, AchievementResponseDto>()
                .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => src.AppUser));


            CreateMap<AchievementDetailsFormDto, Achievement>()
                .ForMember(dest => dest.MediaUrl, opt => opt.Ignore());


            // --- Course Mappings ---
            CreateMap<Course, CourseResponseDto>()
                .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => src.AppUser))
                .ForMember(dest => dest.LessonsCount, opt => opt.MapFrom(src => src.Lessons.Count))
                .ForMember(dest => dest.EnrolledUsersCount, opt => opt.MapFrom(src => src.Enrollments.Count))
                // Contextual fields ignored here; they will be calculated manually in the Service Logic
                .ForMember(dest => dest.IsEnrolled, opt => opt.Ignore())
                .ForMember(dest => dest.IsOwner, opt => opt.Ignore())
                .ForMember(dest => dest.Progress, opt => opt.Ignore());

            CreateMap<CourseFormDto, Course>()
                .ForMember(dest => dest.ThumbnailUrl, opt => opt.Ignore());

            // --- Lesson Mappings ---
            CreateMap<Lesson, LessonResponseDto>()
                // User-specific fields are ignored and will be mapped from UserLessonProgress in Service
                .ForMember(dest => dest.IsWatched, opt => opt.Ignore())
                .ForMember(dest => dest.WatchedTime, opt => opt.Ignore())
                .ForMember(dest => dest.VideoZoomScale, opt => opt.Ignore());

            CreateMap<LessonFormDto, Lesson>()
                .ForMember(dest => dest.VideoUrl, opt => opt.Ignore());
        }
    }
}
