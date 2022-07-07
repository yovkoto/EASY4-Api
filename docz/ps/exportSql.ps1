# Invoke-Sqlcmd -Query "Select id, name from sysobjects" -ServerInstance "sql1\sql1" -Database "otelo_raw" > d:\export.csv

Invoke-Sqlcmd -Query "Select * from middleware_order" -ServerInstance "sql1\sql1" -Database "otelo_raw" | Select-Object * -ExcludeProperty ItemArray, Table, RowError, RowState, HasErrors | ConvertTo-Json | Out-File d:\export.middleware_order.json

# Invoke-Sqlcmd -ServerInstance 'sql1\sql1' -Database 'otelo_raw' | Select-Object * -ExcludeProperty ItemArray, Table, RowError, RowState, HasErrors | ConvertTo-Json | Out-File .\vacancies.json