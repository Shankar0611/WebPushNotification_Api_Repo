using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebPushNotification.Model;
using WebPushNotification.Service;

namespace WebPushNotification.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PushNotificationController : ControllerBase
    {
        private readonly IWebPushNotificationService _webPushNotificationService;
        public PushNotificationController(IWebPushNotificationService webPushNotificationService)
        {
            _webPushNotificationService = webPushNotificationService;
        }

        [HttpGet("getPatients")]
        public ActionResult Get() {
            return Ok(_webPushNotificationService.GetAllPatient());
        }

        [HttpPost("postToken/{patientId}")]
        public ActionResult Post(int patientId, PushRegistrationModelDTO patient)
        {
           var updatedPatient = _webPushNotificationService.SaveFcmToken(patientId, patient);
            return updatedPatient is null ? NotFound() : Ok(updatedPatient);
        }

        [HttpPost("join/{visitId}")]
        public async Task<IActionResult> DoctorJoin(string visitId)
        {
            bool result = await _webPushNotificationService.NotifyDoctorJoined(visitId);

            if (!result)
            {
                return NotFound("Patient not found.");
            }

            return Ok("Doctor joined. Push notification sent.");
        }
    }
}
