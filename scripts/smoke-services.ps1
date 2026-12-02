param([string]$BaseUrl = 'http://localhost:8080', [string]$Locale = 'ru')

$ErrorActionPreference = 'Stop'

function Login([string]$key) {
    return (Invoke-RestMethod -Uri "$BaseUrl/api/dev/login" -Method Post -ContentType 'application/json' -Body (@{ userKey = $key } | ConvertTo-Json)).token
}
function Headers([string]$token) { return @{ Authorization = "Bearer $token"; 'Accept-Language' = $Locale } }
function Api([string]$method, [string]$path, [hashtable]$headers, $body = $null) {
    $args = @{ Uri = "$BaseUrl/api/$path"; Method = $method; Headers = $headers }
    if ($null -ne $body) {
        $args.Body = $body | ConvertTo-Json -Depth 15 -Compress
        $args.ContentType = 'application/json'
    }
    return Invoke-RestMethod @args
}
function ExpectStatus([int]$status, [string]$method, [string]$path, [hashtable]$headers, $body = $null) {
    try {
        Api $method $path $headers $body | Out-Null
        throw "Expected HTTP $status from $method $path"
    } catch {
        if (-not $_.Exception.Response -or [int]$_.Exception.Response.StatusCode -ne $status) { throw }
    }
}
function AnswerQuestionnaire([string]$objectId, [hashtable]$headers) {
    $questionnaire = Api 'Get' 'catalog/questionnaires/infrastructure' $headers
    $answers = @()
    foreach ($question in $questionnaire.questions) {
        $value = switch ($question.type) {
            'Number' { 20 }
            'SingleChoice' { $question.options[-1].code }
            'MultipleChoice' { ,@($question.options | ForEach-Object { $_.code }) }
            'Text' { 'Stage 5 smoke' }
        }
        $answers += @{ questionCode = $question.code; value = $value }
    }
    return Api 'Post' "objects/$objectId/submissions" $headers @{ questionnaireCode = $questionnaire.code; answers = $answers }
}

$customer = Headers (Login 'customer')
$operator = Headers (Login 'operator')
$name = 'Stage 5 ' + [guid]::NewGuid().ToString('N').Substring(0, 8)
$object = Api 'Post' 'objects' $customer @{ name = $name; kind = 'InformationSystem'; description = 'Service smoke' }
ExpectStatus 409 'Post' "objects/$($object.id)/services" $customer @{ type = 'RoadMap' }
$assessment = AnswerQuestionnaire $object.id $customer
if ($assessment.score -ne 100) { throw 'Assessment prerequisite failed.' }

$plan = Api 'Post' "objects/$($object.id)/services" $customer @{ type = 'RoadMap' }
if ($plan.status -ne 'Draft') { throw 'RoadMap was not ordered as Draft.' }
$operatorPending = Api 'Get' 'services/pending' $operator
if (@($operatorPending | Where-Object { $_.objectId -eq $object.id })[0].count -ne 1) { throw 'Operator pending badge is incorrect.' }
ExpectStatus 409 'Post' "objects/$($object.id)/services" $customer @{ type = 'RoadMap' }
ExpectStatus 403 'Post' "services/$($plan.id)/steps" $customer @{ stepCode = 'inventory' }
ExpectStatus 409 'Post' "services/$($plan.id)/send-to-customer" $operator @{ comment = $null }
$codes = @('inventory', 'mfa', 'backup', 'policies', 'training')
foreach ($code in $codes) { $detail = Api 'Post' "services/$($plan.id)/steps" $operator @{ stepCode = $code } }
if (@($detail.steps).Count -ne 5) { throw 'Five plan steps were not saved.' }
$a = @($detail.steps | Where-Object { $_.stepCode -eq 'inventory' })[0]
$b = @($detail.steps | Where-Object { $_.stepCode -eq 'mfa' })[0]
$c = @($detail.steps | Where-Object { $_.stepCode -eq 'backup' })[0]
$d = @($detail.steps | Where-Object { $_.stepCode -eq 'policies' })[0]
$e = @($detail.steps | Where-Object { $_.stepCode -eq 'training' })[0]
$detail = Api 'Put' "services/$($plan.id)/steps/$($b.id)" $operator @{ estimatedCost = 120000; dependsOnStepId = $a.id }
$detail = Api 'Put' "services/$($plan.id)/steps/$($c.id)" $operator @{ estimatedCost = 90000; dependsOnStepId = $b.id }
ExpectStatus 400 'Put' "services/$($plan.id)/steps/$($a.id)" $operator @{ estimatedCost = 50000; dependsOnStepId = $c.id }
ExpectStatus 400 'Put' "services/$($plan.id)/steps/order" $operator @{ stepIds = @($b.id, $a.id, $c.id, $d.id, $e.id) }
$detail = Api 'Post' "services/$($plan.id)/send-to-customer" $operator @{ comment = $null }
if ($detail.status -ne 'AwaitingCustomerApproval') { throw 'Plan was not sent.' }
$customerPending = Api 'Get' 'services/pending' $customer
if (@($customerPending | Where-Object { $_.objectId -eq $object.id })[0].count -ne 1) { throw 'Customer pending badge is incorrect.' }
ExpectStatus 403 'Post' "services/$($plan.id)/approve" $operator @{ comment = $null }
$detail = Api 'Put' "services/$($plan.id)/budget" $customer @{ budgetLimit = 1000 }
if ([decimal]$detail.totalCost -le [decimal]$detail.budgetLimit) { throw 'Budget overrun is absent.' }
Api 'Post' "services/$($plan.id)/comments" $customer @{ stepId = $a.id; text = 'Please remove this step' } | Out-Null
Api 'Post' "services/$($plan.id)/comments" $customer @{ stepId = $d.id; text = 'Raise this priority' } | Out-Null
$detail = Api 'Post' "services/$($plan.id)/return" $customer @{ comment = $null }
if ($detail.status -ne 'ReturnedForRevision') { throw 'Plan was not returned.' }
Api 'Post' "services/$($plan.id)/comments" $operator @{ stepId = $a.id; text = 'We will remove it' } | Out-Null
$detail = Api 'Delete' "services/$($plan.id)/steps/$($a.id)" $operator
if (@($detail.steps).Count -ne 4 -or @($detail.comments | Where-Object { $_.stepTitleSnapshot -and -not $_.stepId }).Count -lt 1) {
    throw 'Deleted step or its comments were lost.'
}
$detail = Api 'Put' "services/$($plan.id)/steps/order" $operator @{ stepIds = @($d.id, $b.id, $c.id, $e.id) }
if ($detail.steps[0].id -ne $d.id) { throw 'Step was not reordered.' }
$detail = Api 'Post' "services/$($plan.id)/send-to-customer" $operator @{ comment = $null }
$detail = Api 'Post' "services/$($plan.id)/approve" $customer @{ comment = $null }
if ($detail.status -ne 'Approved') { throw 'Plan was not approved.' }
$customerPending = Api 'Get' 'services/pending' $customer
if (@($customerPending | Where-Object { $_.objectId -eq $object.id }).Count -ne 0) { throw 'Approved plan still appears in pending badge.' }
ExpectStatus 409 'Post' "services/$($plan.id)/approve" $customer @{ comment = $null }

$audit = Api 'Post' "objects/$($object.id)/services" $customer @{ type = 'Audit' }
ExpectStatus 409 'Post' "services/$($audit.id)/send-to-customer" $operator @{ comment = $null }
$payload = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes('%PDF-1.4 smoke report'))
$attachment = Api 'Post' "services/$($audit.id)/attachments" $operator @{ fileName = 'audit.pdf'; base64Content = $payload }
$detail = Api 'Post' "services/$($audit.id)/send-to-customer" $operator @{ comment = $null }
$download = Api 'Get' "services/$($audit.id)/attachments/$($attachment.id)/download" $customer
if ($download.base64Content -ne $payload -or $download.fileName -ne 'audit.pdf') { throw 'Report download is incorrect.' }
ExpectStatus 409 'Post' "services/$($audit.id)/return" $customer @{ comment = $null }
$detail = Api 'Post' "services/$($audit.id)/return" $customer @{ comment = 'Please clarify the findings' }
$detail = Api 'Post' "services/$($audit.id)/send-to-customer" $operator @{ comment = $null }
$detail = Api 'Post' "services/$($audit.id)/approve" $customer @{ comment = $null }
if ($detail.status -ne 'Approved') { throw 'Audit was not approved.' }
$rejected = Api 'Post' "objects/$($object.id)/services" $customer @{ type = 'Audit' }
ExpectStatus 409 'Post' "services/$($rejected.id)/reject" $customer @{ comment = $null }
$rejected = Api 'Post' "services/$($rejected.id)/reject" $customer @{ comment = 'No longer required' }
if ($rejected.status -ne 'Rejected') { throw 'Rejection failed.' }
ExpectStatus 403 'Get' 'objects/22222222-2222-2222-2222-222222222223/services' $customer

$types = Api 'Get' 'catalog/service-types' $customer
if (-not @($types | Where-Object { $_.type -eq 'RoadMap' })[0].title.$Locale) { throw 'Localized service title is missing.' }
Write-Host "Services smoke passed ($Locale): RoadMap revision, audit report, status rules, access checks."
