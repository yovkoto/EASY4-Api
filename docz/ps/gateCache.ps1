echo "------------------------------------------------------ TOKEN ------------------------------------------------------"
$uri =  [string]::Format("https://gate.vf-easy.de/cache")
#### $uri =  [string]::Format("https://dxl-dev.auth.eu-central-1.amazoncognito.com/oauth2/token")
$headers = @{}
$headers["authorization"] = "Bearer eyJhbGciOiJodHRwOi8vd3d3LnczLm9yZy8yMDAxLzA0L3htbGRzaWctbW9yZSNobWFjLXNoYTI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoic3lzIiwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvdm8vcmV0YWlsZXJOYW1lIjoibGlnaHRkcyIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3ZvaWQiOiI5OTk5OTk5OSIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3Zwa24iOiI5OTk5OTk5OSIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL2Zudm9pZCI6Ijk5OTk5OTk5IiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiUG9ydGFsQWRtaW5pc3RyYXRvciJ9.sY6ioMuD6DolvtS7HJubtTcSYLY-odPlUT6tW2fQo0s"

#$res=(iwr  -Method GET -Uri $uri -Body $body -Headers $headers)

[string[]] $cached = "epm:product", "epm:option", "epm:hardware", "osf:global" , "osf:pcat:products", "Product", "Option", "Hardware";

#[string[]] $cached = "osf:global" ;


if($args.IndexOf("Clear") -ige 0) {
    For ($i=0; $i -lt $cached.Length; $i++) {
        $u = $uri + '/remove/' + $cached[$i]

        $u

        $res=(iwr  -Method DELETE -Uri $u -Body $body -Headers $headers)
    }
}


echo $res