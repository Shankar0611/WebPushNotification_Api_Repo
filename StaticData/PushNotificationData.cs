using WebPushNotification.Model;

namespace WebPushNotification.StaticData
{
   public static class PushNotificationData
    {
        public static List<PushRegistrationModel> RegisteredPatients = new()
    {
        new PushRegistrationModel
        {
            PatientId = 1,
            PatientName = "Arun Kumar",
            VisitId = "VISIT1001",
            FcmToken = "",
            IsNotificationEnabled = false
        },

        new PushRegistrationModel
        {
            PatientId = 2,
            PatientName = "Priya Sharma",
            VisitId = "VISIT1002",
            FcmToken = "",
            IsNotificationEnabled = false
        },

        new PushRegistrationModel
        {
            PatientId = 3,
            PatientName = "Rahul Verma",
            VisitId = "VISIT1003",
            FcmToken = "",
            IsNotificationEnabled = false
        },

        new PushRegistrationModel
        {
            PatientId = 4,
            PatientName = "Anitha",
            VisitId = "VISIT1004",
            FcmToken = "",
            IsNotificationEnabled = false
        },

        new PushRegistrationModel
        {
            PatientId = 5,
            PatientName = "Karthik",
            VisitId = "VISIT1005",
            FcmToken = "",
            IsNotificationEnabled = false
        }
    };
    }
}
