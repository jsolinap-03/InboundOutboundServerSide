using InboundOutboundServerSide.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Twilio.Jwt.AccessToken;

namespace InboundOutboundServerSide.Controllers
{
    [ApiController]
    [Route("token")] // GET /token?identity=alice
    public class TokenController : ControllerBase
    {
        private readonly TwilioSettings _settings;
        public TokenController(IOptions<TwilioSettings> options)
        {
            _settings = options.Value;
        }

        [HttpGet]
    public IActionResult GetToken([FromQuery] string? identity, [FromQuery] int? debug)
        {
            var clientIdentity = string.IsNullOrWhiteSpace(identity) ? _settings.DefaultClientIdentity : identity.Trim();

            // Basic presence checks
            if (string.IsNullOrWhiteSpace(_settings.AccountSid)) return BadRequest("Missing AccountSid.");
            if (string.IsNullOrWhiteSpace(_settings.ApiKeySid)) return BadRequest("Missing ApiKeySid.");
            if (string.IsNullOrWhiteSpace(_settings.ApiKeySecret)) return BadRequest("Missing ApiKeySecret.");
            if (string.IsNullOrWhiteSpace(_settings.TwimlAppSid)) return BadRequest("Missing TwimlAppSid.");

            // Pattern validation to catch placeholders / wrong values early
            if (!_settings.AccountSid.StartsWith("AC")) return BadRequest("AccountSid should start with 'AC'.");
            if (!_settings.ApiKeySid.StartsWith("SK")) return BadRequest("ApiKeySid should start with 'SK' (create a Standard API Key in Console).");
            if (!_settings.TwimlAppSid.StartsWith("AP")) return BadRequest("TwimlAppSid should start with 'AP'.");
            if (_settings.ApiKeySecret.Contains("YOUR_API_KEY_SECRET", StringComparison.OrdinalIgnoreCase)) return BadRequest("ApiKeySecret placeholder still present.");

            // Voice grant
            var grant = new VoiceGrant
            {
                OutgoingApplicationSid = _settings.TwimlAppSid,
                IncomingAllow = true
            };

            try
            {
                var grants = new HashSet<IGrant> { grant };
                // Correct order per Twilio .NET SDK: (accountSid, apiKeySid, apiKeySecret, identity, grants)
                var token = new Token(_settings.AccountSid, _settings.ApiKeySid, _settings.ApiKeySecret, clientIdentity, grants: grants);
                var jwt = token.ToJwt();

                if (debug.HasValue && (debug.Value == 1 || debug.Value == 2))
                {
                    // Decode (without verifying) for troubleshooting. This is safe for diagnostics only.
                    string headerJson = string.Empty;
                    string payloadJson = string.Empty;
                    string? iss = null; string? sub = null; string? exp = null; string? iat = null;
                    try
                    {
                        var parts = jwt.Split('.');
                        if (parts.Length >= 2)
                        {
                            headerJson = System.Text.Json.JsonSerializer.Serialize(System.Text.Json.JsonDocument.Parse(System.Text.Encoding.UTF8.GetString(Base64UrlDecode(parts[0]))), new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                            var payloadDoc = System.Text.Json.JsonDocument.Parse(System.Text.Encoding.UTF8.GetString(Base64UrlDecode(parts[1])));
                            payloadJson = System.Text.Json.JsonSerializer.Serialize(payloadDoc, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                            if (payloadDoc.RootElement.TryGetProperty("iss", out var issEl)) iss = issEl.GetString();
                            if (payloadDoc.RootElement.TryGetProperty("sub", out var subEl)) sub = subEl.GetString();
                            if (payloadDoc.RootElement.TryGetProperty("exp", out var expEl)) exp = expEl.GetRawText();
                            if (payloadDoc.RootElement.TryGetProperty("iat", out var iatEl)) iat = iatEl.GetRawText();
                        }
                    }
                    catch { }

                    return Ok(new
                    {
                        identity = clientIdentity,
                        token = jwt,
                        header = headerJson,
                        payload = payloadJson,
                        iss,
                        sub,
                        exp,
                        iat,
                        info = "Token generated successfully (debug)"
                    });
                }

                return Ok(new { identity = clientIdentity, token = jwt, applicationSid = _settings.TwimlAppSid, info = "Token generated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Token generation failed", detail = ex.Message });
            }
        }

        private static byte[] Base64UrlDecode(string input)
        {
            int mod = input.Length % 4;
            if (mod == 2) input += "==";
            else if (mod == 3) input += "=";
            // if mod==0 or 1 (1 shouldn't happen in valid base64url), leave as-is
            var padded = input.Replace('-', '+').Replace('_', '/');
            return Convert.FromBase64String(padded);
        }
    }
}
