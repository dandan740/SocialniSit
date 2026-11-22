# SocialniSit

## Databáze PostgreSQL

Aplikace používá PostgreSQL přes Entity Framework Core/Npgsql. Databáze musí být před spuštěním inicializátoru vytvořená a dosažitelná z prostředí aplikace. Connection string se předává jako `ConnectionStrings__DefaultConnection`; přihlašovací údaje neukládejte do repozitáře.

Příklad pro lokální vývoj (upravte přihlašovací údaje podle svého PostgreSQL serveru):

```powershell
$env:ConnectionStrings__DefaultConnection = Read-Host "PostgreSQL connection string"
$env:Admin__Email = "admin@example.com"
$env:Admin__Password = "<silné heslo>"
dotnet run --project .\SocialniSit.DatabaseManager\SocialniSit.DatabaseManager.csproj
```

Po úspěšném dokončení migrací a seedingu lze spustit web:

```powershell
dotnet run --project .\SocialniSit.Web\SocialniSit.Web.csproj
```

Pro vzdálené/produkční PostgreSQL nakonfigurujte TLS s ověřením certifikátu serveru (`SSL Mode=VerifyFull`) a důvěryhodnou CA, omezte síťový přístup databáze na aplikační hosty a použijte dedikovaného databázového uživatele s minimálními potřebnými oprávněními. Přístupová hesla nastavujte přes tajný store hostingu nebo proměnné prostředí.

Migrace v projektu jsou nově vytvořeny jako PostgreSQL počáteční migrace. Dřívější lokální SQLite databáze se nemaže, ale její obsah se do nové PostgreSQL databáze automaticky nepřenáší; pro zachování existujících dat je nutný samostatný export/import.