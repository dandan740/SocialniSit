# SocialniSit

## Inicializace databáze

Migrace Entity Framework Core a vytvoření základních rolí/admin účtu se provádějí samostatně před spuštěním webové aplikace. Běžný start webu databázi ani účty nemění.

Z kořene repozitáře spusťte v PowerShellu:

```powershell
Set-Location .\SocialniSit.Web
$env:ConnectionStrings__DefaultConnection = "Data Source=socialnisit.db"
$env:Admin__Email = "admin@example.com"
$env:Admin__Password = "<silné heslo>"
dotnet run --project ..\SocialniSit.DatabaseManager\SocialniSit.DatabaseManager.csproj
```

Po úspěšném dokončení spusťte web ve stejné konzoli, aby použil stejné nastavení připojení:

```powershell
dotnet run
```

Pro nasazení spusťte publikovaný `SocialniSit.DatabaseManager` jako samostatný krok před nasazením/spuštěním webu. Nastavení `ConnectionStrings__DefaultConnection`, `Admin__Email` a `Admin__Password` musí být dostupné oběma procesům; heslo nastavujte přes bezpečné úložiště tajemství, nikoli do zdrojového kódu nebo konfiguračního souboru.