# Systme de Gestion des Ressources Humaines (GRH) - SENTECH

Systme moderne de gestion des ressources humaines bas sur ASP.NET Core MVC avec Entity Framework Core et PostgreSQL.

##  Caractristiques principales

### Exercice 1 - Modlisation & Entity Framework Code First
 **6 entits de domaine** avec relations complexes
- **Departement** : Gestion des dpartements avec budget
- **Poste** : Postes avec plages salariales
- **Employe** : Employs avec informations personnelles et professionnelles
- **Contrat** : Gestion des contrats (CDI, CDD, Stage, Apprentissage)
- **Evaluation** : valuations de performance
- **Conge** : Gestion des demandes de cong

 **Configuration PostgreSQL** 
- Convention snake_case pour les colonnes
- Lazy loading activ
- Migrations EF Core

 **Donnes de seed**
- 4 dpartements
- 7 postes
- 10 employs
- 10 contrats
- 4 valuations
- 3 demandes de cong

### Exercice 2 - Architecture en couches & Services Mtier

 **Pattern Repository + Service**
```
Controllers  Services  Repositories  Database
```

Bnfices :
- Sparation des responsabilits
- Testabilit amliore
- Dcouplage de la logique mtier

 **Rgles de gestion mtier implmentes**

| Rgle | Description | Implmentation |
|-------|-------------|-----------------|
| **RG01** | Un seul contrat actif par employ | EmployeService.AjouterContratAsync() |
| **RG02** | Salaire entre SalaireMin et SalaireMax | EmployeService.AjouterContratAsync() |
| **RG03** | Pas de suppression avec CDI actif ou congs en attente | EmployeService.SupprimerEmployeAsync() |
| **RG04** | Max 30 jours de congs annuels par an | EmployeService.DemanderCongeAsync() |
| **RG05** | ge minimum 18 ans  l'embauche | EmployeService.CreerEmployeAsync() |
| **RG06** | 6 mois minimum d'anciennet pour valuation | EmployeService.AjouterEvaluationAsync() |
| **RG07** | Respect du budget du dpartement | EmployeService.TransfertEmployeAsync() |

 **ServiceResult<T> gnrique**
- Gestion d'erreurs structure
- Messages clairs pour l'utilisateur
- Support des validations

 **Transactions explicites**
- TransfertEmploye : dplacement scuris entre dpartements
- Cohrence des donnes garantie

### Exercice 3 - Contrleurs MVC & Vues Razor

 **EmployeController complet**
- Index : Liste avec pagination (10 par page)
- Create/Edit : Formulaires avec validation
- Delete : Confirmation de suppression
- Details : Vue dtaille
- AjouterContrat : Gestion des contrats
- Contrats : Historique complet

 **ViewModels ddis**
- EmployeListViewModel : Pagination
- EmployeDetailViewModel : Affichage dtails
- EmployeFormViewModel : Cration/dition
- ContratFormViewModel : Gestion contrats

 **Vues Responsive Bootstrap 4**
- Design moderne et professionnel
- Badges colors pour les statuts
- Tables triables
- Pagination ct serveur

##  Architecture SOLID applique

### S - Single Responsibility Principle
```csharp
// Chaque classe a UNE responsabilit
- EmployeService : Logique mtier employ
- EmployeRepository : Accs donnes employ
- EmployeController : Coordination requte/rponse
- EmployeDetailViewModel : Prsentation donnes
```

### O - Open/Closed Principle
```csharp
// Ouvert  l'extension, ferm  la modification
- IRepository<T> : Interface gnrique extensible
- ServiceResult<T> : Gnrique pour tous les rsultats
- Pattern Factory pour les repositories
```

### L - Liskov Substitution Principle
```csharp
// Les implmentations sont substituables
- IEmployeRepository : Peut tre remplace par n'importe quelle implmentation
- IContratRepository : Contrats  implmenter
- IRepository<T> : Base gnrique respecte
```

### I - Interface Segregation Principle
```csharp
// Interfaces spcialises, pas monolithiques
- IEmployeRepository : Spcifique aux employs
- IContratRepository : Spcifique aux contrats
- ICongeRepository : Spcifique aux congs
```

### D - Dependency Inversion Principle
```csharp
// Dpend des abstractions, pas des implmentations concrtes
public class EmployeService : IEmployeService
{
    private readonly IEmployeRepository _employeRepository;
    private readonly IContratRepository _contratRepository;
    // Dpend des interfaces, injecte les dpendances
}
```

##  Installation et dploiement

### Prrequis
- .NET 9.0 SDK
- PostgreSQL 15+
- Visual Studio Code ou Visual Studio 2022+

### tapes d'installation

1. **Cloner le repository**
```bash
git clone <URL_REPOSITORY>
cd ExamenCs
```

2. **Restaurer les dpendances NuGet**
```bash
dotnet restore
```

3. **Configurer PostgreSQL**
```bash
# Crer la base de donnes
createdb grh_db

# Vrifier la connexion dans appsettings.json
"ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Database=grh_db;Username=postgres;Password=postgres;Port=5432"
}
```

4. **Appliquer les migrations**
```bash
dotnet ef database update
# OU dans Package Manager Console
Update-Database
```

5. **Lancer l'application**
```bash
dotnet run
# L'app sera accessible sur https://localhost:5001
```

##  Structure du projet

```
ExamenCs/
 Models/                    # Entits de domaine
    Departement.cs
    Poste.cs
    Employe.cs
    Contrat.cs
    Evaluation.cs
    Conge.cs
    TypeContratEnum.cs
    TypeCongeEnum.cs
 Data/                      # Accs aux donnes
    ApplicationDbContext.cs
    GrhDbInitializer.cs
    Repositories/
        IRepository.cs
        Repository.cs
        EmployeRepository.cs
        ContratRepository.cs
        CongeRepository.cs
 Services/                  # Logique mtier
    IEmployeService.cs
    EmployeService.cs
    ServiceResult.cs
 Controllers/               # Contrleurs MVC
    HomeController.cs
    EmployeController.cs
 ViewModels/                # Objets de transfert de prsentation
    EmployeViewModel.cs
 Views/                     # Vues Razor
    Shared/
       _Layout.cshtml
       _ValidationScriptsPartial.cshtml
    Employe/
       Index.cshtml
       Create.cshtml
       Edit.cshtml
       Details.cshtml
       Delete.cshtml
       AjouterContrat.cshtml
       Contrats.cshtml
    Home/
    Shared/
 wwwroot/                   # Assets statiques
    css/
    js/
    lib/
 Program.cs                 # Configuration application
 appsettings.json          # Configuration production
 appsettings.Development.json
 ExamenCs.csproj           # Dfinition projet
```

##  Modle de donnes

```

   Departement   
 PK: Id          

 Nom [3-50]      
 Code [3-6] UQ   
 Budget          

         
    1        *
    
              
              
    
Poste      Employe 
 PK:     PK: Id   
Code Matricule
Min       Email UQ 
Max       DateNais 
      Genre    
      1   
        *      
          1  *
             
                                 
                                 
              
            Contrat  EvaluationConge
            FK: Emp  FK: Emp  FK: Emp
              
```

##  Cas d'usage principaux

1. **Crer un employ**
   - Validation : ge  18 ans
   - Immatricul automatiquement
   - Affect  un dpartement et poste

2. **Ajouter un contrat**
   - Vrification : salaire dans la plage
   - Une seul contrat actif  la fois
   - Support : CDI, CDD, Stage, Apprentissage

3. **Transfrer un employ**
   - Clture ancien contrat
   - Cration nouveau contrat
   - Vrification budget nouveau dpartement
   - Transaction scurise

4. **Demander un cong**
   - Validation : 6 mois anciennet
   - Limite : 30 jours annuels
   - tat : En attente  Approuv  Rejet

5. **valuer un employ**
   - Condition : 6 mois minimum
   - Notation : 0-20
   - Feedback : Qualit automatique

##  Scurit

-  Validation ct client ET serveur
-  Anti-CSRF tokens dans tous les POST
-  Injection de dpendances pour dcouplageavond
-  Gestion des erreurs structure
-  Logging des oprations sensibles
-  Lazy loading pour viter les requtes N+1

##  Dploiement sur Azure (optionnel)

```bash
# Publier sur Azure App Service
dotnet publish -c Release

# Utiliser Azure SQL Database  la place de PostgreSQL (si ncessaire)
# Adapter la chane de connexion dans Azure Key Vault
```

##  Tests (recommand)

```bash
# Crer un projet de test
dotnet new xunit -n ExamenCs.Tests

# Tests unitaires sur les services
# Tests d'intgration avec BD
# Tests des contrleurs
```

##  Support

Pour questions ou issues, consultez la documentation des technologies utilises :
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [PostgreSQL](https://www.postgresql.org/docs/)
- [Bootstrap 4](https://getbootstrap.com/docs/4.6/)

---

**Dvelopp par :** Examen C# 2026  
**Dernire mise  jour :** 2026-05-02  
**Version :** 1.0.0
