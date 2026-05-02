using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenCs.Models;

/// <summary>
/// Représente une évaluation de performance d'un employé.
/// Respecte la règle métier RG06 : 6 mois minimum d'ancienneté.
/// </summary>
[Table("evaluations")]
public class Evaluation
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Période d'évaluation (ex: "2024-Q1", "2024-S1").
    /// </summary>
    [Column("periode")]
    [Required(ErrorMessage = "La période est obligatoire.")]
    [StringLength(20, 
        ErrorMessage = "La période ne doit pas dépasser 20 caractères.")]
    public string Periode { get; set; } = string.Empty;

    /// <summary>
    /// Note d'évaluation, entre 0 et 20.
    /// </summary>
    [Column("note")]
    [Required(ErrorMessage = "La note est obligatoire.")]
    [Range(0, 20, 
        ErrorMessage = "La note doit être entre 0 et 20.")]
    public decimal Note { get; set; }

    /// <summary>
    /// Commentaires du manager ou RH.
    /// </summary>
    [Column("commentaire")]
    [StringLength(1000, 
        ErrorMessage = "Le commentaire ne doit pas dépasser 1000 caractères.")]
    public string? Commentaire { get; set; }

    /// <summary>
    /// Date de l'évaluation.
    /// </summary>
    [Column("date_evaluation")]
    [Required(ErrorMessage = "La date d'évaluation est obligatoire.")]
    public DateTime DateEvaluation { get; set; }

    /// <summary>
    /// Identifiant de l'employé évalué.
    /// </summary>
    [Column("employe_id")]
    public int EmployeId { get; set; }

    /// <summary>
    /// Propriété de navigation vers l'employé.
    /// </summary>
    public virtual Employe? Employe { get; set; }

    /// <summary>
    /// Détermine la qualité de l'évaluation.
    /// </summary>
    public string ObtenirQualite()
    {
        return Note switch
        {
            >= 18 => "Excellent",
            >= 15 => "Très bon",
            >= 12 => "Bon",
            >= 10 => "Satisfaisant",
            _ => "À améliorer"
        };
    }
}
