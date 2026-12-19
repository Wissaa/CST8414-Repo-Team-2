param([switch]$Dev, [string]$BaseUrl = 'http://localhost:5209/api')
$ErrorActionPreference = 'Stop'
if (-not $Dev) { throw 'Use -Dev only against a development database.' }
$BaseUrl = $BaseUrl.TrimEnd('/')
$Suite = 'crud-' + [Guid]::NewGuid().ToString('N')
function Request([string]$Method, [string]$Path, [int]$Expected, $Data = $null) {
    $p = @{ Uri = "$BaseUrl/$Path"; Method = $Method; UseBasicParsing = $true; TimeoutSec = 15 }
    if ($null -ne $Data) { $p.Body = ($Data | ConvertTo-Json -Compress); $p.ContentType = 'application/json' }
    $body = $null
    try {
        $r = Invoke-WebRequest @p
        $status = [int]$r.StatusCode
        $body = $r.Content
    } catch {
        if ($null -eq $_.Exception.Response) { throw }
        $status = [int]$_.Exception.Response.StatusCode
    }
    if ($status -ne $Expected) { throw "FAIL $Method $Path expected $Expected got $status" }
    Write-Host "PASS $Method $Path ($status)"
    if ($body -and $status -eq 200) { return ($body | ConvertFrom-Json) }
}
function Lifecycle([string]$Resource,[string]$Key,[hashtable]$Create,[hashtable]$Update,[string]$Field,$Value) {
    Request GET $Resource 200 | Out-Null
    Request POST $Resource 201 $Create
    Request GET "$Resource/$Key" 200 | Out-Null
    Request PUT "$Resource/$Key" 204 $Update
    $r = Request GET "$Resource/$Key" 200
    if ($r.$Field -ne $Value) { throw "Field verification failed: $Field" }
    Request DELETE "$Resource/$Key" 204
    Request GET "$Resource/$Key" 404
}
try {
    $s = @{id=$Suite;name='CRUD Test';address='Test';priority='NORMAL';isCompleted=$false;isApproved=$false;assignedTo='';managerNote='';housekeeperNote='';scheduledDate=$null}
    $u = $s.Clone(); $u.name = 'Updated suite'
    Lifecycle suites $Suite $s $u name 'Updated suite'
    Request POST suites 201 $s
    $t = @{suiteId=$Suite;id='task-1';title='Test task';isCompleted=$false;photoUri=$null;position=0}
    $u = $t.Clone(); $u.isCompleted=$true
    Lifecycle tasks "$Suite/task-1" $t $u isCompleted $true
    $i = @{suiteId=$Suite;id='issue-1';category='Test';severity='LOW';description='Test';createdAt=123456789;isResolved=$false}
    $u = $i.Clone(); $u.isResolved=$true
    Lifecycle issues "$Suite/issue-1" $i $u isResolved $true
    $v = @{suiteId=$Suite;name='TestSoap';expected=3;counted=2;position=0}
    $u = $v.Clone(); $u.counted=3
    Lifecycle inventory "$Suite/TestSoap" $v $u counted 3
    Request DELETE "suites/$Suite" 204
    Write-Host 'All four CRUD lifecycles passed.'
} finally {
    try { Invoke-WebRequest -Uri "$BaseUrl/suites/$Suite" -Method Delete -UseBasicParsing -TimeoutSec 5 | Out-Null } catch {}
}
