param([string]$BaseUrl = 'http://localhost:8080')

$ErrorActionPreference = 'Stop'

function Login([string]$Key) {
    $body = @{ userKey = $Key } | ConvertTo-Json -Compress
    $response = Invoke-RestMethod -Uri "$BaseUrl/api/dev/login" -Method Post -Body $body -ContentType 'application/json'
    return $response.token
}

function Headers([string]$Token) { return @{ Authorization = "Bearer $Token" } }

function ExpectStatus([string]$Url, [hashtable]$RequestHeaders, [int]$Expected) {
    try {
        $response = Invoke-WebRequest -Uri $Url -Headers $RequestHeaders -UseBasicParsing
        $actual = [int]$response.StatusCode
    } catch {
        $actual = [int]$_.Exception.Response.StatusCode
    }
    if ($actual -ne $Expected) { throw "Expected HTTP $Expected from $Url, got $actual" }
}

$customer = Login 'customer'
$customerHeaders = Headers $customer
$me = Invoke-RestMethod -Uri "$BaseUrl/api/me" -Headers $customerHeaders
if ($me.role -ne 'Customer') { throw 'Customer login returned an unexpected role.' }
$objects = Invoke-RestMethod -Uri "$BaseUrl/api/objects" -Headers $customerHeaders
if (@($objects | Where-Object { $_.id -eq '11111111-1111-1111-1111-111111111112' }).Count -ne 1 -or
    @($objects | Where-Object { $_.id -eq '11111111-1111-1111-1111-111111111113' }).Count -ne 1) {
    throw 'Customer cannot see both seeded objects.'
}
if (@($objects | Where-Object { $_.organizationId -ne '11111111-1111-1111-1111-111111111111' }).Count -ne 0) {
    throw 'Customer can see a foreign object.'
}
ExpectStatus "$BaseUrl/api/organizations" $customerHeaders 403
ExpectStatus "$BaseUrl/api/organizations/22222222-2222-2222-2222-222222222222" $customerHeaders 403

$localeBody = @{ locale = 'en' } | ConvertTo-Json -Compress
Invoke-RestMethod -Uri "$BaseUrl/api/me/locale" -Method Patch -Headers $customerHeaders -Body $localeBody -ContentType 'application/json' | Out-Null
$customerAgain = Login 'customer'
$meAgain = Invoke-RestMethod -Uri "$BaseUrl/api/me" -Headers (Headers $customerAgain)
if ($meAgain.preferredLocale -ne 'en') { throw 'Preferred locale did not persist.' }

$operator = Login 'operator'
$organizations = Invoke-RestMethod -Uri "$BaseUrl/api/organizations" -Headers (Headers $operator)
if (@($organizations).Count -ne 2) { throw 'Operator must see both organizations.' }
$admin = Login 'admin'
ExpectStatus "$BaseUrl/api/objects" (Headers $admin) 403

$localeBody = @{ locale = 'ru' } | ConvertTo-Json -Compress
Invoke-RestMethod -Uri "$BaseUrl/api/me/locale" -Method Patch -Headers $customerHeaders -Body $localeBody -ContentType 'application/json' | Out-Null
Write-Host 'Smoke checks passed: roles, tenant access, seed data, locale persistence.'
