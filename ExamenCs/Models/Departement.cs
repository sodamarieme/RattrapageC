using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenCs.Models;

/// <summary>
/// Représente un département de l'entreprise.
/// Respecte le principe SRP (Single Responsibility Principle).
/// </summary>
[Table("departements")]
public class Departement
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Nom du département, entre 3 et 50 caractères.
    /// </summary>
    [Column("nom")]
    [Required(ErrorMessage = "Le nom du département est obligatoire.")]
    [StringLength(50, MinimumLength = 3, 
        ErrorMessage = "Le nom doit contenir entre 3 et 50 caractères.")]
    public string Nom { get; set; } = string.Empty;

    /// <summary>
    /// Code unique du département, entre 3 et 6 caractères.
    /// </summary>
    [Column("code")]
    [Required(ErrorMessage = "Le code est obligatoire.")]
    [StringLength(6, MinimumLength = 3, 
        ErrorMessage = "Le code doit contenir entre 3 et 6 caractères.")]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Budget annuel du département.
    /// </summary>
    [Column("budget")]
    [Required(ErrorMessage = "Le budget est obligatoire.")]
    [Range(0, double.MaxValue, ErrorMessage = "Le budget doit être positif.")]
    public decimal Budget { get; set; }

    /// <summary>
    /// Propriété de navigation : employés du département.
    /// </summary>
    public virtual ICollection<Employe> Employes { get; set; } = new List<Employe>();

    /// <summary>
    /// Propriété de navigation : postes du département.
    /// </summary>
    public virtual ICollection<Poste> Postes { get; set; } = new List<Poste>();
}
