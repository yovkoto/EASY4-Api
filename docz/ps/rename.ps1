    #Move-Item -Path "C:\Program Files (x86)\Vodafone-ePOS-Direct\Work\output\*" -Destination "\\83.169.48.121\Work\output" -Recurse

    #Move-Item -Path "C:\Program Files (x86)\Vodafone-ePOS-Direct\Work\temp\*.*" -Destination "\\83.169.48.121\Work\temp" -Recurse

    #Get-ChildItem -Path "C:\Program Files (x86)\Vodafone-ePOS-Direct\Work\output\*.*" -Recurse | Move-Item -Destination "\\83.169.48.121\Work\output"

    $path = "\\83.169.48.121\work\done\docs\"

    $dir = $path + "*.*.pdf"
    $files = Get-ChildItem $dir | Where-Object { $_.LastWriteTime -gt "2022-03-02" } #| Select-Object -last 2

    foreach ($file in $files) 
    {
        $file

        $sa = $file.Basename.Split(".")

        $s = [System.IO.Path]::Combine($path, $file.Basename + $file.Extension)
        $t = $sa[0] + $file.Extension

        Rename-Item -Path $s -NewName $t

        echo $s => $t
    }