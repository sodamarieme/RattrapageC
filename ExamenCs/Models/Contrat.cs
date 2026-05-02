using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenCs.Models;

/// <summary>
/// Représente un contrat de travail d'un employé.
/// Respecte les règles métier RG01 et RG02.
/// </summary>
[Table("contrats")]
public class Contrat
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("type_contrat")]
    [Required(ErrorMessage = "Le type de contrat est obligatoire.")]
    public TypeContrat TypeContrat { get; set; }

    [Column("date_debut")]
    [Required(ErrorMessage = "La date de début est obligatoire.")]
    public DateTime DateDebut { get; set; }

    /// <summary>
    /// Date de fin du contrat. Nullable pour les CDI.
    /// RG01 : Un contrat CDI n'a pas de date de fin.
    /// </summary>
    [Column("date_fin")]
    public DateTime? DateFin { get; set; }

    /// <summary>
    /// Salaire de base du contrat.
    /// RG02 : Doit être entre SalaireMin et SalaireMax du poste.
    /// </summary>
    [Column("salaire_base")]
    [Required(ErrorMessage = "Le salaire de base est obligatoire.")]
    [Range(0, double.MaxValue, ErrorMessage = "Le salaire doit être positif.")]
    public decimal SalaireBase { get; set; }

    /// <summary>
    /// Indique si le contrat est en période d'essai.
    /// </summary>
    [Column("periode_essai")]
    public bool PeriodeEssai { get; set; }

    /// <summary>
    /// Identifiant de l'employé.
    /// </summary>
    [Column("employe_id")]
    public int EmployeId { get; set; }

    /// <summary>
    /// Propriété de navigation vers l'employé.
    /// </summary>
    public virtual Employe? Employe { get; set; }

    /// <summary>
    /// Détermine si le contrat est actif à une date donnée.
    /// </summary>
    public bool EstActif(DateTime date)
    {
        return DateDebut <= date && (DateFin == null || DateFin >= date);
    }

    /// <summary>
    /// Détermine si le contrat est expiré.
    /// </summary>
    public bool EstExpire(DateTime date)
    {
        return DateFin.HasValue && DateFin < date;
    }

    /// <summary>
    /// Obtient la durée du contrat en jours.
    /// </summary>
    public int ObtenirlaDureeEnJours()
    {
        var dateFinEffective = DateFin ?? DateTime.Now;
        return (dateFinEffective.Date - DateDebut.Date).Days;
    }
}
