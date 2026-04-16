using SportsInDAL.Data.Entities.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities.Chat

{
    /// <summary>
    /// Updated Message Entity using Guid for ID consistency.
    /// Handles the "Two Pillars" logic: Private (ReceiverId) vs Group (GroupId).
    /// </summary>
    public class Message
    {
        // Changed to Guid for global uniqueness and security
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Content { get; set; } = null!;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public MessageStatus Status { get; set; } = MessageStatus.Sent;

        // Track precisely when the message reached the device and when it was opened
        public DateTime? DeliveredAt { get; set; }
        public DateTime? SeenAt { get; set; }

        // --- EDITING SUPPORT ---
        // Indicates if the message was modified by the sender
        public bool IsEdited { get; set; } = false;
        public DateTime? UpdatedAt { get; set; }

        // --- DELETING SUPPORT (Soft Delete) ---
        // We use Soft Delete (IsDeleted) so we don't actually remove data from DB, 
        // but we hide it from the UI. This is standard in professional apps.
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }



        // This holds the URL returned from Cloudinary after backend upload
        public string? AttachmentUrl { get; set; }

        // Always required: Who sent the message?
        public string SenderId { get; set; } = null!;
        [ForeignKey("SenderId")]
        public virtual AppUser Sender { get; set; } = null!;

        // Pillar 1: Private Chat
        // If this is set, GroupId must be null.
        public string? ReceiverId { get; set; }
        [ForeignKey("ReceiverId")]
        public virtual AppUser? Receiver { get; set; }

        // Pillar 2: Group Chat
        // If this is set, ReceiverId must be null.
        public Guid? GroupId { get; set; }
        [ForeignKey("GroupId")]
        public virtual ChatGroup? Group { get; set; }
    }
}