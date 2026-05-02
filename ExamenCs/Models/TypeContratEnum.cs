namespace ExamenCs.Models;

/// <summary>
/// Énumération des types de contrat disponibles.
/// </summary>
public enum TypeContrat
{
    /// <summary>Contrat à Durée Indéterminée</summary>
    CDI = 1,

    /// <summary>Contrat à Durée Déterminée</summary>
    CDD = 2,

    /// <summary>Contrat de stage</summary>
    Stage = 3,

    /// <summary>Contrat d'apprentissage</summary>
    Apprentissage = 4
}
