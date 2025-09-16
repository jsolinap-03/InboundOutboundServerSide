# InboundOutboundServerSide (Twilio Voice WebRTC + PSTN)

A .NET 8 Web API that issues Twilio Voice access tokens to the browser, serves TwiML for WebRTC → PSTN / PSTN → WebRTC calls, and exposes a simple test page (`/webrtc-test.html`).

## Features
- Generate Access Tokens (VoiceGrant) for a browser identity.
- WebRTC test page using Twilio Voice JS SDK (locally hosted file).
- Outbound browser → PSTN call via TwiML `<Dial><Number>`.
- Inbound PSTN → browser (dial client identity) example.
- Optional call recording flags (REST call path if used).
- Diagnostic in‑memory log endpoint `/internal/logs` (dev only).

## Architecture Flow
Browser (fetch /token) → Access Token (with TwiML App SID) → Twilio Voice signaling → Twilio requests `/voice/outbound` → Your API returns TwiML → Twilio dials PSTN number.

## Prerequisites
| Requirement | Notes |
|-------------|-------|
| .NET 8 SDK | Build & run API |
| Twilio Account | Trial or upgraded |
| Twilio Voice‑capable Phone Number | Purchased or trial verified |
| Twilio API Key (SK...) & Secret | Create under Console > API Keys (Standard) |
| TwiML App (AP...) | Points to `/voice/outbound` on your public tunnel |
| ngrok (or similar) | Public HTTPS URL for TwiML callbacks |

## Twilio Setup (per developer)
1. Log into Twilio Console.
2. Buy (or verify) a Voice number.
3. Create an API Key & Secret (record both; secret is shown once).
4. Create a TwiML App (Voice > TwiML Apps):
   - Request URL (POST): `https://<your-ngrok-domain>/voice/outbound`
   - Note the **TwiML App SID** (AP...).
5. (Trial) Verify destination numbers you will dial OR upgrade the project.
6. (If needed) Enable destination country in Voice Geo Permissions.

## Local Configuration
Never commit real credentials. Use environment variables or `dotnet user-secrets`.

Environment variable names (matching `TwilioSettings`):
```
Twilio__AccountSid=ACxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
Twilio__AuthToken=your_auth_token
Twilio__PhoneNumber=+1XXXXXXXXXX
Twilio__ApiKeySid=SKxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
Twilio__ApiKeySecret=your_api_key_secret
Twilio__TwimlAppSid=APxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
Twilio__DefaultClientIdentity=agent
Twilio__RecordCalls=false
```

User‑secrets example (from project directory):
```
dotnet user-secrets set "Twilio:AccountSid" "AC..."
dotnet user-secrets set "Twilio:AuthToken" "..."
dotnet user-secrets set "Twilio:PhoneNumber" "+1..."
dotnet user-secrets set "Twilio:ApiKeySid" "SK..."
dotnet user-secrets set "Twilio:ApiKeySecret" "..."
dotnet user-secrets set "Twilio:TwimlAppSid" "AP..."
```

Provide an `appsettings.Sample.json` (not included here) with placeholders if desired.

## Running
1. Restore & build:
   ```
   dotnet restore
   dotnet run --launch-profile http
   ```
   (http profile exposes `http://localhost:5030`)
2. Start tunnel:
   ```
   ngrok http 5030
   ```
3. Update your TwiML App Request URL to the new `https://<id>.ngrok-free.app/voice/outbound` (POST).
4. Browse to: `http://localhost:5030/webrtc-test.html?debug=1`.
5. Click **Init Device** (grants mic permission & registers). Status should show *Registered*.
6. Enter an E.164 phone number (verified if trial) and press **Call**.

## Verifying the Flow
- Check ngrok inspector (http://127.0.0.1:4040) → you should see a POST `/voice/outbound` (200).
- Open `/internal/logs` to view recent server logs (development only).
- If call fails, inspect Twilio Console > Monitor > Voice Logs for detailed error code.

## Troubleshooting
| Symptom | Likely Cause | Fix |
|---------|--------------|-----|
| No POST in ngrok on call | Token uses wrong TwiML App SID | Ensure `TwimlAppSid` matches the App you configured; regenerate token |
| 31000 General Error | Trial restriction / geo / unverified number | Verify number or upgrade; enable country in Geo Permissions |
| TwiML shows `<Client>` instead of `<Number>` | Plus sign lost | Ensure E.164 has `+`, or URL‑encode `+` when manual testing |
| 405 Method Not Allowed | Using GET instead of POST | TwiML App must be POST; script should POST |
| Device never registers | SDK not loaded / mic blocked | Confirm local `twilio.min.js` path & allow microphone |
| 11200 HTTP retrieval in Debugger | Tunnel down or wrong URL | Restart ngrok & update TwiML App |

## Security Notes
- Do not expose API Key Secret, Auth Token, or Account SID publicly.
- Restrict recording / status callback URLs to HTTPS endpoints you control.
- Consider rotating API Keys periodically.

## Extending
- Add status callback: include `statusCallback` attribute on `<Dial>` or create a REST call workflow.
- Support multiple identities by letting user choose identity in the test page.
- Add JWT expiration shortening (default 1 hour via library) and refresh logic.

## License
MIT (add a LICENSE file if needed).

## Quick Checklist (for new contributor)
- [ ] Set all Twilio environment vars
- [ ] Run app & ngrok
- [ ] Configure TwiML App URL
- [ ] Load test page & init device
- [ ] Place test call
- [ ] Confirm POST + Voice log success

Happy hacking!
