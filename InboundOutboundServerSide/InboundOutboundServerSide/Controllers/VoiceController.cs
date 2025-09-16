using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Twilio.TwiML;
using InboundOutboundServerSide.Data; // your TwilioSettings

namespace InboundOutboundServerSide.Controllers
{
    [ApiController]
    [Route("voice")]
    public class VoiceController : ControllerBase
    {
        private readonly TwilioSettings _settings;
        private readonly ILogger<VoiceController> _logger;

        public VoiceController(IOptions<TwilioSettings> options, ILogger<VoiceController> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        // Browser -> PSTN
        [HttpPost("outbound")]
        public IActionResult Outbound([FromForm(Name = "To")] string? toForm, [FromQuery(Name = "To")] string? toQuery)
        {
            try
            {
                var to = string.IsNullOrWhiteSpace(toForm) ? toQuery : toForm;
                _logger.LogInformation("/voice/outbound invoked. To(form)={ToForm} To(query)={ToQuery} Selected={Selected} CallerId={CallerId}", toForm, toQuery, to, _settings.PhoneNumber);
                var response = new VoiceResponse();
                if (!string.IsNullOrWhiteSpace(to))
                {
                    var dial = new Twilio.TwiML.Voice.Dial(callerId: _settings.PhoneNumber);
                    // Decide if dialing a client (no leading + and alphabetic) or PSTN number
                    if (to.StartsWith("+") && to.Length > 6)
                    {
                        dial.Number(to);
                    }
                    else
                    {
                        dial.Client(to);
                    }
                    response.Append(dial);
                }
                else
                {
                    _logger.LogWarning("/voice/outbound missing 'To' parameter");
                    response.Say("No destination provided.");
                }
                var xml = response.ToString();
                _logger.LogInformation("/voice/outbound TwiML response: {Xml}", xml);
                return Content(xml, "application/xml");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error building outbound TwiML");
                var error = new VoiceResponse();
                error.Say("Internal error");
                return Content(error.ToString(), "application/xml");
            }
        }

        // PSTN -> Browser
        [HttpPost("incoming")]
        public IActionResult Incoming()
        {
            _logger.LogInformation("Incoming call webhook triggered");

            var response = new VoiceResponse();
            var dial = new Twilio.TwiML.Voice.Dial();
            dial.Client(_settings.DefaultClientIdentity);
            response.Append(dial);

            return Content(response.ToString(), "application/xml");
        }
    }
}
