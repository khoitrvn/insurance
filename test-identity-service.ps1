# 1. Log in as admin, get a token
$admin = Invoke-RestMethod -Method Post -Uri http://localhost:5080/api/identity/login `
  -ContentType "application/json" `
  -Body '{"email":"admin@insurance.local","password":"Admin@123"}'
$admin.token

# 2. Get my own profile
Invoke-RestMethod http://localhost:5080/api/identity/me `
  -Headers @{ Authorization = "Bearer $($admin.token)" }

# 3. Admin lists users (expect 3 accounts)
Invoke-RestMethod http://localhost:5080/api/identity/users `
  -Headers @{ Authorization = "Bearer $($admin.token)" }

# 4. Member cannot list users (expect Forbidden)
$member = Invoke-RestMethod -Method Post -Uri http://localhost:5080/api/identity/login `
  -ContentType "application/json" `
  -Body '{"email":"member@insurance.local","password":"Member@123"}'
try { Invoke-RestMethod http://localhost:5080/api/identity/users `
  -Headers @{ Authorization = "Bearer $($member.token)" } }
catch { $_.Exception.Response.StatusCode }

# 5. No token (expect Unauthorized)
try { Invoke-RestMethod http://localhost:5080/api/identity/me }
catch { $_.Exception.Response.StatusCode }