namespace PetHealth.Api.Models.Domain
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }

        public string Message { get; set; } = null!;
        public string NotificationType { get; set; }
        public bool IsSent { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation
        public User User { get; set; } = null!;
    }

}
