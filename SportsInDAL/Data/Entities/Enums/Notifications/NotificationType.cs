using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInDAL.Data.Entities.Enums.Notifications
{
    public enum NotificationType
    {
        // --- Social & Network (Requests Tab) ---
        ConnectionRequest = 1,
        ConnectionAccepted = 2,
        Follow = 3,

        // --- Engagement (Reactions Tab) ---
        PostLike = 4,
        PostComment = 5,

        // --- Core Business (Opportunities Tab) ---
        OpportunityNew = 6,
        OpportunityApplied = 7,
        OpportunityAccepted = 8,
        OpportunityRejected = 9,

        // --- Groups & Teams ---
        GroupInvitation = 10,

        // --- System ---
        SystemAlert = 11,

        // --- Courses (Marketplace) ---
        CoursePublished = 12,    // Coach published a new course
        CoursePurchased = 13,     // Someone bought a course
        CourseLessonAdded = 14,


        AdLike = 15,
        AdComment = 16,

        //Analaysis
        AnalysisCompleted= 17,
        AnalysisFailed= 18,


    }
}
