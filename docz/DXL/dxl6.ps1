echo "------------------------------------------------------ TOKEN ------------------------------------------------------"

#### $uri =  [string]::Format("https://dxl-preprod.auth.eu-central-1.amazoncognito.com/oauth2/token")
$uri =  [string]::Format("https://dxl-test.auth.eu-central-1.amazoncognito.com/oauth2/token")
#### $uri =  [string]::Format("https://dxl-dev.auth.eu-central-1.amazoncognito.com/oauth2/token")
$headers = @{}
$headers["Content-Type"] = "application/x-www-form-urlencoded"

#### $headers["authorization"] = "Basic NWNvcTdxN3VncnB1MGNwMWM0aTQzYTRoaDpwNmF0c25yczF2c250cHA5NjRybjhlb3V1ZG02Ym1tb3A2Nmo5ZjkwZjBycW52bTg1dDY="
$headers["authorization"] = "Basic MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQ=="
#### $headers["authorization"] = "Basic NWRzM3FuN2QwcDdxbTk0b2VtZ3MzdTkyb3A6M2phZmNhYjk1dnZrZWI3YWs1MThqdTY3NXRnZGYyYnN0YmxuNTlvMDNlaHJpaW5zOGZv"


#### $body = [string]::Format("grant_type=client_credentials&client_id=5coq7q7ugrpu0cp1c4i43a4hh")
$body = [string]::Format("grant_type=client_credentials&client_id=2u9l40tk1qgs2i0d1e1bba7ctu")
#### $body = [string]::Format("grant_type=client_credentials&client_id=5ds3qn7d0p7qm94oemgs3u92op")

$res=(iwr  -Method POST -Uri $uri -Body $body -Headers $headers)

echo $res

$psobj = ConvertFrom-Json $res.Content
$ac = $psobj.access_token

echo $ac

echo "------------------------------------------------------ giga ------------------------------------------------------"
$res = ''
$uri =  [string]::Format("https://devproxy-preprod-osf.tradelight.net/osfinstalledbase/v3/bundle/eligibility/gigakombitv?originator=telesales&correlationId=as2edqxi")
#### $uri =  [string]::Format("https://devproxy-int-osf.tradelight.net/osfinstalledbase/v3/bundle/eligibility/gigakombitv?originator=telesales&correlationId=as2edqxin")
#### $uri =  [string]::Format("https://devproxy-dev-osf.tradelight.net/osfinstalledbase/v3/search/installedbase?id=GSM15200487776&originator=easyportal&correlationId=123456")
$headers = @{}
$headers["Accept"]  = "application/json"
$headers["Authorization"] = "Bearer " + $ac

$headers["x-api-key"]	  =  "51mjQDjnpYXqo5tZ6mPUTXP20HxWzVf8"
#### $headers["x-api-key"]	  =  "jceyWANN0Rltj3IS6REeBF5pngKbCMbb"
#### $headers["x-api-key"]	  =  "6qzLskMfWggMh6V6yXa3seGCpOhWQKP2"

echo "Url:" $uri
#### $res=(Invoke-WebRequest -TimeoutSec 60 -Method GET -Uri $uri -Headers $headers)
echo "Response:"
echo $res

echo "------------------------------------------------------ search / installedbase ------------------------------------------------------"
$res = ''
$uri =  [string]::Format("https://devproxy-preprod-osf.tradelight.net/osfinstalledbase/v3/search/installedbase?id=KS_113782936&originator=easyportal&correlationId=123456")
#### $uri =  [string]::Format("https://devproxy-int-osf.tradelight.net/osfinstalledbase/v3/search/installedbase?id=KD_931965829&originator=easyportal&correlationId=123456")
#### $uri =  [string]::Format("https://devproxy-dev-osf.tradelight.net/osfinstalledbase/v3/search/installedbase?id=GSM15200487776&originator=easyportal&correlationId=123456")
$headers = @{}
$headers["Accept"]  = "application/json"
$headers["Authorization"] = "Bearer " + $ac

$headers["x-api-key"]	  =  "51mjQDjnpYXqo5tZ6mPUTXP20HxWzVf8"
#### $headers["x-api-key"]	  =  "jceyWANN0Rltj3IS6REeBF5pngKbCMbb"
#### $headers["x-api-key"]	  =  "6qzLskMfWggMh6V6yXa3seGCpOhWQKP2"

echo "Url:" $uri
$res=(Invoke-WebRequest -TimeoutSec 60 -Method GET -Uri $uri -Headers $headers)
echo "Response:"
echo $res


echo "------------------------------------------------------ osfcustomersearch/v3/search ------------------------------------------------------"#932095909
$res = ''
$uri =  [string]::Format("https://devproxy-preprod-osf.tradelight.net/osfcustomersearch/v3/search/legacy/mobile?originator=easyportal&correlationId=1233321123321&id=stevo")
#### $uri =  [string]::Format("https://devproxy-int-osf.tradelight.net/osfcustomersearch/v3/search/legacy/mobile?originator=easyportal&correlationId=1233321123321&id=KD_931965829")
#### $uri =  [string]::Format("https://devproxy-dev-osf.tradelight.net/osfcustomersearch/v3/search/legacy/mobile?originator=easyportal&correlationId=1233321123321&id=GSM15200487776")

$headers = @{}
$headers["Accept"]  = "application/json"
$headers["Authorization"] = "Bearer " + $ac

$headers["x-api-key"]	  =  "FfufPAtnhzZxfPdE1UVJaS7T6USXJjrB"
#### $headers["x-api-key"]	  =  "LXVi5rutkatPaR87wYjaYRf0kF9ey0qc"
#### $headers["x-api-key"]	  =  "fVJcmCUtTDI4B5jsR2Rz1dE9vj6ISWML"

echo "Url:" $uri
$res=(Invoke-WebRequest  -Method GET -Uri $uri -Headers $headers)
echo "Response:"
echo $res