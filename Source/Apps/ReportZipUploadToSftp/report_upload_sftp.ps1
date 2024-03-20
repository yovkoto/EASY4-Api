# Paths and settings
$sourceFolder = "\\MA5028507\Users\frederikk\Desktop\Giga"
$7zipPath = "C:\Program Files\7-Zip\7z.exe"  # Adjust path as needed
$zipPassword = '@F1''pzm`yY%.$*2@\vj1' # @F1'pzm`yY%.$*2@\vj1

# SFTP Settings
$sftpHost = "vodafone-sftp.vf-easy.de"
$sftpUsername = "lightds"
$sftpPrivateKeyPath = "C:\inetpub\vf-easy.de\apps\report-upload-vodafone-sftp\sftp-lightkey.ppk"  # Your private key file
$remotePath = "/data/out/"

# Load WinSCP .NET assembly
Add-Type -Path "C:\Program Files\WinSCP\WinSCPnet.dll"

# Get the last two files created today
$today = Get-Date -Format "yyyy-MM-dd"
# TODO: switch LastWriteTime with CreationTime
$files = Get-ChildItem $sourceFolder -File | Where-Object { $_.LastWriteTime -gt $today } | Sort-Object CreationTime -Descending | Select-Object -First 2

# Process each file
foreach ($file in $files) {
    $filePath = $file.FullName

    if ($file.Name -like 'vf-easy_employee_data*') {
        $filePath =$file.Directory.FullName + "\" + "vf-easy_employee_data.csv";

        Copy-Item -Path $file.FullName -Destination $filePath -Force   
    }
    elseif ($file.Name -like 'vf-base_data_report*') {
        $filePath =$file.Directory.FullName + "\" + "vf-base_data_report.csv";

        Copy-Item -Path $file.FullName -Destination $filePath -Force
    }

    $zipFilePath = $filePath.Replace(".csv", "") + ".zip"
    # Zip and password protect the file
    & $7zipPath a -tzip -p"$zipPassword" -mem=AES256 $zipFilePath $filePath

    # SFTP Upload
    $sessionOptions = New-Object WinSCP.SessionOptions
    $sessionOptions.Protocol = [WinSCP.Protocol]::Sftp
    $sessionOptions.HostName = $sftpHost
    $sessionOptions.UserName = $sftpUsername
    $sessionOptions.SshPrivateKeyPath = $sftpPrivateKeyPath
    $sessionOptions.SshHostKeyPolicy = [WinSCP.SshHostKeyPolicy]::GiveUpSecurityAndAcceptAny

    $session = New-Object WinSCP.Session

    try {
        $session.Open($sessionOptions)
        $transferOptions = New-Object WinSCP.TransferOptions
        $transferOptions.TransferMode = [WinSCP.TransferMode]::Binary
        $session.PutFiles($zipFilePath, $remotePath, $False, $transferOptions).Check()
    }
    finally {
        $session.Dispose()

        if (Test-Path -path $zipFilePath) {
            Remove-Item -Path $zipFilePath
        }
        
        if (Test-Path -path "$sourceFolder\vf-base_data_report.csv") {
            Remove-Item -Path "$sourceFolder\vf-base_data_report.csv" -Force
        }

        if (Test-Path -path "$sourceFolder\vf-easy_employee_data.csv") {
            Remove-Item -Path "$sourceFolder\vf-easy_employee_data.csv" -Force
        }
    }
}
