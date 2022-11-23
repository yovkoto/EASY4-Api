# Get the files which should be moved, without folders
$sourcePath='C:\prj_data\easy3\parser\dones';
$targetPath = "D:\archive"

#count files in directory: (Get-ChildItem | Measure-Object).Count

$currentYear = (Get-Date).year
$currentMonth = (Get-Date).month

$pattern = "2022"

$exclude = @('archived', "$currentYear$currentMonth")
$dirs = Get-ChildItem -Path $sourcePath -Directory -Exclude $exclude | where {$_.name -like $pattern + "*"} | Select-Object Name

foreach ($dir in $dirs)
{
    $dir
}

if (!(Test-Path $targetPath))
{
	New-Item $targetPath -type directory
}

# zip it
foreach ($dir in $dirs)
{
    $source = $sourcePath + "\" + $dir.Name
    $archivename = $targetPath + "\" + $pattern + ".tar.gz"

    $source

    tar czvf $archivename $source *

    #tar -rf $archivename $source
    
    #tar -C $source -czvf $archivename *

    #$compress = @{
    #  Path = $source
    #  CompressionLevel = "Fastest"
    #  DestinationPath = $targetPath + "\" + $pattern + ".zip"
    #}

    #Compress-Archive -Update -ErrorAction SilentlyContinue @compress 
}

# remove it

#foreach ($dir in $dirs)
#{	
#    $source = $sourcePath + "\" + $dir.Name
#	Remove-Item $source -Recurse -Force
#}