namespace ExamenCs.Models;

/// <summary>
/// Énumération des types de congés disponibles.
/// </summary>
public enum TypeConge
{
    /// <summary>Congés payés annuels</summary>
    CongesAnnuels = 1,

    /// <summary>Congé maladie</summary>
    CongesMaladie = 2,

    /// <summary>Congé parental</summary>
    CongesParental = 3,

    /// <summary>Congé sans solde</summary>
    CongesSansSolde = 4,

    /// <summary>Congé sabbatique</summary>
    CongesSabbatique = 5
}

/// <summary>
/// Énumération des statuts possibles d'une demande de congé.
/// </summary>
public enum StatutConge
{
    /// <summary>Demande en attente d'approbation</summary>
    EnAttente = 1,

    /// <summary>Congé approuvé et confirmé</summary>
    Approuve = 2,

    /// <summary>Demande rejetée</summary>
    Rejete = 3,

    /// <summary>Congé en cours</summary>
    EnCours = 4,

    /// <summary>Congé terminé</summary>
    Termine = 5,

    /// <summary>Congé annulé</summary>
    Annule = 6
}
