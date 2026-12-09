# Catalog Supermarket (Fresh Market)

Aplicație web pentru gestionarea catalogului de produse al unui supermarket. Utilizatorii pot naviga prin produse, categorii și producători, iar administratorul poate adăuga, modifica și șterge înregistrările din catalog.

Proiect realizat pentru disciplina **Instrumente pentru dezvoltarea programelor**.

---

## Tehnologii folosite

| Categorie | Tehnologie |
|---|---|
| Limbaj / platformă | C#, .NET 9 |
| Framework web | ASP.NET Core (MVC + Razor Pages) |
| Bază de date | SQL Server (LocalDB) |
| ORM | Entity Framework Core 9 (cu migrări) |
| Autentificare | ASP.NET Core Identity |
| Mediu de dezvoltare | Visual Studio 2022 |
| Control al versiunilor | Git, GitHub, GitHub Desktop |
| Pachete | NuGet |

---

## Funcționalități

- Pagină principală de prezentare a magazinului (banner, branduri)
- Gestionarea **produselor** (CRUD: adăugare, vizualizare, editare, ștergere)
- Gestionarea **categoriilor** de produse
- Gestionarea **producătorilor**
- **Autentificare** utilizatori, cu pagini de login și acces refuzat
- **Roluri**: `Administrator` și `Standard User`, cu politici de autorizare
- Creare automată a bazei de date și a contului de administrator la prima pornire

---

## Arhitectură

Aplicația este organizată pe straturi, astfel încât fiecare componentă are o singură responsabilitate:

```
Controller / Pagină  →  Service  →  Repository  →  ApplicationDbContext  →  SQL Server
```

- **Controllers / Views / Pages**: interfața cu utilizatorul și preluarea cererilor
- **Services**: logica aplicației (`ProdusService`, `CategorieService`, `ProducatorService`, `AuthService`)
- **Repositories**: accesul la date (`ProdusRepository`, `CategorieRepository`, `ProducatorRepository`)
- **Data**: `ApplicationDbContext` (Entity Framework Core + Identity)
- **Models**: entitățile aplicației și `ApplicationUser`

Fiecare serviciu și repository are o interfață (`IProdusService`, `IProdusRepository` etc.) și este înregistrat prin **dependency injection** în `Program.cs`.

### Structura proiectului

```
CatalogSupermarket/
├── Controllers/     # Controllere MVC
├── Data/            # ApplicationDbContext
├── Migrations/      # Migrări Entity Framework
├── Models/          # Entități și ApplicationUser
├── Pages/           # Razor Pages
├── Repositories/    # Acces la date
├── Services/        # Logica aplicației
├── Views/           # View-uri MVC
├── wwwroot/         # CSS, JavaScript, imagini
├── Program.cs       # Configurare servicii, securitate și seed
└── appsettings.json # Connection string și setări
```

---

## Instalare și rulare

### Cerințe
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 cu workload-ul **ASP.NET and web development** (include SQL Server LocalDB)

### Pași
1. Clonează repository-ul:
   ```bash
   git clone https://github.com/PatuschinskyAndrei/CatalogSupermarket.git
   ```
2. Deschide fișierul `CatalogSupermarket.slnx` în Visual Studio.
3. Pornește aplicația (**F5**).

La prima rulare, aplicația aplică automat migrările, creează baza de date `CatalogSupermarketDb`, rolurile și contul de administrator.

Connection string-ul se află în `appsettings.json` și poate fi modificat dacă folosești alt server SQL.

### Cont de test (administrator)

| Email | Parolă |
|---|---|
| ion.popescu@gmail.com | 123456 |

---

## Evoluția proiectului

Istoricul complet se găsește în secțiunea **Commits** a repository-ului.

| Versiune | Ce s-a adăugat |
|---|---|
| Versiunea 1 | Structura inițială a aplicației (Razor Pages, pagina principală) |
| Versiunea 2 | Baza de date (EF Core + SQL Server) și CRUD pentru produse |
| Versiunea 3 | Arhitectură pe straturi (Repository + Service) pentru produse, categorii și producători |
| Versiunea 4 | Autentificare și roluri cu ASP.NET Core Identity |
| Versiunea finală | Politici de autorizare, `AuthService`, migrări EF Core |

---

## Instrumente pentru dezvoltare folosite

- **Visual Studio 2022**: scriere cod, depanare, scaffolding pentru controllere și view-uri
- **Git + GitHub + GitHub Desktop**: controlul versiunilor și trasabilitatea proiectului
- **NuGet**: gestionarea pachetelor (EF Core, Identity)
- **Entity Framework Core Tools**: generarea și aplicarea migrărilor
- **SQL Server LocalDB / SQL Server Object Explorer**: baza de date locală

---

## Autor

**Andrei Patuschinsky**
