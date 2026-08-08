namespace WebPushNotification.Model
{
    public class SendNotificationModel
    {
        public int PatientId { get; set; }

        public string VisitId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;
    }
}
