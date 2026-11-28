$base = "http://localhost:5080"
$login = { param($email, $pw) Invoke-RestMethod -Method Post -Uri "$base/api/identity/login" -ContentType "application/json" -Body (@{ email = $email; password = $pw } | ConvertTo-Json) }
$admin  = & $login "admin@insurance.local"  "Admin@123"
$uw     = & $login "uw@insurance.local"     "Uw@12345"
$member = & $login "member@insurance.local" "Member@123"
$h = { param($t) @{ Authorization = "Bearer $($t.token)" } }
$try = { param($url, $t) try { Invoke-RestMethod $url -Headers (& $h $t) } catch { $_.Exception.Response.StatusCode } }

"--- proposals: any logged member can access"
& $try "$base/api/proposals/secure-ping" $member
"--- proposals: no token"
try { Invoke-RestMethod "$base/api/proposals/secure-ping" } catch { $_.Exception.Response.StatusCode }

"--- uw-cases: member"
& $try "$base/api/uw-cases/secure-ping" $member
"--- uw-cases: underwriter"
& $try "$base/api/uw-cases/secure-ping" $uw
"--- uw-cases: admin"
& $try "$base/api/uw-cases/secure-ping" $admin

"--- policies: member"
& $try "$base/api/policies/secure-ping" $member