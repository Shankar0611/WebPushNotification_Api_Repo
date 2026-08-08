namespace WebPushNotification.Model
{
    public class PushRegistrationModel
    {
        public int PatientId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public string VisitId { get; set; } = string.Empty;

        public string FcmToken { get; set; } = string.Empty;

        public bool IsNotificationEnabled { get; set; }
    }
}
