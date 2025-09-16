using InboundOutboundServerSide.Service;
using Microsoft.AspNetCore.Mvc;

namespace InboundOutboundServerSide.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OutboundVoiceContoller : ControllerBase
    {
        private readonly CallService _callService;

        public OutboundVoiceContoller(CallService callService)
        {
            _callService = callService;
        }

        [HttpPost("{toNumber}")]
        public IActionResult MakeCall(string toNumber)
        {
            var sid = _callService.MakeCall(toNumber);
            return Ok(new { CallSid = sid });
        }
    }
}
