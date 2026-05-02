using ExamenCs.Models;
using System.ComponentModel.DataAnnotations;

namespace ExamenCs.ViewModels;

/// <summary>
/// ViewModel pour la liste des employés avec pagination.
/// Respecte le principe SRP : ne contient que les données nécessaires à la vue.
/// </summary>
public class EmployeListViewModel
{
    public List<EmployeDetailViewModel> Employes { get; set; } = new();
    
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    
    public string SearchTerm { get; set; } = string.Empty;
    public string SortBy { get; set; } = "nom";
}

/// <summary>
/// ViewModel détaillé pour l'affichage d'un employé.
/// </summary>
public class EmployeDetailViewModel
{
    public int Id { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateNaissance { get; set; }
    public int Age { get; set; }
    public string Genre { get; set; } = string.Empty;
    public string DepartementNom { get; set; } = string.Empty;
    public string PosteIntitule { get; set; } = string.Empty;
    public DateTime DateEmbauche { get; set; }
    public int AncienneteMois { get; set; }
    
    // Contrat actif
    public int? ContratId { get; set; }
    public TypeContrat? TypeContratActif { get; set; }
    public decimal? SalaireActuel { get; set; }
    public string StatutBadge { get; set; } = "Pas de contrat";
    public string StatutBadgeColor { get; set; } = "danger"; // danger, success, warning, info

    /// <summary>
    /// Mappe une entité Employe en ViewModel.
    /// </summary>
    public static EmployeDetailViewModel FromEntity(Employe employe)
    {
        var today = DateTime.Now;
        var contratActif = employe.ObtenirContratActif(today);
        
        var viewModel = new EmployeDetailViewModel
        {
            Id = employe.Id,
            Matricule = employe.Matricule,
            NomComplet = $"{employe.Prenom} {employe.Nom}",
            Email = employe.Email,
            DateNaissance = employe.DateNaissance,
            Age = employe.CalculerAge(today),
            Genre = employe.Genre,
            DepartementNom = employe.Departement?.Nom ?? "N/A",
            PosteIntitule = employe.Poste?.Intitule ?? "N/A",
            DateEmbauche = employe.DateEmbauche,
            AncienneteMois = employe.CalculerAncienneteMois(today)
        };

        // Remplir les infos de contrat
        if (contratActif != null)
        {
            viewModel.ContratId = contratActif.Id;
            viewModel.TypeContratActif = contratActif.TypeContrat;
            viewModel.SalaireActuel = contratActif.SalaireBase;
            
            // Déterminer le badge
            viewModel.StatutBadge = contratActif.TypeContrat.ToString();
            viewModel.StatutBadgeColor = contratActif.TypeContrat switch
            {
                TypeContrat.CDI => "success",
                TypeContrat.CDD => "warning",
                TypeContrat.Stage => "info",
                TypeContrat.Apprentissage => "info",
                _ => "secondary"
            };
        }
        else
        {
            viewModel.StatutBadge = "Pas de contrat";
            viewModel.StatutBadgeColor = "danger";
        }

        return viewModel;
    }
}

/// <summary>
/// ViewModel pour créer ou éditer un employé.
/// Utilise les annotations de validation côté client.
/// </summary>
public class EmployeFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Le matricule est obligatoire.")]
    [StringLength(20, MinimumLength = 5, 
        ErrorMessage = "Le matricule doit contenir entre 5 et 20 caractères.")]
    public string Matricule { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100, MinimumLength = 2, 
        ErrorMessage = "Le nom doit contenir entre 2 et 100 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(100, MinimumLength = 2, 
        ErrorMessage = "Le prénom doit contenir entre 2 et 100 caractères.")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date de naissance est obligatoire.")]
    [DataType(DataType.Date)]
    public DateTime DateNaissance { get; set; }

    [Required(ErrorMessage = "Le genre est obligatoire.")]
    [RegularExpression("^[MF]$", ErrorMessage = "Sélectionnez M ou F.")]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le département est obligatoire.")]
    public int DepartementId { get; set; }

    [Required(ErrorMessage = "Le poste est obligatoire.")]
    public int PosteId { get; set; }

    [Required(ErrorMessage = "La date d'embauche est obligatoire.")]
    [DataType(DataType.Date)]
    public DateTime DateEmbauche { get; set; }

    public List<DepartementSelectItem> Departements { get; set; } = new();
    public List<PosteSelectItem> Postes { get; set; } = new();

    /// <summary>
    /// Crée une entité Employe à partir du ViewModel.
    /// </summary>
    public Employe ToEntity()
    {
        return new Employe
        {
            Id = Id ?? 0,
            Matricule = Matricule,
            Nom = Nom,
            Prenom = Prenom,
            Email = Email,
            DateNaissance = DateNaissance,
            Genre = Genre,
            DepartementId = DepartementId,
            PosteId = PosteId,
            DateEmbauche = DateEmbauche
        };
    }

    /// <summary>
    /// Remplit le ViewModel à partir d'une entité.
    /// </summary>
    public static EmployeFormViewModel FromEntity(Employe employe)
    {
        return new EmployeFormViewModel
        {
            Id = employe.Id,
            Matricule = employe.Matricule,
            Nom = employe.Nom,
            Prenom = employe.Prenom,
            Email = employe.Email,
            DateNaissance = employe.DateNaissance,
            Genre = employe.Genre,
            DepartementId = employe.DepartementId,
            PosteId = employe.PosteId,
            DateEmbauche = employe.DateEmbauche
        };
    }
}

/// <summary>
/// Item pour les listes déroulantes de sélection de département.
/// </summary>
public class DepartementSelectItem
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    
    public static DepartementSelectItem FromEntity(Departement dept)
    {
        return new DepartementSelectItem { Id = dept.Id, Nom = dept.Nom };
    }
}

/// <summary>
/// Item pour les listes déroulantes de sélection de poste.
/// </summary>
public class PosteSelectItem
{
    public int Id { get; set; }
    public string Intitule { get; set; } = string.Empty;
    public int DepartementId { get; set; }
    
    public static PosteSelectItem FromEntity(Poste poste)
    {
        return new PosteSelectItem 
        { 
            Id = poste.Id, 
            Intitule = poste.Intitule,
            DepartementId = poste.DepartementId
        };
    }
}

/// <summary>
/// ViewModel pour la création/édition de contrat.
/// </summary>
public class ContratFormViewModel
{
    public int EmployeId { get; set; }
    public string EmployeNom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le type de contrat est obligatoire.")]
    public TypeContrat TypeContrat { get; set; }

    [Required(ErrorMessage = "La date de début est obligatoire.")]
    [DataType(DataType.Date)]
    public DateTime DateDebut { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DateFin { get; set; }

    [Required(ErrorMessage = "Le salaire de base est obligatoire.")]
    [Range(0, double.MaxValue, ErrorMessage = "Le salaire doit être positif.")]
    public decimal SalaireBase { get; set; }

    public bool PeriodeEssai { get; set; }

    public string SalaireMinMessage { get; set; } = string.Empty;
    public string SalaireMaxMessage { get; set; } = string.Empty;

    /// <summary>
    /// Crée un contrat à partir du ViewModel.
    /// </summary>
    public Contrat ToEntity()
    {
        return new Contrat
        {
            EmployeId = EmployeId,
            TypeContrat = TypeContrat,
            DateDebut = DateDebut,
            DateFin = DateFin,
            SalaireBase = SalaireBase,
            PeriodeEssai = PeriodeEssai
        };
    }
}
