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

echo $res.Content
echo "finish: Invoke-WebRequest  -Method POST -Uri $uri -Body $body -Headers $headers"

$psobj = ConvertFrom-Json $res.Content



echo "------------------------------------------------------installed base------------------------------------------------------"
echo "---"
echo "---"

$ac = $psobj.access_token

#NOT-WORKING
#https://devproxy-int-osf.tradelight.net/osfcustomersearch/v3/search?originator=easyportal&correlationId=1233321123321&city=Weiden&postalCode=92637&street1=Brenner-Schäffer-Str.&street2=60

$uri =  [string]::Format("https://devproxy-int-osf.tradelight.net/osfinstalledbase/v3/search/installedbase?id=KD_931965829&originator=easyportal&correlationId=123456")

$headers = @{}
$headers["Content-Type"]  = "application/x-www-form-urlencoded"
$headers["authorization"] = "Bearer " + $ac
$headers["x-api-key"]	  =  "jceyWANN0Rltj3IS6REeBF5pngKbCMbb"

echo $uri
echo $headers
echo $body

$res=(Invoke-WebRequest  -Method GET -Uri $uri -Headers $headers)

echo $res.Content
echo "finish: Invoke-WebRequest  -Method POST -Uri $uri -Body $body -Headers $headers"



echo "------------------------------------------------------customer search------------------------------------------------------"
echo "---"
echo "---"




$uri =  [string]::Format("https://devproxy-int-osf.tradelight.net/osfcustomersearch/v3/search?originator=easyportal&correlationId=1233321123321&id=932095909")

$headers = @{}
$headers["Content-Type"]  = "application/x-www-form-urlencoded"
$headers["authorization"] = "Bearer " + $ac
$headers["x-api-key"]	  =  "LXVi5rutkatPaR87wYjaYRf0kF9ey0qc"

echo $uri
echo $headers
echo $body

$res=(Invoke-WebRequest  -Method GET -Uri $uri -Headers $headers)

echo $res.Content
echo "finish: Invoke-WebRequest  -Method POST -Uri $uri -Body $body -Headers $headers"




#https://editor.swagger.io/