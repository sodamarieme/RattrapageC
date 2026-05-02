using ExamenCs.Data.Repositories;
using ExamenCs.Models;

namespace ExamenCs.Services;

/// <summary>
/// Interface pour le service de gestion des employés.
/// Respecte le principe ISP (Interface Segregation Principle).
/// </summary>
public interface IEmployeService
{
    /// <summary>
    /// Crée un nouvel employé avec validation des règles métier RG05.
    /// </summary>
    Task<ServiceResult<Employe>> CreerEmployeAsync(Employe employe, Contrat? contratInitial = null);

    /// <summary>
    /// Met à jour un employé.
    /// </summary>
    Task<ServiceResult<Employe>> MettreAJourEmployeAsync(Employe employe);

    /// <summary>
    /// Supprime un employé (respecte RG03).
    /// </summary>
    Task<ServiceResult> SupprimerEmployeAsync(int employeId);

    /// <summary>
    /// Récupère un employé avec ses détails.
    /// </summary>
    Task<ServiceResult<Employe>> ObtenirEmployeAsync(int employeId);

    /// <summary>
    /// Ajoute un contrat à un employé (respecte RG01 et RG02).
    /// </summary>
    Task<ServiceResult<Contrat>> AjouterContratAsync(int employeId, Contrat contrat);

    /// <summary>
    /// Transfère un employé vers un autre département (respecte RG07).
    /// </summary>
    Task<ServiceResult> TransfertEmployeAsync(int employeId, int nouveauDepartementId, decimal nouveauSalaire);

    /// <summary>
    /// Ajoute une évaluation (respecte RG06).
    /// </summary>
    Task<ServiceResult<Evaluation>> AjouterEvaluationAsync(int employeId, Evaluation evaluation);

    /// <summary>
    /// Demande un congé (respecte RG04).
    /// </summary>
    Task<ServiceResult<Conge>> DemanderCongeAsync(int employeId, Conge conge);

    /// <summary>
    /// Récupère tous les employés avec pagination.
    /// </summary>
    Task<ServiceResult<(List<Employe>, int)>> ObtenirEmployesAsync(int page = 1, int pageSize = 10);
}

/// <summary>
/// Implémentation du service de gestion des employés.
/// Encapsule tous les règles de gestion métier (RG01 à RG07).
/// Suit le principe SRP (Single Responsibility Principle).
/// </summary>
public class EmployeService : IEmployeService
{
    private readonly IEmployeRepository _employeRepository;
    private readonly IContratRepository _contratRepository;
    private readonly ICongeRepository _congeRepository;
    private readonly IRepository<Evaluation> _evaluationRepository;
    private readonly IRepository<Departement> _departementRepository;
    private readonly IRepository<Poste> _posteRepository;

    public EmployeService(
        IEmployeRepository employeRepository,
        IContratRepository contratRepository,
        ICongeRepository congeRepository,
        IRepository<Evaluation> evaluationRepository,
        IRepository<Departement> departementRepository,
        IRepository<Poste> posteRepository)
    {
        _employeRepository = employeRepository ?? throw new ArgumentNullException(nameof(employeRepository));
        _contratRepository = contratRepository ?? throw new ArgumentNullException(nameof(contratRepository));
        _congeRepository = congeRepository ?? throw new ArgumentNullException(nameof(congeRepository));
        _evaluationRepository = evaluationRepository ?? throw new ArgumentNullException(nameof(evaluationRepository));
        _departementRepository = departementRepository ?? throw new ArgumentNullException(nameof(departementRepository));
        _posteRepository = posteRepository ?? throw new ArgumentNullException(nameof(posteRepository));
    }

    /// <summary>
    /// RG05 : Un employé doit avoir au moins 18 ans à la date d'embauche.
    /// </summary>
    public async Task<ServiceResult<Employe>> CreerEmployeAsync(Employe employe, Contrat? contratInitial = null)
    {
        try
        {
            // Validation basique
            if (employe == null)
                return ServiceResult<Employe>.ErrorResult("L'employé ne peut pas être null.");

            // RG05 : Vérifier l'âge minimum
            var age = employe.CalculerAge(employe.DateEmbauche);
            if (age < 18)
                return ServiceResult<Employe>.ErrorResult(
                    $"RG05 : L'employé doit avoir au moins 18 ans. Âge actuel : {age} ans.");

            // Vérifier l'unicité du matricule
            var existingMatricule = await _employeRepository.GetByMatriculeAsync(employe.Matricule);
            if (existingMatricule != null)
                return ServiceResult<Employe>.ErrorResult("RG : Ce matricule existe déjà.");

            // Vérifier l'unicité de l'email
            var existingEmail = await _employeRepository.GetByEmailAsync(employe.Email);
            if (existingEmail != null)
                return ServiceResult<Employe>.ErrorResult("RG : Cet email existe déjà.");

            // Vérifier que le département et le poste existent
            var departement = await _departementRepository.GetByIdAsync(employe.DepartementId);
            if (departement == null)
                return ServiceResult<Employe>.ErrorResult("Le département spécifié n'existe pas.");

            var poste = await _posteRepository.GetByIdAsync(employe.PosteId);
            if (poste == null)
                return ServiceResult<Employe>.ErrorResult("Le poste spécifié n'existe pas.");

            employe = await _employeRepository.AddAsync(employe);

            // Si un contrat initial est fourni, l'ajouter
            if (contratInitial != null)
            {
                contratInitial.EmployeId = employe.Id;
                var contratResult = await AjouterContratAsync(employe.Id, contratInitial);
                if (!contratResult.Success)
                    return ServiceResult<Employe>.ErrorResult(contratResult.Message);
            }

            await _employeRepository.SaveChangesAsync();

            return ServiceResult<Employe>.SuccessResult(employe, 
                "Employé créé avec succès.");
        }
        catch (Exception ex)
        {
            return ServiceResult<Employe>.ExceptionResult(ex);
        }
    }

    public async Task<ServiceResult<Employe>> MettreAJourEmployeAsync(Employe employe)
    {
        try
        {
            if (employe == null)
                return ServiceResult<Employe>.ErrorResult("L'employé ne peut pas être null.");

            _employeRepository.Update(employe);
            await _employeRepository.SaveChangesAsync();

            return ServiceResult<Employe>.SuccessResult(employe, 
                "Employé mis à jour avec succès.");
        }
        catch (Exception ex)
        {
            return ServiceResult<Employe>.ExceptionResult(ex);
        }
    }

    /// <summary>
    /// RG03 : Un employé ne peut être supprimé s'il a un contrat CDI actif 
    /// ou des congés en attente.
    /// </summary>
    public async Task<ServiceResult> SupprimerEmployeAsync(int employeId)
    {
        try
        {
            var employe = await _employeRepository.GetByIdAsync(employeId);
            if (employe == null)
                return ServiceResult.ErrorResult("L'employé n'existe pas.");

            // RG03 : Vérifier les contrats CDI actifs
            var today = DateTime.Now;
            var contratsCdi = (await _contratRepository.GetContratsByEmployeAsync(employeId))
                .Where(c => c.TypeContrat == TypeContrat.CDI && c.EstActif(today))
                .ToList();

            if (contratsCdi.Any())
                return ServiceResult.ErrorResult(
                    "RG03 : Un employé avec un contrat CDI actif ne peut pas être supprimé.");

            // RG03 : Vérifier les congés en attente
            var congesEnAttente = await _congeRepository.GetCongesEnAttenteAsync(employeId);
            if (congesEnAttente.Any())
                return ServiceResult.ErrorResult(
                    "RG03 : Un employé avec des congés en attente ne peut pas être supprimé.");

            _employeRepository.Delete(employe);
            await _employeRepository.SaveChangesAsync();

            return ServiceResult.SuccessResult("Employé supprimé avec succès.");
        }
        catch (Exception ex)
        {
            return ServiceResult.ExceptionResult(ex);
        }
    }

    public async Task<ServiceResult<Employe>> ObtenirEmployeAsync(int employeId)
    {
        try
        {
            var employe = await _employeRepository.GetWithDetailsAsync(employeId);
            if (employe == null)
                return ServiceResult<Employe>.ErrorResult("L'employé n'existe pas.");

            return ServiceResult<Employe>.SuccessResult(employe);
        }
        catch (Exception ex)
        {
            return ServiceResult<Employe>.ExceptionResult(ex);
        }
    }

    /// <summary>
    /// RG01 : Un employé ne peut avoir qu'un seul contrat actif simultanément.
    /// RG02 : Le salaire du contrat doit être compris entre SalaireMin et SalaireMax du poste.
    /// </summary>
    public async Task<ServiceResult<Contrat>> AjouterContratAsync(int employeId, Contrat contrat)
    {
        try
        {
            var employe = await _employeRepository.GetByIdAsync(employeId);
            if (employe == null)
                return ServiceResult<Contrat>.ErrorResult("L'employé n'existe pas.");

            var poste = await _posteRepository.GetByIdAsync(employe.PosteId);
            if (poste == null)
                return ServiceResult<Contrat>.ErrorResult("Le poste de l'employé n'existe pas.");

            // RG01 : Vérifier qu'il n'y a pas déjà un contrat actif
            var today = DateTime.Now;
            var contratActif = await _contratRepository.GetContratActifAsync(employeId, today);
            if (contratActif != null && contrat.DateDebut < (contratActif.DateFin ?? today.AddYears(100)))
            {
                return ServiceResult<Contrat>.ErrorResult(
                    "RG01 : L'employé a déjà un contrat actif. Veuillez le clôturer d'abord.");
            }

            // RG02 : Vérifier que le salaire est dans la plage autorisée
            if (contrat.SalaireBase < poste.SalaireMin || contrat.SalaireBase > poste.SalaireMax)
            {
                return ServiceResult<Contrat>.ErrorResult(
                    $"RG02 : Le salaire doit être entre {poste.SalaireMin:C} et {poste.SalaireMax:C}. " +
                    $"Salaire demandé : {contrat.SalaireBase:C}");
            }

            // Vérifier DateFin pour CDI
            if (contrat.TypeContrat == TypeContrat.CDI && contrat.DateFin.HasValue)
            {
                return ServiceResult<Contrat>.ErrorResult(
                    "Un contrat CDI ne doit pas avoir de date de fin.");
            }

            // Vérifier DateFin pour non-CDI
            if (contrat.TypeContrat != TypeContrat.CDI && !contrat.DateFin.HasValue)
            {
                return ServiceResult<Contrat>.ErrorResult(
                    $"Un contrat {contrat.TypeContrat} doit avoir une date de fin.");
            }

            contrat.EmployeId = employeId;
            contrat = await _contratRepository.AddAsync(contrat);
            await _contratRepository.SaveChangesAsync();

            return ServiceResult<Contrat>.SuccessResult(contrat, 
                "Contrat ajouté avec succès.");
        }
        catch (Exception ex)
        {
            return ServiceResult<Contrat>.ExceptionResult(ex);
        }
    }

    /// <summary>
    /// RG07 : Le budget du département ne peut être dépassé 
    /// (somme des salaires de base des employés actifs).
    /// </summary>
    public async Task<ServiceResult> TransfertEmployeAsync(int employeId, int nouveauDepartementId, decimal nouveauSalaire)
    {
await using var transaction = await _contratRepository.BeginTransactionAsync();
        try
        {
            var employe = await _employeRepository.GetWithDetailsAsync(employeId);
            if (employe == null)
                return ServiceResult.ErrorResult("L'employé n'existe pas.");

            var nouveauDepartement = await _departementRepository.GetByIdAsync(nouveauDepartementId);
            if (nouveauDepartement == null)
                return ServiceResult.ErrorResult("Le nouveau département n'existe pas.");

            var today = DateTime.Now;

            // Clôturer l'ancien contrat
            var ancienContrat = employe.ObtenirContratActif(today);
            if (ancienContrat != null)
            {
                ancienContrat.DateFin = today.AddDays(-1);
                _contratRepository.Update(ancienContrat);
            }

            // RG07 : Vérifier le budget du nouveau département
            var employesDepartement = (await _employeRepository.GetByDepartementAsync(nouveauDepartementId))
                .Where(e => e.Id != employeId)
                .ToList();

            var salaireTotal = employesDepartement.Sum(e => e.ObtenirSalaireActuel(today) ?? 0) + nouveauSalaire;

            if (salaireTotal > nouveauDepartement.Budget)
            {
                await transaction.DisposeAsync();
                return ServiceResult.ErrorResult(
                    $"RG07 : Le budget du département ({nouveauDepartement.Budget:C}) serait dépassé. " +
                    $"Salaire total : {salaireTotal:C}");
            }

            // Créer le nouveau contrat
            var nouveauContrat = new Contrat
            {
                EmployeId = employeId,
                TypeContrat = ancienContrat?.TypeContrat ?? TypeContrat.CDI,
                DateDebut = today,
                DateFin = ancienContrat?.DateFin,
                SalaireBase = nouveauSalaire,
                PeriodeEssai = false
            };

            // Mettre à jour l'employé
            employe.DepartementId = nouveauDepartementId;
            _employeRepository.Update(employe);

            // Ajouter le nouveau contrat
            var contratResult = await AjouterContratAsync(employeId, nouveauContrat);
            if (!contratResult.Success)
            {
                await transaction.DisposeAsync();
                return ServiceResult.ErrorResult(contratResult.Message);
            }

            await _contratRepository.SaveChangesAsync();
            await transaction.DisposeAsync();

            return ServiceResult.SuccessResult("Transfert effectué avec succès.");
        }
        catch (Exception ex)
        {
            await transaction.DisposeAsync();
            return ServiceResult.ExceptionResult(ex);
        }
    }

    /// <summary>
    /// RG06 : Une évaluation ne peut être saisie que pour un employé 
    /// ayant au moins 6 mois d'ancienneté.
    /// </summary>
    public async Task<ServiceResult<Evaluation>> AjouterEvaluationAsync(int employeId, Evaluation evaluation)
    {
        try
        {
            var employe = await _employeRepository.GetByIdAsync(employeId);
            if (employe == null)
                return ServiceResult<Evaluation>.ErrorResult("L'employé n'existe pas.");

            // RG06 : Vérifier l'ancienneté (6 mois minimum)
            var ancienneteMois = employe.CalculerAncienneteMois(evaluation.DateEvaluation);
            if (ancienneteMois < 6)
            {
                return ServiceResult<Evaluation>.ErrorResult(
                    $"RG06 : L'employé doit avoir au moins 6 mois d'ancienneté. " +
                    $"Ancienneté actuelle : {ancienneteMois} mois.");
            }

            evaluation.EmployeId = employeId;
            evaluation = await _evaluationRepository.AddAsync(evaluation);
            await _evaluationRepository.SaveChangesAsync();

            return ServiceResult<Evaluation>.SuccessResult(evaluation, 
                "Évaluation ajoutée avec succès.");
        }
        catch (Exception ex)
        {
            return ServiceResult<Evaluation>.ExceptionResult(ex);
        }
    }

    /// <summary>
    /// RG04 : La durée totale des congés annuels ne peut dépasser 30 jours 
    /// calendaires par an.
    /// </summary>
    public async Task<ServiceResult<Conge>> DemanderCongeAsync(int employeId, Conge conge)
    {
        try
        {
            var employe = await _employeRepository.GetByIdAsync(employeId);
            if (employe == null)
                return ServiceResult<Conge>.ErrorResult("L'employé n'existe pas.");

            if (conge.DateFin <= conge.DateDebut)
            {
                return ServiceResult<Conge>.ErrorResult("La date de fin doit être après la date de début.");
            }

            // RG04 : Vérifier la limite de 30 jours pour les congés annuels
            if (conge.TypeConge == TypeConge.CongesAnnuels)
            {
                var annee = conge.DateDebut.Year;
                var congesAnnees = await _congeRepository.GetCongesAnnuelAsync(employeId, annee);
                var dureeExistante = congesAnnees.Sum(c => c.CalculerDureeJours());
                var dureeDemandee = conge.CalculerDureeJours();

                if (dureeExistante + dureeDemandee > 30)
                {
                    return ServiceResult<Conge>.ErrorResult(
                        $"RG04 : La durée totale des congés annuels ne peut pas dépasser 30 jours. " +
                        $"Jours utilisés : {dureeExistante}, demandé : {dureeDemandee}.");
                }
            }

            // Vérifier les chevauchements avec d'autres congés approuvés
            var chevauchement = await _congeRepository.HasChevauchementAsync(
                employeId, conge.DateDebut, conge.DateFin);
            if (chevauchement)
            {
                return ServiceResult<Conge>.ErrorResult(
                    "Un congé chevauchant cette période existe déjà.");
            }

            conge.EmployeId = employeId;
            conge.Statut = StatutConge.EnAttente;
            conge = await _congeRepository.AddAsync(conge);
            await _congeRepository.SaveChangesAsync();

            return ServiceResult<Conge>.SuccessResult(conge, 
                "Demande de congé créée en attente d'approbation.");
        }
        catch (Exception ex)
        {
            return ServiceResult<Conge>.ExceptionResult(ex);
        }
    }

    public async Task<ServiceResult<(List<Employe>, int)>> ObtenirEmployesAsync(int page = 1, int pageSize = 10)
    {
        try
        {
            var employes = (await _employeRepository.GetAllAsync()).ToList();
            var total = employes.Count;
            var result = employes
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return ServiceResult<(List<Employe>, int)>.SuccessResult((result, total));
        }
        catch (Exception ex)
        {
            return ServiceResult<(List<Employe>, int)>.ExceptionResult(ex);
        }
    }
}
