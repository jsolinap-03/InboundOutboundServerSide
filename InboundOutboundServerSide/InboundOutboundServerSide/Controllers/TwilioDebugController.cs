using InboundOutboundServerSide.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace InboundOutboundServerSide.Controllers
{
    [ApiController]
    [Route("twilio-config")] // GET /twilio-config  (DO NOT expose publicly in production)
    public class TwilioDebugController : ControllerBase
    {
        private readonly TwilioSettings _settings;
        public TwilioDebugController(IOptions<TwilioSettings> options) => _settings = options.Value;

        [HttpGet]
        public IActionResult Get()
        {
            string Mask(string value, int show = 4)
            {
                if (string.IsNullOrWhiteSpace(value)) return null;
                if (value.Length <= show) return value;
                return value.Substring(0, show) + new string('*', value.Length - show);
            }

            return Ok(new
            {
                AccountSid = Mask(_settings.AccountSid),
                ApiKeySid = Mask(_settings.ApiKeySid),
                ApiKeySecretPresent = !string.IsNullOrWhiteSpace(_settings.ApiKeySecret),
                TwimlAppSid = Mask(_settings.TwimlAppSid),
                PhoneNumber = _settings.PhoneNumber,
                RecordCalls = _settings.RecordCalls,
                DefaultClientIdentity = _settings.DefaultClientIdentity
            });
        }
    }
}
