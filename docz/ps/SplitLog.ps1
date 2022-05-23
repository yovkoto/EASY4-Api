$dir=$args[0]
$name = "simplesamlphp.log"

$path = [System.IO.Path]::Combine($dir, $name );

if([System.IO.File]::Exists($path)) {
    $d = [System.DateTime]::Now.ToString("yyyyMMddHH");
    $new = [System.IO.Path]::Combine($dir, $name.Replace(".log", "." + $d + ".log") );

    Move-Item $path -Destination $new
}