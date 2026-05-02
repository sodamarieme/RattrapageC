using ExamenCs.Data.Repositories;
using ExamenCs.Models;
using ExamenCs.Services;
using ExamenCs.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ExamenCs.Controllers;

/// <summary>
/// Contrôleur pour la gestion des employés.
/// Respecte le pattern MVC : logique métier dans services, présentation dans vues.
/// Suit le principe SRP (Single Responsibility Principle).
/// </summary>
public class EmployeController : Controller
{
    private readonly IEmployeService _employeService;
    private readonly IRepository<Departement> _departementRepository;
    private readonly IRepository<Poste> _posteRepository;
    private readonly IContratRepository _contratRepository;

    public EmployeController(
        IEmployeService employeService,
        IRepository<Departement> departementRepository,
        IRepository<Poste> posteRepository,
        IContratRepository contratRepository)
    {
        _employeService = employeService ?? throw new ArgumentNullException(nameof(employeService));
        _departementRepository = departementRepository ?? throw new ArgumentNullException(nameof(departementRepository));
        _posteRepository = posteRepository ?? throw new ArgumentNullException(nameof(posteRepository));
        _contratRepository = contratRepository ?? throw new ArgumentNullException(nameof(contratRepository));
    }

    /// <summary>
    /// Affiche la liste des employés avec pagination et filtres.
    /// Bootstrap 4 responsive.
    /// </summary>
    public async Task<IActionResult> Index(int page = 1)
    {
        const int pageSize = 10;
        
        var result = await _employeService.ObtenirEmployesAsync(page, pageSize);
        
        if (!result.Success)
        {
            TempData["Error"] = result.Message;
            return RedirectToAction("Index", "Home");
        }

// Pour les tuples de valeur, on accède directement
        var employes = result.Data.Item1;
        var total = result.Data.Item2;
        
        var listViewModel = new EmployeListViewModel
        {
            Employes = employes.Select(EmployeDetailViewModel.FromEntity).ToList(),
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)pageSize)
        };

        return View(listViewModel);
    }

    /// <summary>
    /// Affiche les détails d'un employé.
    /// </summary>
    public async Task<IActionResult> Details(int id)
    {
        var result = await _employeService.ObtenirEmployeAsync(id);
        
        if (!result.Success || result.Data == null)
        {
            TempData["Error"] = "Employé non trouvé.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = EmployeDetailViewModel.FromEntity(result.Data);
        return View(viewModel);
    }

    /// <summary>
    /// Affiche le formulaire de création d'employé (GET).
    /// </summary>
    public async Task<IActionResult> Create()
    {
        var departements = await _departementRepository.GetAllAsync();
        var postes = await _posteRepository.GetAllAsync();

        var viewModel = new EmployeFormViewModel
        {
            Departements = departements
                .Select(DepartementSelectItem.FromEntity)
                .ToList(),
            Postes = postes
                .Select(PosteSelectItem.FromEntity)
                .ToList(),
            DateEmbauche = DateTime.Now
        };

        return View(viewModel);
    }

    /// <summary>
    /// Crée un nouvel employé (POST).
    /// Respecte les règles métier RG05.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            // Remplir les listes de sélection
            var departements = await _departementRepository.GetAllAsync();
            var postes = await _posteRepository.GetAllAsync();
            
            viewModel.Departements = departements
                .Select(DepartementSelectItem.FromEntity)
                .ToList();
            viewModel.Postes = postes
                .Select(PosteSelectItem.FromEntity)
                .ToList();

            return View(viewModel);
        }

        var employe = viewModel.ToEntity();
        var result = await _employeService.CreerEmployeAsync(employe);

        if (result.Success)
        {
            TempData["Success"] = "Employé créé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = result.Message;
        
        // Remplir les listes et revenir au formulaire
        var departements2 = await _departementRepository.GetAllAsync();
        var postes2 = await _posteRepository.GetAllAsync();
        
        viewModel.Departements = departements2
            .Select(DepartementSelectItem.FromEntity)
            .ToList();
        viewModel.Postes = postes2
            .Select(PosteSelectItem.FromEntity)
            .ToList();

        return View(viewModel);
    }

    /// <summary>
    /// Affiche le formulaire d'édition d'employé (GET).
    /// </summary>
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _employeService.ObtenirEmployeAsync(id);
        
        if (!result.Success || result.Data == null)
        {
            TempData["Error"] = "Employé non trouvé.";
            return RedirectToAction(nameof(Index));
        }

        var employe = result.Data;
        var departements = await _departementRepository.GetAllAsync();
        var postes = await _posteRepository.GetAllAsync();

        var viewModel = EmployeFormViewModel.FromEntity(employe);
        viewModel.Departements = departements
            .Select(DepartementSelectItem.FromEntity)
            .ToList();
        viewModel.Postes = postes
            .Select(PosteSelectItem.FromEntity)
            .ToList();

        return View(viewModel);
    }

    /// <summary>
    /// Met à jour un employé (POST).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmployeFormViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return BadRequest("ID invalide.");
        }

        if (!ModelState.IsValid)
        {
            var departements = await _departementRepository.GetAllAsync();
            var postes = await _posteRepository.GetAllAsync();
            
            viewModel.Departements = departements
                .Select(DepartementSelectItem.FromEntity)
                .ToList();
            viewModel.Postes = postes
                .Select(PosteSelectItem.FromEntity)
                .ToList();

            return View(viewModel);
        }

        var employe = viewModel.ToEntity();
        var result = await _employeService.MettreAJourEmployeAsync(employe);

        if (result.Success)
        {
            TempData["Success"] = "Employé mis à jour avec succès.";
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Error"] = result.Message;
        
        var departements2 = await _departementRepository.GetAllAsync();
        var postes2 = await _posteRepository.GetAllAsync();
        
        viewModel.Departements = departements2
            .Select(DepartementSelectItem.FromEntity)
            .ToList();
        viewModel.Postes = postes2
            .Select(PosteSelectItem.FromEntity)
            .ToList();

        return View(viewModel);
    }

    /// <summary>
    /// Affiche la confirmation de suppression d'employé (GET).
    /// </summary>
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _employeService.ObtenirEmployeAsync(id);
        
        if (!result.Success || result.Data == null)
        {
            TempData["Error"] = "Employé non trouvé.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = EmployeDetailViewModel.FromEntity(result.Data);
        return View(viewModel);
    }

    /// <summary>
    /// Supprime un employé (POST).
    /// Respecte les règles métier RG03.
    /// </summary>
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _employeService.SupprimerEmployeAsync(id);

        if (result.Success)
        {
            TempData["Success"] = "Employé supprimé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = result.Message;
        return RedirectToAction(nameof(Delete), new { id });
    }

    /// <summary>
    /// Affiche le formulaire d'ajout de contrat pour un employé (GET).
    /// </summary>
    public async Task<IActionResult> AjouterContrat(int employeId)
    {
        var result = await _employeService.ObtenirEmployeAsync(employeId);
        
        if (!result.Success || result.Data == null)
        {
            TempData["Error"] = "Employé non trouvé.";
            return RedirectToAction(nameof(Index));
        }

        var employe = result.Data;
        var poste = employe.Poste;

        var viewModel = new ContratFormViewModel
        {
            EmployeId = employeId,
            EmployeNom = $"{employe.Prenom} {employe.Nom}",
            DateDebut = DateTime.Now,
            SalaireMinMessage = $"Min: {poste?.SalaireMin:C}",
            SalaireMaxMessage = $"Max: {poste?.SalaireMax:C}"
        };

        return View(viewModel);
    }

    /// <summary>
    /// Crée un contrat pour un employé (POST).
    /// Respecte les règles métier RG01 et RG02.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AjouterContrat(int employeId, ContratFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            viewModel.EmployeId = employeId;
            return View(viewModel);
        }

        var contrat = viewModel.ToEntity();
        var result = await _employeService.AjouterContratAsync(employeId, contrat);

        if (result.Success)
        {
            TempData["Success"] = "Contrat ajouté avec succès.";
            return RedirectToAction(nameof(Details), new { id = employeId });
        }

        TempData["Error"] = result.Message;
        viewModel.EmployeId = employeId;
        
        var employe = (await _employeService.ObtenirEmployeAsync(employeId)).Data;
        if (employe != null)
        {
            viewModel.EmployeNom = $"{employe.Prenom} {employe.Nom}";
            var poste = employe.Poste;
            viewModel.SalaireMinMessage = $"Min: {poste?.SalaireMin:C}";
            viewModel.SalaireMaxMessage = $"Max: {poste?.SalaireMax:C}";
        }

        return View(viewModel);
    }

    /// <summary>
    /// Affiche les contrats d'un employé.
    /// </summary>
    public async Task<IActionResult> Contrats(int employeId)
    {
        var result = await _employeService.ObtenirEmployeAsync(employeId);
        
        if (!result.Success || result.Data == null)
        {
            TempData["Error"] = "Employé non trouvé.";
            return RedirectToAction(nameof(Index));
        }

        var employe = result.Data;
        ViewBag.EmployeNom = $"{employe.Prenom} {employe.Nom}";
        ViewBag.EmployeId = employeId;

        return View(employe.Contrats ?? new List<Contrat>());
    }
}
