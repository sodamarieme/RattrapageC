using ExamenCs.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenCs.Data;

/// <summary>
/// Initialise la base de données avec des données de seed.
/// Crée automatiquement les tables et insère les données de test.
/// </summary>
public class GrhDbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        try
        {
            // Crée la base de données si elle n'existe pas
            await context.Database.EnsureCreatedAsync();

            // Vérifie si les données existent déjà
            if (context.Departements.Any())
            {
                return; // Les données existent déjà
            }

            // ==================== CRÉATION DES DÉPARTEMENTS ====================
            var departements = new List<Departement>
            {
                new()
                {
                    Nom = "Ressources Humaines",
                    Code = "RH001",
                    Budget = 500000m
                },
                new()
                {
                    Nom = "Informatique",
                    Code = "INFO02",
                    Budget = 1000000m
                },
                new()
                {
                    Nom = "Finances",
                    Code = "FIN003",
                    Budget = 700000m
                },
                new()
                {
                    Nom = "Marketing",
                    Code = "MARK04",
                    Budget = 450000m
                }
            };

            await context.Departements.AddRangeAsync(departements);
            await context.SaveChangesAsync();

            // ==================== CRÉATION DES POSTES ====================
            var postes = new List<Poste>
            {
                new()
                {
                    Intitule = "Directeur Général",
                    NiveauHierarchique = 5,
                    SalaireMin = 60000m,
                    SalaireMax = 100000m,
                    DepartementId = departements[0].Id
                },
                new()
                {
                    Intitule = "Responsable RH",
                    NiveauHierarchique = 4,
                    SalaireMin = 40000m,
                    SalaireMax = 60000m,
                    DepartementId = departements[0].Id
                },
                new()
                {
                    Intitule = "Gestionnaire de Paie",
                    NiveauHierarchique = 2,
                    SalaireMin = 25000m,
                    SalaireMax = 35000m,
                    DepartementId = departements[0].Id
                },
                new()
                {
                    Intitule = "Ingénieur Senior",
                    NiveauHierarchique = 4,
                    SalaireMin = 50000m,
                    SalaireMax = 80000m,
                    DepartementId = departements[1].Id
                },
                new()
                {
                    Intitule = "Développeur Full Stack",
                    NiveauHierarchique = 3,
                    SalaireMin = 35000m,
                    SalaireMax = 55000m,
                    DepartementId = departements[1].Id
                },
                new()
                {
                    Intitule = "Analyste Comptable",
                    NiveauHierarchique = 2,
                    SalaireMin = 28000m,
                    SalaireMax = 40000m,
                    DepartementId = departements[2].Id
                },
                new()
                {
                    Intitule = "Chef de Projet Marketing",
                    NiveauHierarchique = 3,
                    SalaireMin = 32000m,
                    SalaireMax = 48000m,
                    DepartementId = departements[3].Id
                }
            };

            await context.Postes.AddRangeAsync(postes);
            await context.SaveChangesAsync();

            // ==================== CRÉATION DES EMPLOYÉS ====================
            var employes = new List<Employe>
            {
                new()
                {
                    Matricule = "EMP202401",
                    Nom = "Dupont",
                    Prenom = "Jean",
                    Email = "jean.dupont@sentech.com",
                    DateNaissance = new DateTime(1975, 5, 15),
                    Genre = "M",
                    DepartementId = departements[0].Id,
                    PosteId = postes[0].Id,
                    DateEmbauche = new DateTime(2020, 1, 15)
                },
                new()
                {
                    Matricule = "EMP202402",
                    Nom = "Martin",
                    Prenom = "Sophie",
                    Email = "sophie.martin@sentech.com",
                    DateNaissance = new DateTime(1982, 8, 22),
                    Genre = "F",
                    DepartementId = departements[0].Id,
                    PosteId = postes[1].Id,
                    DateEmbauche = new DateTime(2019, 6, 1)
                },
                new()
                {
                    Matricule = "EMP202403",
                    Nom = "Bernard",
                    Prenom = "Michel",
                    Email = "michel.bernard@sentech.com",
                    DateNaissance = new DateTime(1988, 3, 10),
                    Genre = "M",
                    DepartementId = departements[0].Id,
                    PosteId = postes[2].Id,
                    DateEmbauche = new DateTime(2021, 9, 15)
                },
                new()
                {
                    Matricule = "EMP202404",
                    Nom = "Lefevre",
                    Prenom = "Caroline",
                    Email = "caroline.lefevre@sentech.com",
                    DateNaissance = new DateTime(1990, 11, 8),
                    Genre = "F",
                    DepartementId = departements[1].Id,
                    PosteId = postes[3].Id,
                    DateEmbauche = new DateTime(2018, 2, 1)
                },
                new()
                {
                    Matricule = "EMP202405",
                    Nom = "Blanc",
                    Prenom = "Olivier",
                    Email = "olivier.blanc@sentech.com",
                    DateNaissance = new DateTime(1995, 7, 20),
                    Genre = "M",
                    DepartementId = departements[1].Id,
                    PosteId = postes[4].Id,
                    DateEmbauche = new DateTime(2022, 3, 15)
                },
                new()
                {
                    Matricule = "EMP202406",
                    Nom = "Rousseau",
                    Prenom = "Anne",
                    Email = "anne.rousseau@sentech.com",
                    DateNaissance = new DateTime(1987, 1, 12),
                    Genre = "F",
                    DepartementId = departements[1].Id,
                    PosteId = postes[4].Id,
                    DateEmbauche = new DateTime(2020, 5, 1)
                },
                new()
                {
                    Matricule = "EMP202407",
                    Nom = "Moreau",
                    Prenom = "Luc",
                    Email = "luc.moreau@sentech.com",
                    DateNaissance = new DateTime(1980, 9, 25),
                    Genre = "M",
                    DepartementId = departements[2].Id,
                    PosteId = postes[5].Id,
                    DateEmbauche = new DateTime(2019, 8, 15)
                },
                new()
                {
                    Matricule = "EMP202408",
                    Nom = "Leclerc",
                    Prenom = "Véronique",
                    Email = "veronique.leclerc@sentech.com",
                    DateNaissance = new DateTime(1992, 4, 3),
                    Genre = "F",
                    DepartementId = departements[3].Id,
                    PosteId = postes[6].Id,
                    DateEmbauche = new DateTime(2021, 1, 10)
                },
                new()
                {
                    Matricule = "EMP202409",
                    Nom = "Lambert",
                    Prenom = "Pierre",
                    Email = "pierre.lambert@sentech.com",
                    DateNaissance = new DateTime(1993, 6, 14),
                    Genre = "M",
                    DepartementId = departements[1].Id,
                    PosteId = postes[4].Id,
                    DateEmbauche = new DateTime(2023, 2, 1)
                },
                new()
                {
                    Matricule = "EMP202410",
                    Nom = "Fabre",
                    Prenom = "Isabelle",
                    Email = "isabelle.fabre@sentech.com",
                    DateNaissance = new DateTime(1986, 12, 28),
                    Genre = "F",
                    DepartementId = departements[2].Id,
                    PosteId = postes[5].Id,
                    DateEmbauche = new DateTime(2020, 11, 15)
                }
            };

            await context.Employes.AddRangeAsync(employes);
            await context.SaveChangesAsync();

            // ==================== CRÉATION DES CONTRATS ====================
            var contrats = new List<Contrat>
            {
                new()
                {
                    TypeContrat = TypeContrat.CDI,
                    DateDebut = new DateTime(2020, 1, 15),
                    DateFin = null,
                    SalaireBase = 75000m,
                    PeriodeEssai = false,
                    EmployeId = employes[0].Id
                },
                new()
                {
                    TypeContrat = TypeContrat.CDI,
                    DateDebut = new DateTime(2019, 6, 1),
                    DateFin = null,
                    SalaireBase = 50000m,
                    PeriodeEssai = false,
                    EmployeId = employes[1].Id
                },
                new()
                {
                    TypeContrat = TypeContrat.CDD,
                    DateDebut = new DateTime(2021, 9, 15),
                    DateFin = new DateTime(2024, 9, 15),
                    SalaireBase = 28000m,
                    PeriodeEssai = false,
                    EmployeId = employes[2].Id
                },
                new()
                {
                    TypeContrat = TypeContrat.CDI,
                    DateDebut = new DateTime(2018, 2, 1),
                    DateFin = null,
                    SalaireBase = 65000m,
                    PeriodeEssai = false,
                    EmployeId = employes[3].Id
                },
                new()
                {
                    TypeContrat = TypeContrat.CDI,
                    DateDebut = new DateTime(2022, 3, 15),
                    DateFin = null,
                    SalaireBase = 40000m,
                    PeriodeEssai = true,
                    EmployeId = employes[4].Id
                },
                new()
                {
                    TypeContrat = TypeContrat.CDI,
                    DateDebut = new DateTime(2020, 5, 1),
                    DateFin = null,
                    SalaireBase = 45000m,
                    PeriodeEssai = false,
                    EmployeId = employes[5].Id
                },
                new()
                {
                    TypeContrat = TypeContrat.CDI,
                    DateDebut = new DateTime(2019, 8, 15),
                    DateFin = null,
                    SalaireBase = 35000m,
                    PeriodeEssai = false,
                    EmployeId = employes[6].Id
                },
                new()
                {
                    TypeContrat = TypeContrat.CDI,
                    DateDebut = new DateTime(2021, 1, 10),
                    DateFin = null,
                    SalaireBase = 38000m,
                    PeriodeEssai = false,
                    EmployeId = employes[7].Id
                },
                new()
                {
                    TypeContrat = TypeContrat.CDI,
                    DateDebut = new DateTime(2023, 2, 1),
                    DateFin = null,
                    SalaireBase = 38000m,
                    PeriodeEssai = true,
                    EmployeId = employes[8].Id
                },
                new()
                {
                    TypeContrat = TypeContrat.CDI,
                    DateDebut = new DateTime(2020, 11, 15),
                    DateFin = null,
                    SalaireBase = 32000m,
                    PeriodeEssai = false,
                    EmployeId = employes[9].Id
                }
            };

            await context.Contrats.AddRangeAsync(contrats);
            await context.SaveChangesAsync();

            // ==================== CRÉATION D'ÉVALUATIONS ====================
            var evaluations = new List<Evaluation>
            {
                new()
                {
                    Periode = "2024-Q1",
                    Note = 18.5m,
                    Commentaire = "Excellente performance, autonome et proactif",
                    DateEvaluation = new DateTime(2024, 3, 31),
                    EmployeId = employes[0].Id
                },
                new()
                {
                    Periode = "2024-Q1",
                    Note = 16.0m,
                    Commentaire = "Bon management des équipes RH",
                    DateEvaluation = new DateTime(2024, 3, 31),
                    EmployeId = employes[1].Id
                },
                new()
                {
                    Periode = "2024-Q1",
                    Note = 15.5m,
                    Commentaire = "Rigueur appréciée dans la gestion de paie",
                    DateEvaluation = new DateTime(2024, 3, 31),
                    EmployeId = employes[3].Id
                },
                new()
                {
                    Periode = "2024-Q2",
                    Note = 17.0m,
                    Commentaire = "Excellente contribution technique",
                    DateEvaluation = new DateTime(2024, 6, 30),
                    EmployeId = employes[3].Id
                }
            };

            await context.Evaluations.AddRangeAsync(evaluations);
            await context.SaveChangesAsync();

            // ==================== CRÉATION DE CONGÉS ====================
            var conges = new List<Conge>
            {
                new()
                {
                    TypeConge = TypeConge.CongesAnnuels,
                    DateDebut = new DateTime(2024, 7, 1),
                    DateFin = new DateTime(2024, 7, 14),
                    Statut = StatutConge.Approuve,
                    Motif = "Vacances d'été",
                    EmployeId = employes[0].Id
                },
                new()
                {
                    TypeConge = TypeConge.CongesAnnuels,
                    DateDebut = new DateTime(2024, 8, 5),
                    DateFin = new DateTime(2024, 8, 9),
                    Statut = StatutConge.EnAttente,
                    Motif = "Congés familiaux",
                    EmployeId = employes[1].Id
                },
                new()
                {
                    TypeConge = TypeConge.CongesMaladie,
                    DateDebut = new DateTime(2024, 4, 15),
                    DateFin = new DateTime(2024, 4, 17),
                    Statut = StatutConge.Approuve,
                    Motif = "Grippe",
                    EmployeId = employes[3].Id
                }
            };

            await context.Conges.AddRangeAsync(conges);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de l'initialisation de la base de données: {ex.Message}");
            throw;
        }
    }
}
