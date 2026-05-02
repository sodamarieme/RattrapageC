using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenCs.Models;

[Table("employes")]
public class Employe
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("matricule")]
    [Required(ErrorMessage = "Le matricule est obligatoire.")]
    [StringLength(20, 
        ErrorMessage = "Le matricule ne doit pas dépasser 20 caractères.")]
    public string Matricule { get; set; } = string.Empty;

    [Column("nom")]
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100, 
        ErrorMessage = "Le nom ne doit pas dépasser 100 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Column("prenom")]
    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(100, 
        ErrorMessage = "Le prénom ne doit pas dépasser 100 caractères.")]
    public string Prenom { get; set; } = string.Empty;

    [Column("email")]
    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
    public string Email { get; set; } = string.Empty;

    [Column("date_naissance")]
    [Required(ErrorMessage = "La date de naissance est obligatoire.")]
    public DateTime DateNaissance { get; set; }

    [Column("genre")]
    [Required(ErrorMessage = "Le genre est obligatoire.")]
    [RegularExpression("^[MF]$", 
        ErrorMessage = "Le genre doit être 'M' ou 'F'.")]
    public string Genre { get; set; } = string.Empty;

    [Column("departement_id")]
    public int DepartementId { get; set; }

    [Column("poste_id")]
    public int PosteId { get; set; }

    [Column("date_embauche")]
    public DateTime DateEmbauche { get; set; }

    public virtual Departement? Departement { get; set; }

    public virtual Poste? Poste { get; set; }

    public virtual ICollection<Contrat> Contrats { get; set; } = new List<Contrat>();

    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();

    public virtual ICollection<Conge> Conges { get; set; } = new List<Conge>();

    public int CalculerAge(DateTime dateReference)
    {
        var age = dateReference.Year - DateNaissance.Year;
        if (DateNaissance.Date > dateReference.AddYears(-age))
            age--;
        return age;
    }

    public int CalculerAncienneteMois(DateTime dateReference)
    {
        var mois = (dateReference.Year - DateEmbauche.Year) * 12 
                   + (dateReference.Month - DateEmbauche.Month);
        return mois;
    }

    public Contrat? ObtenirContratActif(DateTime date)
    {
        return Contrats.FirstOrDefault(c => 
            c.DateDebut <= date && 
            (c.DateFin == null || c.DateFin >= date));
    }

    public decimal? ObtenirSalaireActuel(DateTime date)
    {
        return ObtenirContratActif(date)?.SalaireBase;
    }
}
