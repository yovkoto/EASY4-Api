$startTime = (Get-Date).ToString("yyyy-MM-dd HH:mm:ss")

#$authUrl = "https://sso-local.tradelight.net:8080/simplesaml/module.php/oidc/token.php"
$authUrl = "https://easy4-sso.tradelight.net/simplesaml/module.php/oidc/token.php"
 
$checkUrl = "https://pre-api.vf-easy.de/r/direct/cable/orderstate"

#_ed165009d2bd4c54f03a876e251a51b69088c4b4db:_06b5b43c67f160d1755ab91fa1410beb8b6625cf07
 
$auth = 'Basic X2VkMTY1MDA5ZDJiZDRjNTRmMDNhODc2ZTI1MWE1MWI2OTA4OGM0YjRkYjpfMDZiNWI0M2M2N2YxNjBkMTc1NWFiOTFmYTE0MTBiZWI4YjY2MjVjZjA3'
$body = 'grant_type=password&scope=openid+vodafone&username=99999999-021&password=$$Stevo76'
 
### Auth
$response = Invoke-WebRequest  -Uri $authUrl -Method POST  -Headers @{'User-Agent' = 'Fiddler'; 'Authorization' = $auth; 'Content-Type' = 'application/x-www-form-urlencoded'} -Body $body 

### Write-Host $response.Content

$token = 'Bearer ' + ($response.Content | ConvertFrom-Json).id_token

Write-Host $token

$connectionString = "server=sql1\sql1;integrated security=TRUE;database=otelo_raw;"

$connection = New-Object System.Data.SqlClient.SqlConnection
$connection.ConnectionString = $connectionString

$connection.Open()

$query = "select top 20
	o.l_id		,
	p.l_changed	,
	p.username	,
	a.vpkn		,
	o.order_contract_id
from otelo_raw..activation_process p with (nolock) 
inner join otelo_raw..activation_order o  with (nolock) on o.process_id = p.l_id
inner join otelo_Raw..activation_request r  with (nolock) on r.order_id = o.l_id
inner join otelo_Raw..accounts a  with (nolock) on a.internal_id = substring(p.username, 1, 8)
where 
	1 = 1 
	and r.status_id = 4
	and r.request_Type = 2
	and o.brand_id = 'kabel'
	and r.l_changed > dateadd(d, -30, cast(getdate() as date))
	and r.l_changed < dateadd(d, -1, cast(getdate() as date))
	and isnull(o.order_contract_id, '') <> ''
	and not o.order_contract_id in
	(
		select distinct
			JSON_VALUE(response, '$.orderstate.id')
		from otelo_raw..activation_order_history2
		where 
				1 = 1 
			and response like '%orderstate%'
			and ISJSON(response) = 1
			and cast(l_changed as date ) = cast(getdate() as date)	
	)
	and not o.l_id in 
	(
		select 
			h.order_id
		from otelo_Raw..activation_order_history2 h with (nolock) 
		inner join 
		(
			select distinct final_result , is_final from [otelo_raw].[dbo].[cable_order_state] 
		) as d on d.final_result = h.answer
		where 
			1 = 1 
			and  h.order_id in 
			(
				select
					o.l_id		
				from otelo_raw..activation_process p  with (nolock) 
				inner join otelo_raw..activation_order o  with (nolock) on o.process_id = p.l_id
				inner join otelo_Raw..activation_request r  with (nolock) on r.order_id = o.l_id
				where 
					1 = 1 
					and r.status_id = 4
					and r.request_Type = 2
					and o.brand_id = 'kabel'	
			)
			and d.is_final = 1
	);"


$cmdRead = $connection.CreateCommand()
$cmdRead.CommandText = $query

$result = $cmdRead.ExecuteReader()

$i = 0

$msg = ""

try {
while($result.Read())
{
	$un	= $result.GetValue(2)
	$vpkn	= $result.GetValue(3)
	$id	= $result.GetValue(4)

$jsonString = @"
{
    "username": "$un",
    "vendorVpkn": "$vpkn",
    "orderId": "$id"
}
"@

	Write-Host $jsonString

	Start-Sleep -s 1

	$i++

	$msg = "Processed: $i"

	Write-Host $msg

$headers = @{
 "Accept"="application/json"
 "x-easy-direct"="$token"
 "Content-Type"="application/json"
} 

	$response = Invoke-WebRequest -Uri $checkUrl -Method POST -Body $jsonString -Headers $headers | ConvertTo-HTML

	Write-Host $response
}
} catch {
	$error = $error[0]
}

$result.Close()

$query = @"
exec sp_e4_monitoring 1, 1, "$msg", 'ps:[cable:orderState]'
"@

Write-Host $query
$cmdLog = $connection.CreateCommand()
$cmdLog.CommandText = $query
$result = $cmdLog.ExecuteNonQuery()

$endTime = (Get-Date).ToString("yyyy-MM-dd HH:mm:ss")

Write-Host $startTime
Write-Host $endTime
