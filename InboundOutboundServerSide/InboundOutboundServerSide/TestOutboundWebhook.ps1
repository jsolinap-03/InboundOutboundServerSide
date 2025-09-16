# Simple test script for Twilio outbound TwiML endpoint
param(
    [string]$Number = "%2B61424426988",
    [string]$BaseUrl = "https://c9fe22d6220d.ngrok-free.app"
)

$endpoint = "$BaseUrl/voice/outbound"
Write-Host "POST $endpoint To=$Number" -ForegroundColor Cyan

try {
    $response = Invoke-WebRequest -Uri $endpoint -Method POST -ContentType "application/x-www-form-urlencoded" -Body "To=$Number" -ErrorAction Stop
    Write-Host "Status: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "Raw Response:" -ForegroundColor Yellow
    Write-Host $response.Content
} catch {
    Write-Host "Request failed: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.ErrorDetails.Message) { Write-Host $_.ErrorDetails.Message }
    exit 1
}
