param(
  [Parameter(Mandatory=$true)] [string] $env
)

if($env -eq $null)
{
    Write-Error "Environemnt missing"
    return
}

$start = [System.DateTime]::Now
$ps = $pwd

$src = ""
$dest = "";
$server = "";

if($env -eq "sm.int")
{
    $src = "D:\prj\vf\easy3\Easy3.Api\Light.Trustlight.Web.Api";
}
elseif($env -eq "sm.prod")
{
    $src = "D:\prj\vf\easy3\Easy3.Api\Light.Trustlight.Web.Api";
}
else 
{
    Write-Error "Environemnt invalid"
    return
}

if($env.EndsWith(".int"))
{
    $server = "vm-int-easy5"
    $dest   = "\\83.169.48.84\c$\inetpub\easy3.tradelight.net"
    $remote = "c:\inetpub\easy3.tradelight.net";
}
elseif($env.EndsWith(".prod"))
{
    $server = "vm-easy5"
    $dest = "\\83.169.48.76\c$\inetpub\vf-easy.de"
    $remote = "C:\inetpub\vf-easy.de";
}

$remoteApi  = [System.IO.Path]::Combine($remote, "api", "bin")
$remoteZip = [System.IO.Path]::Combine($remote, "bak") + '\api.' + ([System.DateTime]::Now).ToString("yyyyMMddHHmm") + ".zip"
$destApi    = [System.IO.Path]::Combine($dest  , "api", "r", "bin")

Write-Host "Current: $ps"
Write-Host $server
Write-Host $env
Write-Host "Source $src"
Write-Host "Dest: $dest"
Write-Host "Dest Api: $destApi"
Write-Host "Remote Api: $remoteApi"
Write-Host "Remote zip: $remoteZip"

cd $src

msbuild Light.Trustlight.Web.Api.csproj /t:Build /p:Configuration=Release

# /t:Build /p:Configuration=Release /p:TargetFrameworkVersion=v4.0
# dotnet build -c Release 

cd $ps

#Set-Item WSMan:\localhost\Client\TrustedHosts -Value $server

Invoke-Command -ComputerName $server {
    param([String]$src, [String]$dest)

    $compress = @{
        Path = $src
        CompressionLevel = 'Fastest'
        DestinationPath = $dest
    }

    Compress-Archive @compress

} -ArgumentList $remoteApi, $remoteZip

Remove-Item -recurse $destApi -force -Verbose -exclude web.config roslyn de Config

Copy-Item -Path $src\bin\* -Destination $destApi -recurse -Force -Verbose

$end = [System.DateTime]::Now 

Write-Host "done $start - $end"