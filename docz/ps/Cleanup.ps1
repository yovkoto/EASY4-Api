Get-ChildItem -af –Path "C:\inetpub\wwwroot\sso2.vf-easy.de\log\error" -Recurse | Where-Object {($_.LastWriteTime -lt (Get-Date).AddDays(-30))} | Remove-Item

Get-ChildItem -af –Path "C:\inetpub\wwwroot\sso2.vf-easy.de\log" -Recurse | Where-Object {($_.LastWriteTime -lt (Get-Date).AddDays(-7))} | Remove-Item