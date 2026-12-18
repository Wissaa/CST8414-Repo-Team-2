# Run only against a disposable development database.
param([switch]$Dev, [string]$Base = $env:BASE)
if (-not $Dev) { Write-Host 'Usage: .\test-crud.ps1 -Dev (development DB only)'; exit 2 }
if (-not $Base) { $Base = 'http://localhost:5209/api' }
$Base = $Base.TrimEnd('/')
$script:Passed = 0; $script:Failed = 0
$Tag = 'CRUD-' + [DateTimeOffset]::UtcNow.ToUnixTimeSeconds() + '-' + $PID
Add-Type -AssemblyName System.Net.Http
$client = New-Object System.Net.Http.HttpClient
$client.Timeout = [TimeSpan]::FromSeconds(30)
function Request($Method, $Url, $Payload = $null) {
    $script:Http = 0; $script:Body = ''; $script:Record = $null
    $req = New-Object System.Net.Http.HttpRequestMessage -ArgumentList ([System.Net.Http.HttpMethod]::new($Method)), $Url
    try {
        if ($null -ne $Payload) {
            $req.Content = [System.Net.Http.StringContent]::new($Payload, [System.Text.Encoding]::UTF8, 'application/json')
        }
        $res = $client.SendAsync($req).GetAwaiter().GetResult()
        try {
            $script:Http = [int]$res.StatusCode
            $script:Body = $res.Content.ReadAsStringAsync().GetAwaiter().GetResult()
            try { $script:Record = ConvertFrom-Json -InputObject $script:Body -ErrorAction Stop } catch {}
        } finally { $res.Dispose() }
    } catch { Write-Host "  Request error: $_" } finally { $req.Dispose() }
}
function Check($Label, $Expected) {
    if ($script:Http -eq $Expected) {
        Write-Host "  PASS $Label ($script:Http)"; $script:Passed++; return $true
    }
    Write-Host "  FAIL $Label (expected $Expected, got $script:Http)"
    Write-Host $script:Body.Substring(0, [Math]::Min(1200, $script:Body.Length))
    $script:Failed++; return $false
}
function Identity($Name, $Id) {
    return ($script:Http -eq 200 -and $null -ne $script:Record -and $script:Record.id -eq $Id -and $script:Record.name -ceq $Name)
}
function Verify($Name, $Id) {
    if (Identity $Name $Id) { Write-Host '  PASS record contents'; $script:Passed++ }
    else { Write-Host '  FAIL record contents'; $script:Failed++ }
}
function Test-Resource($Resource, $Json) {
    $name = "$Tag-$Resource"; $updated = "$name-updated"
    $payload = ConvertFrom-Json -InputObject $Json
    $payload.name = $name
    $url = "$Base/$Resource"
    Write-Host "=== $Resource ==="
    Request GET $url; [void](Check LIST 200)
    Request POST $url (ConvertTo-Json -InputObject $payload -Depth 20 -Compress)
    if (-not (Check CREATE 201)) { return }
    $id = $script:Record.id
    if (($id -isnot [int] -and $id -isnot [long] -and $id -isnot [double] -and $id -isnot [decimal]) -or $id -le 0 -or $id -ne [Math]::Floor($id)) {
        Write-Host "  FAIL missing generated ID; inspect test record $name manually"; $script:Failed++; return
    }
    $url = "$url/$id"
    Request GET $url
    if (Check READ 200) { Verify $name $id }
    if (-not (Identity $name $id)) { Write-Host "  Cleanup skipped: identity unconfirmed ($url)"; return }
    $payload.name = $updated
    Request PUT $url (ConvertTo-Json -InputObject $payload -Depth 20 -Compress); [void](Check UPDATE 204)
    Request GET $url
    if (Check READ_AFTER_UPDATE 200) { Verify $updated $id }
    if (-not ((Identity $name $id) -or (Identity $updated $id))) {
        Write-Host "  Cleanup skipped: identity unconfirmed ($url)"; $script:Failed++; return
    }
    Request DELETE $url; [void](Check DELETE 204)
    Request GET $url
    if (-not (Check READ_AFTER_DELETE 404)) { Write-Host "  Inspect leftover record $url" }
}
# Fixture IDs are placeholders; edit these payloads for your development data.
try {
    Test-Resource amenities '{"ownerId":1,"userId":1,"name":"Test","status":true,"type":1,"level":1,"agroup":"Test","sortOrder":1,"icon":"Test","frName":"Test","website":false,"sellSheet":false,"email":false,"filterable":false,"editOrder":1,"deprecated":false,"options":"Test"}'
    Test-Resource inventory '{"ownerId":1,"userId":1,"name":"Test","status":true,"basePrice":1,"qboItemId":1,"productType":1,"regionId":1,"propertyId":1,"suiteId":1,"startDate":"2026-12-17T12:00:00","endDate":"2026-12-18T12:00:00","taxable":false,"description":"Test","cityId":1}'
    Test-Resource suites '{"ownerId":1,"userId":1,"name":"Test","bedrooms":1,"bathrooms":1,"sqft":1,"superintendentId":1,"phone":"Test","wifi":"Test","accessCode":"Test","mailbox":"Test","parkingNotes":"Test","storageNotes":"Test","guestRegistration":false,"guestLink":"Test","code":"TEST","status":true,"statusId":1,"accountingNotes":"Test","alliance":false}'
    Test-Resource assignments '{"ownerId":1,"userId":1,"status":true,"name":"Test","activityStatus":"Pending","dueDate":"2026-12-17T12:00:00","comments":"Test","housekeepingType":1,"suiteId":1,"reservationId":null,"housekeeperId":null}'
    Test-Resource properties '{"ownerId":1,"userId":1,"name":"Test","status":true,"regionId":1,"cityId":1,"street":"Test","postalCode":"K1A 0B1","latitude":1,"longitude":1,"propertyCode":"TEST","webpublished":false,"webindexed":false,"weburl":"Test","assignedGsm":1,"assignedHousekeeper":1,"propertyManager":1,"assignedGem":1,"has0bed":false,"has1bed":false,"has2bed":false,"has3bed":false,"has4bed":false,"has5bed":false,"has6bed":false,"rate0bed":1,"rate1bed":1,"rate2bed":1,"rate3bed":1,"rate4bed":1,"rate5bed":1,"rate6bed":1,"bathcount":1,"minStayLength":1,"alliance":false,"contractrateexclude":false}'
    Test-Resource cases '{"ownerId":1,"userId":1,"name":"Test","status":true,"regionId":1,"verifier":1,"caseStatusId":1,"casePriorityId":1,"subjectId":1,"caseDescription":"Test","blocking":false,"startBlock":"2026-12-17T12:00:00","endBlock":"2026-12-18T12:00:00","propertyId":1,"suiteId":1,"caseSourceId":1}'
    Test-Resource lookups '{"type":"Test","name":"Test","sortOrder":1,"active":"true"}'
} finally { $client.Dispose() }
Write-Host "`nPassed: $script:Passed | Failed: $script:Failed"
if ($script:Failed -gt 0) { exit 1 }
exit 0
