# BokhandelAdmin

BokhandelAdmin är en administrationsapplikation för en bokhandel, utvecklad i **C# med WPF, .NET 10, Entity Framework Core och SQL Server**.

Applikationen används för att hantera böcker, författare och lagersaldo i en befintlig SQL Server-databas. Gränssnittet är uppdelat i flikar och projektet använder en MVVM-inspirerad struktur med separata ViewModels.

## Funktioner

- **Böcker:** Registrera, visa, redigera och ta bort böcker.
- **Författare:** Registrera, redigera och ta bort författare. Dubbletter kontrolleras och borttagning blockeras om författaren är kopplad till böcker.
- **Lagersaldo:** Hantera lagersaldo för böcker per butik.
- **Bokinformation:** Visa bokuppgifter, filtrera efter butik och sortera informationen.
- **Uppdatering:** Data uppdateras automatiskt efter ändringar. Knappen **Uppdatera allt** läser om informationen manuellt.

## Tekniker

- C# och .NET 10
- WPF och XAML
- Entity Framework Core (database-first)
- SQL Server
- LINQ och asynkrona databasoperationer
- MVVM-inspirerad uppdelning

## Förutsättningar

För att bygga och köra projektet behöver du:

1. Visual Studio med stöd för WPF och .NET 10.
2. .NET 10 SDK.
3. En lokal SQL Server-instans som du kan ansluta till.
4. SQL Server Management Studio (SSMS), eller motsvarande verktyg, för att återställa databasen.

## Kom igång

### 1. Klona projektet

Klona repot via GitHub eller Visual Studio och öppna lösningen:

`Labb_2_BokhandelAdmin.slnx`

Återställ NuGet-paketen om Visual Studio inte gör det automatiskt.

### 2. Återställ databasen

Backupfilen finns i:

`BokhandelAdmin/Database/BokhandelDB.bak`

I SQL Server Management Studio:

1. Anslut till din SQL Server-instans.
2. Högerklicka på **Databases** och välj **Restore Database...**.
3. Välj **Device** och peka ut `BokhandelDB.bak`.
4. Ange databasnamnet **BokhandelDB**.
5. Kontrollera på sidan **Files** att data- och loggfilerna får giltiga sökvägar på din dator och inte skriver över någon befintlig databas.
6. Slutför återställningen och kontrollera att databasen och tabellerna visas.

> **Varning:** Återställ inte över en befintlig databas som innehåller data du vill behålla. Använd i så fall ett annat databasnamn och uppdatera anslutningssträngen enligt nästa steg.

Backupen är en ögonblicksbild. Böcker och författare som lagts till efter att backupen skapades ingår inte i filen.

### 3. Konfigurera databasanslutningen

Öppna:

`BokhandelAdmin/appsettings.json`

Standardinställningen är:

```json
{
  "ConnectionStrings": {
    "BokhandelDB": "Server=localhost;Database=BokhandelDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Om din SQL Server körs på `localhost` och databasen heter `BokhandelDB` behöver du normalt inte ändra något.

Om du använder en annan instans ändrar du `Server` till din instans. Exempel för SQL Server Express:

```json
{
  "ConnectionStrings": {
    "BokhandelDB": "Server=.\\SQLEXPRESS;Database=BokhandelDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Observera att bakstreck skrivs dubbelt i JSON. Standardkonfigurationen använder Windows-autentisering. `TrustServerCertificate=True` används här för lokal utveckling och är inte en rekommendation för produktionsdrift.

### 4. Bygg och kör

1. Öppna lösningen i Visual Studio.
2. Kontrollera att `BokhandelAdmin` är startprojekt.
3. Bygg lösningen med **Ctrl + Shift + B**.
4. Starta med **F5**.
5. Kontrollera att bok- och författarlistorna laddas.

## Testa applikationen

Använd gärna testposter och kontrollera följande:

1. **Bokregistrering:** Lägg till en bok med giltigt ISBN och välj minst en författare.
2. **Bokredigering:** Ändra exempelvis pris eller titel och kontrollera att ändringen syns i Bokinformation.
3. **Borttagning av bok:** Kontrollera bekräftelsedialogen och att boken försvinner efter godkänd borttagning.
4. **Författare:** Registrera en ny författare, ändra uppgifterna och testa dubblettkontrollen.
5. **Säker borttagning:** Försök ta bort en författare som är kopplad till en bok. Borttagningen ska blockeras.
6. **Lagersaldo:** Ändra lagersaldo för en bok i en butik och kontrollera resultatet.
7. **Filtrering och sortering:** Använd butiksfiltret och sorteringen i Bokinformation.
8. **Uppdatering:** Kontrollera automatisk uppdatering och knappen **Uppdatera allt**.
9. **Beständighet:** Starta om programmet och kontrollera att sparade ändringar finns kvar.

Testerna ändrar data i den SQL Server-databas som anslutningssträngen pekar på. Använd därför helst en separat testdatabas om du vill bevara backupens ursprungliga innehåll.

## Projektstruktur

```text
Labb_2_BokhandelAdmin/
├── README.md
├── Labb_2_BokhandelAdmin.slnx
└── BokhandelAdmin/
    ├── Commands/
    ├── Configuration/
    ├── Database/
    │   └── BokhandelDB.bak
    ├── Models/
    ├── UIModels/
    ├── ViewModels/
    ├── appsettings.json
    ├── MainWindow.xaml
    └── BokhandelAdmin.csproj
```

## Felsökning

- **Databasen hittas inte:** Kontrollera att backupen är återställd och att databasnamnet i `appsettings.json` stämmer.
- **Kan inte ansluta till SQL Server:** Kontrollera servernamnet, att SQL Server-tjänsten körs och att Windows-kontot har behörighet.
- **`appsettings.json` hittas inte vid körning:** Kontrollera att filens egenskap **Copy to Output Directory** är **Copy if newer**.
- **Projektet bygger inte:** Kontrollera .NET 10 SDK och återställ NuGet-paketen.

## Utvecklare

Jesper Nordbrandt
