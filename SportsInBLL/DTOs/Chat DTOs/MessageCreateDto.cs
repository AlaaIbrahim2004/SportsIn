using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Chat_DTOs
{
    /// <summary>
    /// DTO for sending a new message. Includes validation rules.
    /// </summary>
    public class MessageCreateDto
    {
        [StringLength(2000, ErrorMessage = "Message content cannot exceed 2000 characters.")]
        public string? Content { get; set; }

        // The media file to be uploaded to Cloudinary
        public IFormFile? Attachment { get; set; }

        // Logic check: User must provide either a ReceiverId or a GroupId
        public string? ReceiverId { get; set; }
        public Guid? GroupId { get; set; }

        public bool IsValid() => !string.IsNullOrWhiteSpace(Content) || Attachment != null;
    }

}
