for(;;) {
 try {
	Get-Date

    #Move-Item -Path "C:\Program Files (x86)\Vodafone-ePOS-Direct\Work\output\*" -Destination "\\83.169.48.121\Work\output" -Recurse

    #Move-Item -Path "C:\Program Files (x86)\Vodafone-ePOS-Direct\Work\temp\*.*" -Destination "\\83.169.48.121\Work\temp" -Recurse

    #Get-ChildItem -Path "C:\Program Files (x86)\Vodafone-ePOS-Direct\Work\output\*.*" -Recurse | Move-Item -Destination "\\83.169.48.121\Work\output"

    $dir = "C:\Program Files (x86)\Vodafone-ePOS-Direct\Work\output\*.*"
    $tar = "\\83.169.48.121\Work\output"
    $files = Get-ChildItem $dir

    foreach ($file in $files) 
    {
        $ts = (Get-Date -format hhmmssfff)
        $s = [System.IO.Path]::Combine([System.IO.Path]::GetDirectoryName( $dir ), $file.Basename + $file.Extension)
        $t = [System.IO.Path]::Combine($tar, $file.Basename + ".89." + $ts + $file.Extension )

        if($file.Extension -eq ".pdf") 
        {
            $t = [System.IO.Path]::Combine($tar, $file.Basename + $file.Extension )
        }

        echo $s => $t

        Move-Item -Path $s -Destination $t
    }
 }
 catch {
  # do something with $_, log it, more likely
 }

 # wait for a minute
 Start-Sleep 1
}