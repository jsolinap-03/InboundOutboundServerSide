namespace InboundOutboundServerSide.Data
{
    public class TwilioSettings
    {
        public string AccountSid { get; set; }
        public string AuthToken { get; set; }
        public string PhoneNumber { get; set; }
    // If true, outbound calls will be recorded via the Twilio Call Create API 'record' flag.
    public bool RecordCalls { get; set; } = false;
    // Optional: Twilio will POST recording status events here (e.g. completed). Must be publicly reachable.
    public string RecordingStatusCallbackUrl { get; set; }
    // Optional: mono or dual (separate tracks). Valid values: "mono", "dual". Leave null to accept Twilio default.
    public string RecordingChannels { get; set; }
    // WebRTC (Twilio Client) settings
    public string ApiKeySid { get; set; }      // Create in Console: API Keys
    public string ApiKeySecret { get; set; }   // Keep secret! Use env vars in production.
    public string TwimlAppSid { get; set; }    // TwiML Application SID for Voice
    public string DefaultClientIdentity { get; set; } = "agent"; // Browser identity for inbound
    }
}
