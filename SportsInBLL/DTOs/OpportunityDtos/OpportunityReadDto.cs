using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.OpportunityDtos
{
    public class OpportunityReadDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!; // e.g., "Football Coach - Youth Academy"
        public string PublisherName { get; set; } = null!; // e.g., "Elite Youth Football Club"
        public string? MediaUrl { get; set; } // The image on the right of the card
        public bool IsOwner { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
