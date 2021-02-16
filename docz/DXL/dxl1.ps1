#MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQ0K

#MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQ0K

#PS C:\Users\stefanm> echo -n '2u9l40tk1qgs2i0d1e1bba7ctu:1vi68ehamgaun5nb6t1i98im00skmsn4288s8davhvkmdagk10ti' | openssl base64



#curl -X POST https://dxl-prod.auth.eu-central-1.amazoncognito.com/oauth2/token \ -H 'authorization: Basic <Base64-encoded:client-id:client-secret>' \ -H 'Content-Type: application/x-www-form-urlencoded' \ -d 'grant_type=client_credentials'


$uri =  [string]::Format("https://dxl-test.auth.eu-central-1.amazoncognito.com/oauth2/token")
$headers = @{}
$headers["Content-Type"] = "application/x-www-form-urlencoded"
$headers["authorization"] = "Basic MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQ=="
#$headers["authorization"] =        "MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQo="

$body = [string]::Format("grant_type=client_credentials&client_id=2u9l40tk1qgs2i0d1e1bba7ctu")
$form = @{
    grant_type = 'client_credentials'
    client_id  = '2u9l40tk1qgs2i0d1e1bba7ctu'
}


echo $uri
echo $headers
echo $body

$res=(Invoke-WebRequest  -Method POST -Uri $uri -Body $body -Headers $headers)

echo $res.Content
echo "finish: Invoke-WebRequest  -Method POST -Uri $uri -Body $body -Headers $headers"

#Invoke-WebRequest -Uri "https://dxl-prod.auth.eu-central-1.amazoncognito.com/oauth2/token" 
#	-Method POST 
#	-Headers @{"Content-Type" = "application/x-www-form-urlencoded",Authorization="Basic MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQ0K"} 
#	-ContentType application/x-www-form-urlencoded 
#	-body "grant_type=client_credentials"