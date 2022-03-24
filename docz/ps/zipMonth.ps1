$dir   = $args[2]
$month = $args[1]
$year  = $args[0]

$range = [System.DateTime]::Parse( [System.String]::Format("{0}-{1}-01", $year, $month) )

$file = [System.String]::Format("docs.{0}{1}.zip", $year, $month.ToString("D2"));

$file = [System.IO.Path]::Combine($dir, $file)

Get-ChildItem $dir -Filter *.pdf | 
Foreach-Object {
    if($_.LastWriteTime.Month -eq $range.Month -and $_.LastWriteTime.Year -eq $range.Year ) {
        Write-Host "Add to zip $($file) -> $($_.FullName)"

        Compress-Archive -Path $_.FullName -Update -DestinationPath $file

        Remove-Item $_.FullName 
    }
}
