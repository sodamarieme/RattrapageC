using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenCs.Models;

/// <summary>
/// Représente un poste au sein d'un département.
/// Respecte le principe SRP et abstraction.
/// </summary>
[Table("postes")]
public class Poste
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("intitule")]
    [Required(ErrorMessage = "L'intitulé du poste est obligatoire.")]
    [StringLength(100, 
        ErrorMessage = "L'intitulé ne doit pas dépasser 100 caractères.")]
    public string Intitule { get; set; } = string.Empty;

    /// <summary>
    /// Niveau hiérarchique : 1 (junior) à 5 (directeur).
    /// </summary>
    [Column("niveau_hierarchique")]
    [Required(ErrorMessage = "Le niveau hiérarchique est obligatoire.")]
    [Range(1, 5, 
        ErrorMessage = "Le niveau hiérarchique doit être entre 1 et 5.")]
    public int NiveauHierarchique { get; set; }

    /// <summary>
    /// Salaire minimum pour ce poste.
    /// </summary>
    [Column("salaire_min")]
    [Required(ErrorMessage = "Le salaire minimum est obligatoire.")]
    [Range(0, double.MaxValue, ErrorMessage = "Le salaire doit être positif.")]
    public decimal SalaireMin { get; set; }

    /// <summary>
    /// Salaire maximum pour ce poste.
    /// Doit être supérieur à SalaireMin.
    /// </summary>
    [Column("salaire_max")]
    [Required(ErrorMessage = "Le salaire maximum est obligatoire.")]
    [Range(0, double.MaxValue, ErrorMessage = "Le salaire doit être positif.")]
    public decimal SalaireMax { get; set; }

    /// <summary>
    /// Identifiant du département auquel appartient ce poste.
    /// </summary>
    [Column("departement_id")]
    public int DepartementId { get; set; }

    /// <summary>
    /// Propriété de navigation vers le département.
    /// </summary>
    public virtual Departement? Departement { get; set; }

    /// <summary>
    /// Propriété de navigation : employés occupant ce poste.
    /// </summary>
    public virtual ICollection<Employe> Employes { get; set; } = new List<Employe>();

    /// <summary>
    /// Valide que SalaireMin < SalaireMax.
    /// </summary>
    public bool IsValid()
    {
        return SalaireMin < SalaireMax;
    }
}
