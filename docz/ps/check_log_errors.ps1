$exePath = $("C:\Program Files (x86)\Vodafone-ePOS-Direct\ePOS Import-Client.exe")
$logPath = $("C:\Program Files (x86)\Vodafone-ePOS-Direct\Work\logs\ePOSImportClient.log")
$lastCheckPath = $("C:\Program Files (x86)\Vodafone-ePOS-Direct\config\lastCheck.xml")
$lastCheckLog = $("C:\Program Files (x86)\Vodafone-ePOS-Direct\Work\logs\lastCheck.log")
$serviceName = $("EposClientService")



# $log = Import-Csv -Path $logPath -Delimiter ","

# $log | Format-Table

# $log |Get-Member -Force

$i = 0
 while (1) { 
    $lastCheck = Import-CliXml $lastCheckPath
    "Run: $i; Last check was: $lastCheck"  >> $lastCheckLog
    $lines=Get-Content $logPath
    $needsRestart = 0
    
    foreach ($line in $lines) {
        # 2022-02-16 00:44:43,631:<INFO> Thread-4 de.vodafone.app.epos.importclient.business.ServerCommunicator.evaluateResponse(ServerCommu
        # 2022-02-16 00:44:43,635:<ERROR> Thread-4 de.vodafone.app.epos.i
        $splitLine=$line.split("<")
        
        if($splitLine[1]) {
			$splitLine[0] = $splitLine[0].Trim(":")
			$splitLine[1] = $splitLine[1].Trim(">")
			
            $date = [DateTime]::ParseExact($splitLine[0], "yyyy-MM-dd HH:mm:ss,fff", $null)
			
            if($splitLine[1].StartsWith( "ERROR") -and $date -gt $lastCheck) {
                $needsRestart = 1
                "Error at: $date" >> $lastCheckLog
                break
            }
        }
    }
    
    $lastCheck = Get-Date
    $lastCheck | Export-CliXml $lastCheckPath

    if($needsRestart) {
        #Restart-Service -Name $serviceName
        taskkill /IM "ePOS Import-Client.exe" /F
         
        Start-Process -FilePath $exePath 
    }
 
   sleep 10
   $i++
 }
