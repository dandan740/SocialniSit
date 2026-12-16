# SocialniSit

## Architektura

Aplikace je rozdělena do několika vrstvových projektů, což zajišťuje oddělení jednotlivých částí systému a usnadňuje údržbu a rozvoj aplikace.

* **Domain**: Obsahuje obchodní objekty a pravidla. Tato vrstva není závislá na ASP.NET Identity.
* **Application**: Obsahuje aplikační případy užití; projekt Application.Contracts definuje jejich rozhraní a DTO.
* **Infrastructure**: Zajišťuje technické detaily jako jsou Entity Framework Core/PostgreSQL, Identity, repozitáře a úložiště souborů. Tato vrstva implementuje perzistenční, Identity a storage adaptéry.
* **Web**: Prezentuje aplikační rozhraní a slouží jako kořen kompozice, který volá `AddApplication` a `AddInfrastructure`.
* **DatabaseManager**: Samostatně spustitelný projekt pro migrace a seeding databáze.

MVC views dostávají specializované DTO a view modely (například `PostListItem`, `UserProfileDto` a administrační modely), nikoli doménové entity. Vazby na Identity jsou konfigurovány v Infrastructure, ne jako navigace v Domain.

Administrační část umožňuje spravovat uživatele a jejich roli, profily, příspěvky, sledování, komentáře a reakce. Změny komentářů a reakcí procházejí aplikačními službami; administrátor nemůže odebrat roli sám sobě ani poslednímu správci.

Přihlášení uživatelé mohou u příspěvků přidávat a odebírat Like a vkládat komentáře; přehled počtu reakcí a komentáře se zobrazují na hlavní stránce i v seznamu příspěvků..

## Databáze PostgreSQL

Aplikace používá PostgreSQL přes Entity Framework Core/Npgsql. Databáze musí být před spuštěním inicializátoru vytvořená a dosažitelná z prostředí aplikace. Connection string se předává jako `ConnectionStrings__DefaultConnection`; přihlašovací údaje neukládejte do repozitáře.

Příklad pro lokální vývoj (upravte přihlašovací údaje podle svého PostgreSQL serveru):

```powershell
$env:ConnectionStrings__DefaultConnection = Read-Host "PostgreSQL connection string"
$env:Admin__Email = "admin@example.com"
$env:Admin__Password = "Heslo12345"
dotnet run --project .\SocialniSit.DatabaseManager\SocialniSit.DatabaseManager.csproj
```

Po úspěšném dokončení migrací a seedingu lze spustit web:

```powershell
dotnet run --project .\SocialniSit.Web\SocialniSit.Web.csproj
```

Pro vzdálené/produkční PostgreSQL nakonfigurujte TLS s ověřením certifikátu serveru (`SSL Mode=VerifyFull`) a důvěryhodnou CA, omezte síťový přístup databáze na aplikační hosty a použijte dedikovaného databázového uživatele s minimálními potřebnými oprávněními. Přístupová hesla nastavujte přes tajný store hostingu nebo proměnné prostředí.

## Testy

Pro spuštění testů použijte následující příkaz:

```powershell
dotnet test .\SocialniSit.slnx
```

Pokud chcete spustit integrační testy s PostgreSQL podporou běžícími v Dockeru, nastavte proměnnou prostředí `$env:SOCIALNISIT_RUN_POSTGRES_TESTS = "1"` a spusťte následující příkaz:

```powershell
dotnet test .\SocialniSit.Infrastructure.Tests\SocialniSit.Infrastructure.Tests.csproj
```

Upozorňujeme, že pro tyto integrační testy je vyžadován Docker.
