using Microsoft.AspNetCore.Mvc;

namespace InboundOutboundServerSide.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InboundVoiceController : ControllerBase
    {
        [HttpPost("inbound")]
        public IActionResult InboundCall()
        {
            var response = new Twilio.TwiML.VoiceResponse();
            response.Say("Hello! This is an inbound call handled by your server.");
            response.Play(new Uri("https://demo.twilio.com/docs/classic.mp3"));
            return Content(response.ToString(), "application/xml");
        }
    }
}
