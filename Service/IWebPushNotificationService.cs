using WebPushNotification.Model;

namespace WebPushNotification.Service
{
    public interface IWebPushNotificationService
    {
        public List<PushRegistrationModel> GetAllPatient();

        public PushRegistrationModel SaveFcmToken(int id, PushRegistrationModelDTO patient);

        public Task<bool> NotifyDoctorJoined(string visitId);
    }
}
