param([string]$BaseUrl = 'http://localhost:8080')

$ErrorActionPreference = 'Stop'

function Login([string]$key) {
    $body = @{ userKey = $key } | ConvertTo-Json -Compress
    return (Invoke-RestMethod -Uri "$BaseUrl/api/dev/login" -Method Post -Body $body -ContentType 'application/json').token
}

function Headers([string]$token) { return @{ Authorization = "Bearer $token" } }

function Submit([string]$objectId, [hashtable]$headers, $questionnaire, [bool]$high) {
    $answers = @()
    foreach ($question in $questionnaire.questions) {
        $value = switch ($question.type) {
            'Number' { 10 }
            'SingleChoice' { if ($high) { $question.options[-1].code } else { $question.options[0].code } }
            'MultipleChoice' { if ($high) { @($question.options | ForEach-Object { $_.code }) } else { @($question.options[0].code) } }
            'Text' { 'Smoke check' }
        }
        if ($question.type -eq 'MultipleChoice') { $value = @($value) }
        $answers += @{ questionCode = $question.code; value = $value }
    }
    $body = @{ questionnaireCode = $questionnaire.code; answers = $answers } | ConvertTo-Json -Depth 12
    try {
        return Invoke-RestMethod -Uri "$BaseUrl/api/objects/$objectId/submissions" -Method Post -Headers $headers -Body $body -ContentType 'application/json'
    } catch {
        throw "Submission failed: $($_.ErrorDetails.Message) Body: $body"
    }
}

$customer = Headers (Login 'customer')
$operator = Headers (Login 'operator')
$name = 'Smoke object ' + [guid]::NewGuid().ToString('N').Substring(0, 8)
$createBody = @{ name = $name; kind = 'InformationSystem'; description = 'Stage 4 smoke check' } | ConvertTo-Json
$created = Invoke-RestMethod -Uri "$BaseUrl/api/objects" -Method Post -Headers $customer -Body $createBody -ContentType 'application/json'
if ($created.name -ne $name) { throw 'Object was not created.' }

$questionnaire = Invoke-RestMethod -Uri "$BaseUrl/api/catalog/questionnaires/infrastructure" -Headers $customer
if (@($questionnaire.questions).Count -lt 8) { throw 'Questionnaire has too few questions.' }
$low = Submit $created.id $customer $questionnaire $false
$high = Submit $created.id $customer $questionnaire $true
if ($low.score -ge $high.score -or $high.score -ne 100) { throw "Score did not change as expected: $($low.score) -> $($high.score)" }

$current = Invoke-RestMethod -Uri "$BaseUrl/api/objects/$($created.id)/assessment" -Headers $operator
$latestAntivirus = @($current.answers | Where-Object { $_.questionCode -eq 'antivirus_coverage' })[0].value
if ($current.score -ne 100 -or $latestAntivirus -ne 'all') { throw 'Operator cannot see the latest assessment.' }
$object = Invoke-RestMethod -Uri "$BaseUrl/api/objects/$($created.id)" -Headers $operator
if ($object.score -ne 100) { throw 'Current object score is incorrect.' }

$blocked = $false
try {
    Invoke-WebRequest -Uri "$BaseUrl/api/objects/22222222-2222-2222-2222-222222222223/assessment" -Headers $customer -UseBasicParsing | Out-Null
} catch {
    if ($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq 403) { $blocked = $true } else { throw }
}
if (-not $blocked) { throw 'Customer reached a foreign object.' }

Write-Host "Assessment smoke passed: object created, score $($low.score) -> $($high.score), operator view and tenant access."
