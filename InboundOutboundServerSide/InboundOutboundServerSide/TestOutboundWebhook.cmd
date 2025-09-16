@echo off
set NUMBER=+61424426988
set BASEURL=https://0c7889505e45.ngrok-free.app
set ENDPOINT=%BASEURL%/voice/outbound

echo POST %ENDPOINT% To=%NUMBER%
"%SystemRoot%\System32\curl.exe" -X POST "%ENDPOINT%" --data-urlencode "To=%NUMBER%"
echo.
echo If you see <Response> XML above, the webhook is reachable.
pause
