$authUrl = "https://sso-local.tradelight.net:8080/simplesaml/module.php/oidc/token.php"
 
#_ed165009d2bd4c54f03a876e251a51b69088c4b4db:_06b5b43c67f160d1755ab91fa1410beb8b6625cf07
 
$auth = 'Basic OTk5OTk5OTktMDIxOiQkU3Rldm83Ng=='
$body = 'grant_type=client_credentials&client_id=_ed165009d2bd4c54f03a876e251a51b69088c4b4db'
 
### Auth
$response = Invoke-WebRequest  -Uri $authUrl -Method POST  -Headers @{'User-Agent' = 'Fiddler'; 'Authorization' = $auth; 'Content-Type' = 'application/x-www-form-urlencoded'} -Body $body | ConvertFrom-Json 
$token = 'Bearer ' + $response.access_token
 
Write-Host $token