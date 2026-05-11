using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.AdminDashBoard
{
    public class AdminContentListDto
    {
        public Guid Id { get; set; }
        public string ContentType { get; set; } = null!; // "Post", "Advertisement", "Opportunity", "Course"
        public string Title { get; set; } = null!;
        public string PublisherName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
