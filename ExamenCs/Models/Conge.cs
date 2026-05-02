using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenCs.Models;

/// <summary>
/// Représente une demande de congé d'un employé.
/// Respecte la règle métier RG04 : 30 jours max par an.
/// </summary>
[Table("conges")]
public class Conge
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("type_conge")]
    [Required(ErrorMessage = "Le type de congé est obligatoire.")]
    public TypeConge TypeConge { get; set; }

    /// <summary>
    /// Date de début du congé.
    /// </summary>
    [Column("date_debut")]
    [Required(ErrorMessage = "La date de début est obligatoire.")]
    public DateTime DateDebut { get; set; }

    /// <summary>
    /// Date de fin du congé.
    /// RG04 : DateFin > DateDebut obligatoirement.
    /// </summary>
    [Column("date_fin")]
    [Required(ErrorMessage = "La date de fin est obligatoire.")]
    public DateTime DateFin { get; set; }

    /// <summary>
    /// Statut de la demande de congé.
    /// </summary>
    [Column("statut")]
    [Required(ErrorMessage = "Le statut est obligatoire.")]
    public StatutConge Statut { get; set; }

    /// <summary>
    /// Motif du congé (optionnel).
    /// </summary>
    [Column("motif")]
    [StringLength(500, 
        ErrorMessage = "Le motif ne doit pas dépasser 500 caractères.")]
    public string? Motif { get; set; }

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
    /// Calcule la durée du congé en jours calendaires.
    /// </summary>
    public int CalculerDureeJours()
    {
        return (DateFin.Date - DateDebut.Date).Days + 1; // +1 pour inclure le jour de début
    }

    /// <summary>
    /// Détermine si le congé est en attente d'approbation.
    /// </summary>
    public bool EstEnAttente()
    {
        return Statut == StatutConge.EnAttente;
    }

    /// <summary>
    /// Détermine si le congé est actif.
    /// </summary>
    public bool EstActif(DateTime date)
    {
        return DateDebut <= date && DateFin >= date && 
               (Statut == StatutConge.Approuve || Statut == StatutConge.EnCours);
    }

    /// <summary>
    /// Détermine si le congé chevauche une période donnée.
    /// </summary>
    public bool ChevaucheAvec(DateTime debut, DateTime fin)
    {
        return DateDebut <= fin && DateFin >= debut;
    }
}
