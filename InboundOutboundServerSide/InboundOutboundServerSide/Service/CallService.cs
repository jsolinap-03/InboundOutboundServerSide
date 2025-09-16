using InboundOutboundServerSide.Data;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace InboundOutboundServerSide.Service
{
    public class CallService
    {
        private readonly TwilioSettings _settings;

        public CallService(IOptions<TwilioSettings> options)
        {
            _settings = options.Value;
            TwilioClient.Init(_settings.AccountSid, _settings.AuthToken);
        }

        public string MakeCall(string toNumber)
        {
            var createOptions = new CreateCallOptions(
                to: new Twilio.Types.PhoneNumber(toNumber),
                from: new Twilio.Types.PhoneNumber(_settings.PhoneNumber))
            {
                Url = new Uri("https://demo.twilio.com/docs/voice.xml")
            };

            if (_settings.RecordCalls)
            {
                createOptions.Record = true; // start recording immediately
                if (!string.IsNullOrWhiteSpace(_settings.RecordingStatusCallbackUrl))
                {
                    // Twilio .NET SDK expects string for RecordingStatusCallback and List<string> for events.
                    createOptions.RecordingStatusCallback = _settings.RecordingStatusCallbackUrl;
                    createOptions.RecordingStatusCallbackEvent = new List<string> { "in-progress", "completed" };
                }
                if (!string.IsNullOrWhiteSpace(_settings.RecordingChannels))
                {
                    createOptions.RecordingChannels = _settings.RecordingChannels; // "mono" or "dual"
                }
            }

            var call = CallResource.Create(createOptions);

            return call.Sid;
        }
    }
}
