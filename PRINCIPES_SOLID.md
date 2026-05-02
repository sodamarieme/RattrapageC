# Documentation SOLID - Implmentation dans le projet GRH

## 1. Single Responsibility Principle (SRP)

###  Chaque classe a une SEULE raison de changer

#### Exemple 1 : Sparation Modles/Services
```csharp
//  MAUVAIS - SRP viol
public class Employe 
{
    public void CreerEmploye() { } // FAUX : la classe ne devrait pas crer elle-mme
    public void EnvoyerEmail() { } // FAUX : pas la responsabilit du modle
    public void SaveToDb() { }     // FAUX : access aux donnes
}

//  BON - SRP respect
public class Employe 
{
    // Proprits d'une entit employ uniquement
    public int Id { get; set; }
    public string Nom { get; set; }
    
    // Logique mtier localise : validation, calculs
    public int CalculerAge(DateTime dateReference) => /* ... */;
    public decimal? ObtenirSalaireActuel(DateTime date) => /* ... */;
}

public class EmployeService : IEmployeService
{
    // Responsabilit : orchestrer crations, validations, rgles mtier
    public async Task<ServiceResult<Employe>> CreerEmployeAsync(Employe employe) { }
}

public class EmployeRepository : IEmployeRepository
{
    // Responsabilit : accs aux donnes uniquement
    public async Task<Employe?> GetByIdAsync(int id) { }
}
```

#### Avantages
-  Modification = une seule classe  changer
-  Tests = chaque classe teste indpendamment
-  Rutilisabilit = composants cohsifs

---

## 2. Open/Closed Principle (OCP)

###  Ouvert  l'EXTENSION, Ferm  la MODIFICATION

#### Exemple 1 : Interfaces gnriques
```csharp
//  MAUVAIS - Ferm  l'extension
public class EmployeRepository
{
    public async Task<Employe> GetByIdAsync(int id) { }
}

public class ContratRepository
{
    public async Task<Contrat> GetByIdAsync(int id) { }
}
// => Duplication = besoin d'ajouter pour chaque type

//  BON - Generic interface : ouvert  l'extension
public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(int id);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity> AddAsync(TEntity entity);
}

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    // Implmentation gnrique utilisable pour TOUTES les entits
    // Nouvelle entit ? Cre un repository spcialis hritant de Repository<T>
}

public class EmployeRepository : Repository<Employe>, IEmployeRepository
{
    // Ajoute SEULEMENT les mthodes spcifiques aux employs
    public async Task<Employe?> GetByMatriculeAsync(string matricule) { }
}
```

#### Exemple 2 : ServiceResult<T> gnrique
```csharp
//  MAUVAIS - Rsultats monolithiques
public class EmployeCreationResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
}

public class ContratCreationResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
}

//  BON - Rsultat gnrique extensible
public class ServiceResult<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T? Data { get; set; }
}

// Utilisable partout :
var resultat1 = ServiceResult<Employe>.SuccessResult(employe);
var resultat2 = ServiceResult<Contrat>.SuccessResult(contrat);
var resultat3 = ServiceResult<(List<Employe>, int)>.SuccessResult(data);
```

#### Avantages
-  Extension = nouvelle entit sans modifier le code existant
-  Maintenance = ajouter des fonctionnalits = ajouter du code
-  Compatibilit = code existant continue de fonctionner

---

## 3. Liskov Substitution Principle (LSP)

###  Les implmentations doivent tre SUBSTITUABLES  l'interface

#### Exemple 1 : Repositories interchangeables
```csharp
//  BON - Implmentations respectent le contrat
public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(int id);
}

// Cette implmentation peut remplacer n'importe quelle autre
public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    public virtual async Task<TEntity?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }
}

// Code client : n'importe quelle implmentation fonctionne
public class EmployeService
{
    private readonly IRepository<Employe> _repository;
    
    public EmployeService(IRepository<Employe> repository)
    {
        _repository = repository; // Peut tre Repository<Employe> ou Mock<IRepository<Employe>>
    }
}
```

#### Exemple 2 : ServiceResult cohrent
```csharp
//  BON - Tous les rsultats se comportent identiquement
var result = serviceMethod();

// Peu importe le type T, ce code fonctionne :
if (result.Success)
{
    var data = result.Data;
}
else
{
    Console.WriteLine(result.Message);
}
```

#### Avantages
-  Testabilit = utiliser des Mocks sans changer le code
-  volutivit = changer d'implmentation sans casser le code client
-  Contrats respects = comportement prvisible

---

## 4. Interface Segregation Principle (ISP)

###  Les clients ne doivent pas dpendre de services qu'ils n'utilisent pas

#### Exemple 1 : Interfaces spcialises
```csharp
//  MAUVAIS - Interface norme non spcialise
public interface IDataService
{
    // Employs
    Task<Employe?> GetEmployeById(int id);
    Task CreateEmploye(Employe emp);
    
    // Contrats
    Task<Contrat?> GetContratById(int id);
    Task CreateContrat(Contrat cont);
    
    // Congs
    Task<Conge?> GetCongeById(int id);
    Task CreateConge(Conge conge);
    
    // ... 50 autres mthodes
    // Problme : chaque classe doit implmenter TOUTES les mthodes
}

//  BON - Interfaces sgrgues par domaine
public interface IEmployeRepository : IRepository<Employe>
{
    Task<Employe?> GetByMatriculeAsync(string matricule);
    Task<IEnumerable<Employe>> GetByDepartementAsync(int departementId);
}

public interface IContratRepository : IRepository<Contrat>
{
    Task<Contrat?> GetContratActifAsync(int employeId, DateTime date);
    Task<bool> HasContratsActifsAsync(int employeId, DateTime date);
}

public interface ICongeRepository : IRepository<Conge>
{
    Task<IEnumerable<Conge>> GetCongesAnnuelAsync(int employeId, int annee);
    Task<bool> HasChevauchementAsync(int employeId, DateTime debut, DateTime fin);
}

// Avantage : chaque classe n'implmente QUE ce dont elle a besoin
```

#### Exemple 2 : Interfaces mtier spcialises
```csharp
//  MAUVAIS
public interface IEmployeService
{
    Task CreateEmploye(...);
    Task CreateContrat(...);
    Task CreateConge(...);
    Task CreateEvaluation(...);
    Task DeleteEmploye(...);
    Task GetAllEmployes(...);
    // ... tout mlang
}

//  BON - Services sgrus par responsabilit
public interface IEmployeService
{
    Task<ServiceResult<Employe>> CreerEmployeAsync(Employe employe);
    Task<ServiceResult<Employe>> MettreAJourEmployeAsync(Employe employe);
    Task<ServiceResult> SupprimerEmployeAsync(int employeId);
    
    // Contrats (responsabilit du service employ)
    Task<ServiceResult<Contrat>> AjouterContratAsync(int employeId, Contrat contrat);
    Task<ServiceResult> TransfertEmployeAsync(int employeId, int nouveauDepartementId, decimal nouveauSalaire);
    
    // Congs (responsabilit du service employ)
    Task<ServiceResult<Conge>> DemanderCongeAsync(int employeId, Conge conge);
    
    // valuations
    Task<ServiceResult<Evaluation>> AjouterEvaluationAsync(int employeId, Evaluation evaluation);
}

// Utilisation spcialise :
private readonly IEmployeService _employeService;
// Utilise SEULEMENT les mthodes ncessaires
```

#### Avantages
-  Clart = interfaces claires, focused
-  Flexibilit = implmentations minimalistes
-  Maintenabilit = moins de dpendances inutiles

---

## 5. Dependency Inversion Principle (DIP)

###  Dpendre des ABSTRACTIONS, pas des IMPLMENTATIONS concrtes

#### Exemple 1 : Injection de dpendances
```csharp
//  MAUVAIS - Dpend de l'implmentation concrte
public class EmployeService
{
    private readonly EmployeRepository _repository; // CONCRET
    private readonly EmployeValidator _validator;   // CONCRET
    
    public EmployeService()
    {
        _repository = new EmployeRepository();      // COUPL
        _validator = new EmployeValidator();
    }
    
    // Problme : impossible de mocker, impossible de remplacer
}

//  BON - Dpend d'abstractions
public class EmployeService : IEmployeService
{
    private readonly IEmployeRepository _repository;      // ABSTRAIT
    private readonly IContratRepository _contratRepository;
    private readonly IRepository<Evaluation> _evaluationRepository;
    
    // Les dpendances sont INJECTES, pas cres ici
    public EmployeService(
        IEmployeRepository employeRepository,
        IContratRepository contratRepository,
        IRepository<Evaluation> evaluationRepository)
    {
        _repository = employeRepository ?? throw new ArgumentNullException(nameof(employeRepository));
        _contratRepository = contratRepository ?? throw new ArgumentNullException(nameof(contratRepository));
        _evaluationRepository = evaluationRepository ?? throw new ArgumentNullException(nameof(evaluationRepository));
    }
}

// Enregistrement dans Program.cs
services.AddScoped<IEmployeRepository, EmployeRepository>();
services.AddScoped<IContratRepository, ContratRepository>();
services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
services.AddScoped<IEmployeService, EmployeService>();
```

#### Exemple 2 : Testabilit avec Mocks
```csharp
//  Grce au DIP, on peut tester facilement
[TestFixture]
public class EmployeServiceTests
{
    [Test]
    public async Task CreerEmployeAsync_WithValidData_ReturnsSuccess()
    {
        // Arrange - crer des Mocks
        var mockEmployeRepository = new Mock<IEmployeRepository>();
        var mockContratRepository = new Mock<IContratRepository>();
        var mockEvaluationRepository = new Mock<IRepository<Evaluation>>();
        
        // Configurer le comportement des Mocks
        mockEmployeRepository
            .Setup(r => r.GetByMatriculeAsync(It.IsAny<string>()))
            .ReturnsAsync((Employe?)null);
        
        var service = new EmployeService(
            mockEmployeRepository.Object,
            mockContratRepository.Object,
            mockEvaluationRepository.Object);
        
        // Act
        var employe = new Employe { /* ... */ };
        var result = await service.CreerEmployeAsync(employe);
        
        // Assert
        Assert.IsTrue(result.Success);
    }
}
```

#### Exemple 3 : Configuration flexible
```csharp
// Program.cs - Configuration centralise des dpendances
var builder = WebApplication.CreateBuilder(args);

// Dpendances infrastructure
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString)
           .UseLazyLoadingProxies()
           .EnableSensitiveDataLogging(builder.Environment.IsDevelopment()));

// Repositories
builder.Services.AddScoped<IEmployeRepository, EmployeRepository>();
builder.Services.AddScoped<IContratRepository, ContratRepository>();
builder.Services.AddScoped<ICongeRepository, CongeRepository>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Services mtier
builder.Services.AddScoped<IEmployeService, EmployeService>();

// Contrleurs utiliseront automatiquement ces implmentations
```

#### Avantages
-  Testabilit = Mocks remplacent les implmentations
-  Flexibilit = Changer de BD = juste remplacer l'implmentation
-  Maintenabilit = Changements centraliss
-  Rutilisabilit = Dpendances explicites

---

##  Tableau rcapitulatif SOLID

| Principe | Problme | Solution | Bnfice |
|----------|----------|----------|----------|
| **S**RP | Classes avec trop de responsabilits | Une responsabilit par classe | Tests, maintenance faciles |
| **O**CP | Modifications = code existant chang | Dpendre d'abstractions | Extension sans modification |
| **L**SP | Implmentations incompatibles | Interfaces respectes par tous | Interchangeabilit |
| **I**SP | Interfaces normes et gnrales | Interfaces sgrgues | Couplage faible |
| **D**IP | Dpendances concrtes hardcodes | Dpendre des abstractions | Flexibilit, testabilit |

---

##  Flux d'une requte (Exercice 3)

```
1. Utilisateur clique sur "Ajouter employ"
                     
2. EmployeController.Create() [GET] 
                     
3. Charge Departements et Postes via Repositories
                     
4. Mappe vers EmployeFormViewModel
                     
5. Retourne la vue Create.cshtml
                     
6. Utilisateur remplisseur le formulaire et soumet
                     
7. EmployeController.Create() [POST] reoit EmployeFormViewModel
                     
8. Valide ModelState (ct client + serveur)
                     
9. Mappe EmployeFormViewModel  Employe (entit)
                     
10. Appelle EmployeService.CreerEmployeAsync(employe)
                     
11. Service valide RG05 (ge  18)
                     
12. Service valide unicit Matricule/Email
    via EmployeRepository (accs BD)
                     
13. Repository ajoute  DbSet + SaveChangesAsync()
                     
14. Service retourne ServiceResult<Employe>
                     
15. Contrleur vrifie Success
                     
16. Retourne RedirectToAction("Index")
                     
17. Index rcupre liste pagine via Service
                     
18. Mappe  EmployeListViewModel
                     
19. Retourne Index.cshtml avec table Bootstrap
```

---

##  Rsum des apprentissages

### Principes SOLID matriss
 SRP : Classes cohsives, une responsabilit  
 OCP : Gnrics, interfaces, extensibilit  
 LSP : Contrats respects, substitutabilit  
 ISP : Interfaces sgrgues, focused  
 DIP : Injection de dpendances, testabilit  

### Architecture maitrise
 Pattern MVC strict  
 Pattern Repository  
 Pattern Service  
 ViewModels ddis  
 Sparation des responsabilits  

### Bonnes pratiques appliques
 Async/await  
 ServiceResult gnrique  
 Validations ct client ET serveur  
 Gestion des transactions  
 Lazy loading Entity Framework  
 Seed data pour dveloppement  
 Bootstrap responsive  
 Pagination ct serveur  

---

**C# moderne, architecture solide, code humanis, maintenable !** 
