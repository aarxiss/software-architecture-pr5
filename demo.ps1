param([string]$BaseUrl = 'http://localhost:5080', [switch]$StepByStep)
$ErrorActionPreference = 'Stop'
function Next-Step { if ($StepByStep) { Read-Host 'Enter - наступний крок' | Out-Null } }
function Send-Demo($Path, $Body) {
    try {
        Invoke-RestMethod -Uri "$BaseUrl$Path" -Method Post -ContentType 'application/json; charset=utf-8' -Body ([System.Text.Encoding]::UTF8.GetBytes(($Body | ConvertTo-Json))) | ConvertTo-Json -Depth 5
    } catch {
        $message = $_.ErrorDetails.Message
        try { $message = ($message | ConvertFrom-Json).error } catch { }
        Write-Host "HTTP $([int]$_.Exception.Response.StatusCode): $message"
    }
}

Write-Host '1. Створюємо майстер-клас з одним місцем'
$workshop = Invoke-RestMethod -Uri "$BaseUrl/workshops" -Method Post -ContentType 'application/json' -Body '{"title":"Гончарство для початківців","description":"Практичне заняття","capacity":1}'
$workshop | ConvertTo-Json
$attendee = [guid]::NewGuid().ToString()
Next-Step
Write-Host '2. Перша реєстрація: успіх'
Send-Demo "/workshops/$($workshop.id)/registrations" @{ attendeeId = $attendee }
Next-Step
Write-Host '3. Повторна реєстрація: очікуємо HTTP 400'
Send-Demo "/workshops/$($workshop.id)/registrations" @{ attendeeId = $attendee }
Next-Step
Write-Host '4. Інший учасник: очікуємо HTTP 400, місць немає'
Send-Demo "/workshops/$($workshop.id)/registrations" @{ attendeeId = [guid]::NewGuid().ToString() }
Next-Step
Write-Host '5. Читаємо збережений майстер-клас: одна реєстрація'
Invoke-RestMethod "$BaseUrl/workshops/$($workshop.id)" | ConvertTo-Json -Depth 5
