#  Structure du projet GRH SENTECH

## Architecture complte

```
examenCs/

  examenCs.sln                    # Solution Visual Studio

 ExamenCs/                          # Projet principal ASP.NET Core MVC

     ExamenCs.csproj             # Dfinition du projet
     Program.cs                  # Configuration de l'application
     appsettings.json            # Paramtres production
     appsettings.Development.json # Paramtres dveloppement

    Models/                        # Couche Domaine
        Departement.cs          # Entit Dpartement (1.1)
        Poste.cs                # Entit Poste (1.1)
        Employe.cs              # Entit Employ (1.1)
        Contrat.cs              # Entit Contrat (1.1)
        Evaluation.cs           # Entit valuation (1.1)
        Conge.cs                # Entit Cong (1.1)
        TypeContratEnum.cs      # Enum TypeContrat
        TypeCongeEnum.cs        # Enum TypeConge + StatutConge
        ErrorViewModel.cs       # ViewModel erreur (homothtie)

    Data/                          # Couche Accs aux donnes
        ApplicationDbContext.cs # DbContext + Fluent API (1.3)
        GrhDbInitializer.cs     # Seed data (1.2)
      
       Repositories/              # Pattern Repository (2.1)
            IRepository.cs      # Interface gnrique
            Repository.cs       # Implmentation gnrique
            EmployeRepository.cs # Spcialis Employ (2.1)
            ContratRepository.cs # Spcialis Contrat (2.1)
            CongeRepository.cs   # Spcialis Cong (2.1)

    Services/                      # Couche Mtier (2.2, 2.3)
        ServiceResult.cs        # Rsultat gnrique (2.3)
        EmployeService.cs       # Service Employ (RG01-RG07)
        IEmployeService.cs      # Interface du service

    Controllers/                   # Couche Prsentation (3.1)
        HomeController.cs       # Contrleur d'accueil
        EmployeController.cs    # Contrleur Employ (3.1)

    ViewModels/                    # Objets transfert prsen. (3.2)
        EmployeViewModel.cs     # ViewModels (3.2)
           EmployeListViewModel
           EmployeDetailViewModel
           EmployeFormViewModel
           ContratFormViewModel
           DepartementSelectItem
           PosteSelectItem

    Views/                         # Vues Razor (3.3)
       Home/
           Index.cshtml
           Privacy.cshtml
      
       Employe/                   # Vues Employ (3.3)
           Index.cshtml        # Liste pagine (3.3)
           Create.cshtml       # Formulaire cration (3.3)
           Edit.cshtml         # Formulaire dition (3.3)
           Details.cshtml      # Dtails employ (3.3)
           Delete.cshtml       # Confirmation suppression (3.3)
           AjouterContrat.cshtml # Form contrat (3.3)
           Contrats.cshtml     # Liste contrats (3.3)
      
       Shared/
           _Layout.cshtml      # Layout principal (3.3)
           _Layout.cshtml.css  # Styles layout
           _ValidationScriptsPartial.cshtml
           Error.cshtml        # Page d'erreur
      
       _ViewImports.cshtml
       _ViewStart.cshtml

    wwwroot/                       # Fichiers statiques
       css/
           site.css            # Styles personnaliss
       js/
           site.js             # Scripts personnaliss
       lib/
           bootstrap/             # Bootstrap 4 (3.3)
           jquery/                # jQuery
           jquery-validation/     # Validation jQuery
           jquery-validation-unobtrusive/
   
    Properties/
        launchSettings.json
   
    bin/                           # Compilation (IGNORE)
    obj/                           # Objets compilation (IGNORE)


  README.md                       # Documentation principale
  QUICKSTART.md                   # Guide 5 minutes
  PRINCIPES_SOLID.md              # Explication SOLID
  CHECKLIST.md                    # Validation exercices
  init-database.sql               # Script PostgreSQL
  .gitignore                      # Git ignore
  STRUCTURE.md                    # Ce fichier


```

---

##  Correspondance avec exercices

### Exercice 1 - Modlisation (5 pts)
```
 Models/ (Departement, Poste, Employe, Contrat, Evaluation, Conge)
 Data/ApplicationDbContext.cs (Fluent API, snake_case)
 Data/GrhDbInitializer.cs (Seed data)
 ExamenCs.csproj (NuGet packages)
```

### Exercice 2 - Services (5 pts)
```
 Data/Repositories/ (IRepository<T>, Repository<T>)
 Data/Repositories/EmployeRepository (spcialis)
 Data/Repositories/ContratRepository (spcialis)
 Services/EmployeService (RG01-RG07)
 Services/ServiceResult<T> (gnrique)
```

### Exercice 3 - Contrleurs & Vues (5 pts)
```
 Controllers/EmployeController (Index, Create, Edit, Delete, Details, etc.)
 ViewModels/EmployeViewModel (Mapping)
 Views/Employe/*.cshtml (Vues Razor Bootstrap 4)
 Views/Shared/_Layout.cshtml (Navigation)
```

---

##  Statistiques du projet

| lment | Nombre |
|---------|--------|
| **Entits de domaine** | 6 |
| **Interfaces** | 7 |
| **Classes services** | 1 |
| **Repositories** | 5 |
| **Controllers** | 2 |
| **ViewModels** | 5 |
| **Vues Razor** | 7 |
| **Rgles mtier (RG)** | 7 |
| **Migrations EF** | 1 |
| **Donnes de seed** | 37 entits |
| **Principes SOLID appliqus** | 5/5 |

---

##  Flux de donnes - Exemple : Crer un employ

```
1. Utilisateur  GET /Employe/Create
                   
2. EmployeController.Create() [GET]
    Charge Departements (Repository.GetAllAsync)
    Charge Postes (Repository.GetAllAsync)
    Mappe  EmployeFormViewModel
                   
3. Retourne Create.cshtml avec form Bootstrap
                   
4. Utilisateur remplit form et POST
                   
5. EmployeController.Create(EmployeFormViewModel) [POST]
    Valide ModelState
    Mappe  Employe entity
    Appelle EmployeService.CreerEmployeAsync()
                   
6. EmployeService.CreerEmployeAsync()
    Valide RG05 (ge  18)
    Valide unicit Matricule (Repository.GetByMatricule)
    Valide unicit Email (Repository.GetByEmail)
    Ajoute entity (Repository.AddAsync)
    Sauvegarde (Repository.SaveChangesAsync)
                   
7. Repository.AddAsync() + SaveChangesAsync()
    DbSet.AddAsync(employe)
    _context.SaveChangesAsync()
                   
8. ApplicationDbContext
    Gnre INSERT SQL
    Excute via Npgsql
                   
9. PostgreSQL Database
    INSERT INTO employes (...)
                   
10. Service retourne ServiceResult<Employe>
     Success = true
     Message = "Employ cr..."
     Data = nouvel employe
                   
11. Controller reoit result
     Si Success  RedirectToAction("Index")
     Si Erreur  Affiche message et re-affiche form
                   
12. Utilisateur redirig vers /Employe/Index
     Voit le nouvel employ en liste
```

---

##  Dpendances NuGet

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.0" />
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="9.0.0" />
<PackageReference Include="System.ComponentModel.Annotations" Version="5.0.0" />
```

---

##  Scurit & Bonnes pratiques

 **Injection de dpendances** : Dpend des abstractions  
 **Async/await** : Pas de blocages threads  
 **Validations** : Client ET serveur  
 **Anti-CSRF** : @Html.AntiForgeryToken()  
 **Gestion erreurs** : Try/catch + ServiceResult  
 **Logging** : Configur en Debug mode  
 **Lazy loading** : vite N+1 queries  
 **Transactions** : Utilises pour oprations critiques  
 **SOLID** : 5/5 principes appliqus  

---

##  Fichiers documentation

| Fichier | Contenu |
|---------|---------|
| README.md | Vue d'ensemble, installation, architecture |
| QUICKSTART.md | Guide 5 minutes, commandes essentielles |
| PRINCIPES_SOLID.md | Explications dtailles SOLID + exemples |
| CHECKLIST.md | Validation de tous les exercices |
| STRUCTURE.md | Ce fichier - structure complte |

---

##  Prt  la production ?

### Avant dploiement
- [ ] Remplacer "localhost" par serveur PostgreSQL rel
- [ ] Utiliser appsettings.Production.json avec vraie chane
- [ ] Ajouter authentification/autorisation
- [ ] Ajouter HTTPS obligatoire
- [ ] Configurer logging (Application Insights, etc.)
- [ ] Tests unitaires + intgration
- [ ] Code review
- [ ] Security audit

### Stack production propose
- **Backend** : Azure App Service + ASP.NET Core
- **BD** : Azure Database for PostgreSQL
- **Storage** : Azure Blob Storage (documents)
- **Cache** : Azure Cache for Redis
- **CDN** : Azure CDN (assets statiques)
- **Monitoring** : Application Insights
- **Secrets** : Azure Key Vault

---

##  Apprentissages cls

 Architecture MVC stricte  
 Pattern Repository + Service  
 Entity Framework Core 9.0  
 PostgreSQL avec Npgsql  
 SOLID principles appliqus  
 Async/await systmatique  
 Validation multi-niveaux  
 Bootstrap 4 responsive  
 Pagination ct serveur  
 Transactions explicites  

---

**Code professionnel, maintenable et scalable ! **

*Gnr : 2026-05-02*  
*Examen C# - GRH SENTECH*
