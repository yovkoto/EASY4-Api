echo "------------------------------------------------------ TOKEN ------------------------------------------------------"
$uri =  [string]::Format("https://dxl-prod.auth.eu-central-1.amazoncognito.com/oauth2/token")
$headers = @{}
$headers["Content-Type"] = "application/x-www-form-urlencoded"


$headers["authorization"] = "Basic NjVrNmZlanE0aTNuaW1pZHQxMzZ1cDJtdWg6b29xaTZmbzQxOGtlNjd1bGppc2lkYTRvanE2cnVvNmM1M2EzZm1wNmFwaDA4anBiYzNi=="
$body = [string]::Format("grant_type=client_credentials&client_id=R7JpWQmltrPyNkW5RarmhQkRJjPbRhZZ")

$res=(iwr  -Method POST -Uri $uri -Body $body -Headers $headers)

echo $res

$psobj = ConvertFrom-Json $res.Content
$ac = $psobj.access_token

echo $ac

echo "------------------------------------------------------ giga ------------------------------------------------------"
$res = ''
$uri =  [string]::Format("https://api.vodafone.de/osfpcatexport/v3/version?originator=easyportal&correlationId=as2edqxi&osfChannel=retail")
$headers = @{}
$headers["Accept"]		= "application/json"
$headers["Authorization"]	= "Bearer " + $ac
$headers["x-api-key"]		= "73s7NGg0FZlHTEYkrVYLHRXkkDpDtXCB"

echo "Url:" $uri
$res=(Invoke-WebRequest -TimeoutSec 60 -Method GET -Uri $uri -Headers $headers)
echo "Response:"
echo $res
