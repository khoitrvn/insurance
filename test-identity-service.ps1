# 1. Đăng nhập admin, lấy token
$admin = Invoke-RestMethod -Method Post -Uri http://localhost:5080/api/identity/login `
  -ContentType "application/json" `
  -Body '{"email":"admin@insurance.local","password":"Admin@123"}'
$admin.token

# 2. Xem thông tin của chính mình
Invoke-RestMethod http://localhost:5080/api/identity/me `
  -Headers @{ Authorization = "Bearer $($admin.token)" }

# 3. Admin xem danh sách user (kỳ vọng thấy 3 tài khoản)
Invoke-RestMethod http://localhost:5080/api/identity/users `
  -Headers @{ Authorization = "Bearer $($admin.token)" }

# 4. Member không được xem danh sách (kỳ vọng Forbidden)
$member = Invoke-RestMethod -Method Post -Uri http://localhost:5080/api/identity/login `
  -ContentType "application/json" `
  -Body '{"email":"member@insurance.local","password":"Member@123"}'
try { Invoke-RestMethod http://localhost:5080/api/identity/users `
  -Headers @{ Authorization = "Bearer $($member.token)" } }
catch { $_.Exception.Response.StatusCode }

# 5. Không có token (kỳ vọng Unauthorized)
try { Invoke-RestMethod http://localhost:5080/api/identity/me }
catch { $_.Exception.Response.StatusCode }