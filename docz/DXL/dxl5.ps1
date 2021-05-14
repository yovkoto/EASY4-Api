echo "------------------------------------------------------ TOKEN ------------------------------------------------------"
$uri =  [string]::Format("https://dxl-test.auth.eu-central-1.amazoncognito.com/oauth2/token")
$headers = @{}
$headers["Content-Type"] = "application/x-www-form-urlencoded"
$headers["authorization"] = "Basic MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQ=="

$body = [string]::Format("grant_type=client_credentials&client_id=2u9l40tk1qgs2i0d1e1bba7ctu")
$form = @{
    grant_type = 'client_credentials'
    client_id  = '2u9l40tk1qgs2i0d1e1bba7ctu'
}

$res=(iwr  -Method POST -Uri $uri -Body $body -Headers $headers)

echo $res

$psobj = ConvertFrom-Json $res.Content
$ac = $psobj.access_token

echo $ac

echo "------------------------------------------------------ search / installedbase ------------------------------------------------------"
#WORKS BUT no customer found 202
#https://devproxy-int-osf.tradelight.net/osfcustomersearch/v3/search?originator=easyportal&correlationId=1233321123321&city=Weiden&postalCode=92637&street1=Brenner-Sch�ffer-Str.&street2=60
#KS_787917961
#KS_687917961
#KS_109536207
#KS_108005682 must work but it wont
#KD_931965829

$res = ''
$uri =  [string]::Format("https://devproxy-int-osf.tradelight.net/osfinstalledbase/v3/search/installedbase?id=KD_931965829&originator=easyportal&correlationId=123456")
$headers = @{}
$headers["Accept"]  = "application/json"
$headers["Authorization"] = "Bearer " + $ac
###  PRPROD  $headers["x-api-key"]	  =  "FfufPAtnhzZxfPdE1UVJaS7T6USXJjrB"
$headers["x-api-key"]	  =  "jceyWANN0Rltj3IS6REeBF5pngKbCMbb"

echo "Url:" $uri
$res=(Invoke-WebRequest -TimeoutSec 60 -Method GET -Uri $uri -Headers $headers)
echo "Response:"
echo $res

echo "------------------------------------------------------ osfcustomersearch/v3/search ------------------------------------------------------"#932095909

$res = ''
###$uri =  [string]::Format("https://devproxy-int-osf.tradelight.net/osfcustomersearch/v3/search/?originator=easyportal&correlationId=1233321123321&id=932095909") 

$uri =  [string]::Format("https://devproxy-int-osf.tradelight.net/osfcustomersearch/v3/search/legacy/mobile?originator=easyportal&correlationId=1233321123321&id=KD_931965829")

$headers = @{}
$headers["Accept"]  = "application/json"
$headers["Authorization"] = "Bearer " + $ac
###  PRPROD  $headers["x-api-key"]	  =  "51mjQDjnpYXqo5tZ6mPUTXP20HxWzVf8"
$headers["x-api-key"]	  =  "LXVi5rutkatPaR87wYjaYRf0kF9ey0qc"

echo "Url:" $uri
$res=(Invoke-WebRequest  -Method GET -Uri $uri -Headers $headers)
echo "Response:"
echo $res

#https://editor.swagger.io/