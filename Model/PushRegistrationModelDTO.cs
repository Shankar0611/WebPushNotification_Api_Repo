namespace WebPushNotification.Model
{
    public class PushRegistrationModelDTO
    {
        public string PatientName { get; set; } = string.Empty;

        public string VisitId { get; set; } = string.Empty;

        public string FcmToken { get; set; } = string.Empty;

        public bool IsNotificationEnabled { get; set; }
    }
}
