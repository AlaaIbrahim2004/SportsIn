namespace SportsInDAL.Data.Entities.Enums
{
    /// <summary>
    /// Represents the lifecycle of a message for the "Tick" system.
    /// </summary>
    public enum MessageStatus
    {
        Sent = 1,      // One Tick: Received by the server
        Delivered = 2, // Two Ticks: Received by the recipient's device
        Seen = 3       // Blue Ticks: Read by the recipient
    }
}