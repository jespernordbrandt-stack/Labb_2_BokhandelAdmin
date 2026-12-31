###### \# BokhandelAdmin

###### 

###### BokhandelAdmin är en WPF-applikation utvecklad i C# och .NET 10.

###### 

###### Applikationen används för att administrera en bokhandel

###### med hjälp av Entity Framework Core och SQL Server.

###### 

###### \## Funktioner

###### 

###### \- Registrera nya böcker

###### \- Redigera befintliga böcker

###### \- Ta bort böcker

###### \- Registrera författare

###### \- Redigera författare

###### \- Ta bort författare

###### \- Hantera lagersaldo

###### \- Visa bokinformation

###### \- Filtrera böcker efter butik

###### \- Sortera bokinformation

###### \- Automatisk uppdatering efter databasändringar

###### \- Manuell uppdatering av information

###### 

###### \## Tekniker

###### 

###### \- C#

###### \- .NET 10

###### \- WPF

###### \- Entity Framework Core

###### \- SQL Server

###### \- LINQ

###### \- MVVM

###### 

###### \## Förutsättningar

###### 

###### För att köra projektet behövs:

###### 

###### \- Visual Studio med stöd för .NET 10 och WPF

###### \- .NET 10 SDK

###### \- SQL Server

###### \- Databasen BokhandelDB

###### 

###### \## Installation

###### 

###### 1\. Klona projektet från GitHub.

###### 2\. Öppna projektet i Visual Studio.

###### 3\. Återställ NuGet-paketen.

###### 4\. Återställ databasen BokhandelDB från medföljande backup.

###### 5\. Kontrollera anslutningssträngen i appsettings.json.

###### 6\. Bygg projektet.

###### 7\. Starta applikationen.

###### 

###### \## Databaskonfiguration

###### 

###### Databasanslutningen konfigureras i appsettings.json.

###### 

###### Exempel:

###### 

###### ```json

###### {

###### &#x20; "ConnectionStrings": {

###### &#x20;   "BokhandelDB": "Server=localhost;Database=BokhandelDB;Trusted\_Connection=True;TrustServerCertificate=True;"

###### &#x20; }

###### }

###### ```

###### 

###### Ändra Server om SQL Server körs på en annan instans.

###### 

###### \## Databas

###### 

###### Applikationen använder databasen BokhandelDB.

###### 

###### Entity Framework Core används för att kommunicera

###### med databasen.

###### 

###### Databasen innehåller bland annat:

###### 

###### \- Böcker

###### \- Författare

###### \- Förlag

###### \- Kategorier

###### \- Butiker

###### \- Lagersaldo

###### \- Ordrar

###### 

###### \## Testning

###### 

###### Följande funktioner bör kontrolleras:

###### 

###### 1\. Registrera en bok.

###### 2\. Redigera en bok.

###### 3\. Ta bort en bok.

###### 4\. Registrera en författare.

###### 5\. Redigera en författare.

###### 6\. Ta bort en författare utan bokkopplingar.

###### 7\. Kontrollera att borttagning blockeras vid bokkopplingar.

###### 8\. Ändra lagersaldo.

###### 9\. Filtrera bokinformation efter butik.

###### 10\. Kontrollera automatisk och manuell uppdatering.

###### 

###### \## Utvecklare

###### 

###### Jesper Nordbrandt

