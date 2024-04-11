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
    $src = "D:\prj\vf\easy3\Easy3.Ui";
}
elseif($env -eq "sm.prod")
{
    $src = "D:\prj\vf\easy3\Easy3.Ui";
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

$remoteUi  = [System.IO.Path]::Combine($remote, "ui")
$remoteZip = [System.IO.Path]::Combine($remote, "bak") + '\ui.' + ([System.DateTime]::Now).ToString("yyyyMMddHHmm") + ".zip"
$destUi    = [System.IO.Path]::Combine($dest  , "ui")

Write-Host $server
Write-Host $env
Write-Host "Source $src"
Write-Host "Dest: $dest"
Write-Host "Remote UI: $remoteUi"
Write-Host "Remote zip: $remoteZip"

cd $src

npm run build

$src = [System.IO.Path]::Combine($src, "build")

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

} -ArgumentList $remoteUi, $remoteZip

Remove-Item -recurse $destUi -force -Verbose -exclude web.config, index.php, meta.txt, logout.php, logout.js

Copy-Item -Path $src\* -Destination $destUi -recurse -Force -Verbose

$end = [System.DateTime]::Now 

Write-Host "done $start - $end"
