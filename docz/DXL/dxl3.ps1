$uri =  [string]::Format("https://dxl-test.auth.eu-central-1.amazoncognito.com/oauth2/token")
$headers = @{}
$headers["Content-Type"] = "application/x-www-form-urlencoded"
$headers["authorization"] = "Basic MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQ=="

$body = [string]::Format("grant_type=client_credentials&client_id=2u9l40tk1qgs2i0d1e1bba7ctu")
$form = @{
    grant_type = 'client_credentials'
    client_id  = '2u9l40tk1qgs2i0d1e1bba7ctu'
}


echo $uri
echo $headers
echo $body

$res=(Invoke-WebRequest  -Method POST -Uri $uri -Body $body -Headers $headers)

echo ""
echo $res.Content
echo ""
echo "finish: Invoke-WebRequest  -Method POST -Uri $uri -Body $body -Headers $headers"
echo ""

$psobj = ConvertFrom-Json $res.Content

$ac = $psobj.access_token
#https://devproxy-int-osf.tradelight.net/osfinstalledbase/v3/catalog/mobile
#https://devproxy-int-osf.tradelight.net/api/export-catalog/v3/catalog/mobile?originator=EasyPortal&correlationId=123&osfChannel=retail

$uri =  [string]::Format("https://devproxy-int-osf.tradelight.net/osfinstalledbase/v3/search/installedbase?id=KD_931965829&originator=easyportal&correlationId=123456")

$headers = @{}
$headers["Content-Type"]  = "application/x-www-form-urlencoded"
$headers["authorization"] = "Bearer " + $ac
$headers["x-api-key"]	  =  "jceyWANN0Rltj3IS6REeBF5pngKbCMbb"

echo $uri
echo $headers
echo $body

$res=(Invoke-WebRequest  -Method GET -Uri $uri -Headers $headers)

echo ""

echo $res.Content
echo ""

echo "finish: Invoke-WebRequest  -Method POST -Uri $uri -Body $body -Headers $headers"

#https://editor.swagger.io/