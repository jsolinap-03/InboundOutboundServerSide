using InboundOutboundServerSide.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace InboundOutboundServerSide.Controllers;

[ApiController]
[Route("diag")] // /diag/info
public class DiagnosticController : ControllerBase
{
    private readonly TwilioSettings _settings;
    public DiagnosticController(IOptions<TwilioSettings> opt) => _settings = opt.Value;

    [HttpGet("info")]
    public IActionResult Info()
    {
        return Ok(new {
            accountSid = Mask(_settings.AccountSid),
            apiKeySid = Mask(_settings.ApiKeySid),
            twimlAppSid = _settings.TwimlAppSid,
            phoneNumber = _settings.PhoneNumber,
            defaultClient = _settings.DefaultClientIdentity,
            recordCalls = _settings.RecordCalls
        });
    }

    private static string? Mask(string? v)
    {
        if (string.IsNullOrWhiteSpace(v) || v.Length < 6) return v;
        return v.Substring(0,4) + "..." + v.Substring(v.Length-4);
    }
}