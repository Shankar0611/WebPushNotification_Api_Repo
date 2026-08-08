using FirebaseAdmin.Messaging;
using WebPushNotification.Model;
using WebPushNotification.StaticData;

namespace WebPushNotification.Service
{
    public class WebPushNotificationService : IWebPushNotificationService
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

        public List<PushRegistrationModel> GetAllPatient()
        {
            return RegisteredPatients.ToList();
        }

        public PushRegistrationModel SaveFcmToken(int patientId, PushRegistrationModelDTO patient)
        {
            var matchedPatient = RegisteredPatients.Where(patient => patient.PatientId == patientId).FirstOrDefault();
            if(matchedPatient is null)
            {
                return null;
            }

            matchedPatient.PatientName = patient.PatientName;
            matchedPatient.VisitId = patient.VisitId;
            matchedPatient.IsNotificationEnabled = patient.IsNotificationEnabled;
            matchedPatient.FcmToken = patient.FcmToken;

            return matchedPatient;
        }

        public async Task<bool> NotifyDoctorJoined(string visitId)
        {
            var patient = RegisteredPatients.Where(x => x.VisitId == visitId).FirstOrDefault();

            if (patient == null)
                return false;

            if (string.IsNullOrWhiteSpace(patient.FcmToken))
                return false;

            var message = new Message
            {
                Token = patient.FcmToken,

                Notification = new Notification
                {
                    Title = "Doctor Joined",
                    Body = $"{patient.PatientName}, your doctor is waiting."
                },

                Data = new Dictionary<string, string>
            {
                { "visitId", patient.VisitId },
                { "patientId", patient.PatientId.ToString() },
                { "screen", "waiting-room" }
            }
            };

            string response =
                await FirebaseMessaging.DefaultInstance.SendAsync(message);

            Console.WriteLine(response);

            return true;
        }
    }
}
