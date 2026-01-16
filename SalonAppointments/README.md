1. Ce instalezi
---------------
- Visual Studio Community: https://visualstudio.microsoft.com/vs/community/
  - Workloads de bifat in instalator:
    - ASP.NET and web development
    - .NET desktop development (daca exista proiect desktop in solutie)
- PostgreSQL pentru Windows (include server + psql, optional pgAdmin): https://www.postgresql.org/download/
  - La instalare seteaza parola pentru utilizatorul `postgres` si noteaz-o.

2. Creeaza baza de date (necesar, nu se creeaza automat doar prin run)
---------------------------------------------------------------------
Aplicatia nu creeaza singura baza de date la primul run; trebuie sa o creezi si sa aplici migrarile.

Cu psql (PowerShell/Command Prompt), inlocuieste `parola_ta` cu parola ta:
```
psql -U postgres -c "CREATE DATABASE salon_appointments;"
psql -U postgres -c "CREATE USER salon_user WITH ENCRYPTED PASSWORD 'parola_ta';"
psql -U postgres -c "GRANT ALL PRIVILEGES ON DATABASE salon_appointments TO salon_user;"
```
Alternativ, foloseste pgAdmin pentru aceiasi pasi.

3. Deschide proiectul (ai deja folderul local)
----------------------------------------------
- Deschide Visual Studio.
- File -> Open -> Project/Solution si selecteaza fisierul `.sln` din folderul primit `SalonAppointments`.
- La deschidere, Visual Studio va restaura pachetele NuGet automat; daca nu, deschide Package Manager Console si ruleaza:
  ```
  dotnet restore
  ```

4. Seteaza connection string-ul
-------------------------------
In radacina proiectului web cauta `appsettings.json` sau `appsettings.Development.json`. Daca lipseste, creeaza `appsettings.Development.json` cu:
```
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=salon_appointments;Username=salon_user;Password=parola_ta"
  }
}
```
- Pune parola corecta si ajusteaza host/port daca nu folosesti valorile implicite.

5. Ruleaza migrarile (EF Core)
------------------------------
Migrarile creeaza schema si tabelele in baza de date deja creata la pasul 2.
- Deschide Package Manager Console in Visual Studio (Tools -> NuGet Package Manager -> Package Manager Console).
- Asigura-te ca proiectul cu contextul EF este selectat la "Default project".
- Ruleaza:
  ```
  dotnet ef database update
  ```
- Daca primesti eroare ca `dotnet-ef` lipseste, instaleaza tool-ul global:
  ```
  dotnet tool install --global dotnet-ef
  ```

6. Ruleaza aplicatia
--------------------
Varianta Visual Studio:
- Selecteaza configuratia `Debug` si profilul de start (IIS Express sau numele proiectului).
- Apasa F5 (debug) sau Ctrl+F5 (fara debug).

Varianta linie de comanda (din folderul proiectului de start, cel cu .csproj):
```
dotnet restore
dotnet build
dotnet run
```
- Pentru aplicatie web, vei vedea in consola adresa, de obicei `http://localhost:5000` / `https://localhost:5001`.

7. Date initiale
----------------
- Daca solutia are seeding, la primul `dotnet ef database update` sau la primul start se vor insera date de test.
- Daca nu vezi date, adauga-le manual din pgAdmin sau insereaza scripturi SQL dupa ce schema e creata.