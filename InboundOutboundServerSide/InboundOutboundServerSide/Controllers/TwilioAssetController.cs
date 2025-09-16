using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace InboundOutboundServerSide.Controllers
{
    [ApiController]
    [Route("internal/download-twilio-sdk")] // GET /internal/download-twilio-sdk?version=2.7.3
    public class TwilioAssetController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private static readonly HttpClient _http = new HttpClient();
        public TwilioAssetController(IWebHostEnvironment env) { _env = env; }

        [HttpGet]
        public async Task<IActionResult> Download([FromQuery] string version = "2.7.3")
        {
            if (string.IsNullOrWhiteSpace(version)) version = "2.7.3";
            var fileName = "twilio.min.js";
            var targetDir = Path.Combine(_env.WebRootPath, "lib", "twilio");
            Directory.CreateDirectory(targetDir);
            var targetPath = Path.Combine(targetDir, fileName);

            if (System.IO.File.Exists(targetPath))
            {
                var lenExisting = new FileInfo(targetPath).Length;
                return Ok(new { status = "exists", path = $"/lib/twilio/{fileName}", bytes = lenExisting });
            }

            // Try primary then secondary
            var primary = $"https://media.twiliocdn.com/sdk/js/voice/releases/{version}/twilio.min.js";
            var secondary = $"https://sdk.twilio.com/js/voice/releases/{version}/twilio.min.js";
            byte[] data;
            try
            {
                data = await _http.GetByteArrayAsync(primary);
            }
            catch
            {
                try { data = await _http.GetByteArrayAsync(secondary); }
                catch (Exception ex2) { return StatusCode(502, new { error = "Download failed from both CDNs", detail = ex2.Message }); }
            }

            if (data.Length < 50_000) // sanity check; expected >100KB
            {
                return StatusCode(500, new { error = "Downloaded file unexpectedly small", size = data.Length });
            }

            await System.IO.File.WriteAllBytesAsync(targetPath, data);
            return Ok(new { status = "downloaded", path = $"/lib/twilio/{fileName}", bytes = data.Length, version });
        }
    }
}
