using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Chat_DTOs
{
    public class ChatGroupCreateDto
    {
        [Required(ErrorMessage = "Group title is required.")]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        // The file to be uploaded to Cloudinary
        public IFormFile? GroupPhoto { get; set; }

        // Initial members to add to the group
        [Required(ErrorMessage = "At least one member must be added.")]
        [MinLength(1, ErrorMessage = "At least one member must be added.")]
        public List<string> MemberIds { get; set; } = new List<string>();

        // Visibility settings based on Figma (Public, Friends, etc.)
        public string? Visibility { get; set; } = "Public";
    }

}
