$authUrl = "https://sso-local.tradelight.net:8080/simplesaml/module.php/oidc/token.php"
 
#_ed165009d2bd4c54f03a876e251a51b69088c4b4db:_06b5b43c67f160d1755ab91fa1410beb8b6625cf07
 
$auth = 'Basic X2VkMTY1MDA5ZDJiZDRjNTRmMDNhODc2ZTI1MWE1MWI2OTA4OGM0YjRkYjpfMDZiNWI0M2M2N2YxNjBkMTc1NWFiOTFmYTE0MTBiZWI4YjY2MjVjZjA3'
$body = 'grant_type=password&scope=openid+vodafone&username=99999999-021&password=$$Stevo76'
 
### Auth
$response = Invoke-WebRequest  -Uri $authUrl -Method POST  -Headers @{'User-Agent' = 'Fiddler'; 'Authorization' = $auth; 'Content-Type' = 'application/x-www-form-urlencoded'} -Body $body 
$token = 'Bearer ' + ($response.Content | ConvertFrom-Json).access_token
 
Write-Host $token