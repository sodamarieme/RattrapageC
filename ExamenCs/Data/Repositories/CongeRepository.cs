using ExamenCs.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenCs.Data.Repositories;

/// <summary>
/// Interface spécialisée pour le repository des congés.
/// </summary>
public interface ICongeRepository : IRepository<Conge>
{
    /// <summary>
    /// Récupère les congés d'un employé pour une année.
    /// </summary>
    Task<IEnumerable<Conge>> GetCongesAnnuelAsync(int employeId, int annee);

    /// <summary>
    /// Récupère les congés en attente d'approbation pour un employé.
    /// </summary>
    Task<IEnumerable<Conge>> GetCongesEnAttenteAsync(int employeId);

    /// <summary>
    /// Vérifie les chevauchements de congés.
    /// </summary>
    Task<bool> HasChevauchementAsync(int employeId, DateTime debut, DateTime fin, int? excludeId = null);
}

/// <summary>
/// Implémentation du repository pour les congés.
/// </summary>
public class CongeRepository : Repository<Conge>, ICongeRepository
{
    public CongeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Conge>> GetCongesAnnuelAsync(int employeId, int annee)
    {
        return await _dbSet
            .Where(c => c.EmployeId == employeId &&
                       c.DateDebut.Year == annee &&
                       c.Statut != StatutConge.Rejete)
            .ToListAsync();
    }

    public async Task<IEnumerable<Conge>> GetCongesEnAttenteAsync(int employeId)
    {
        return await _dbSet
            .Where(c => c.EmployeId == employeId && c.Statut == StatutConge.EnAttente)
            .ToListAsync();
    }

    public async Task<bool> HasChevauchementAsync(int employeId, DateTime debut, DateTime fin, int? excludeId = null)
    {
        var query = _dbSet.Where(c =>
            c.EmployeId == employeId &&
            c.DateDebut <= fin &&
            c.DateFin >= debut &&
            c.Statut != StatutConge.Rejete &&
            c.Statut != StatutConge.Annule);

        if (excludeId.HasValue)
            query = query.Where(c => c.Id != excludeId);

        return await query.AnyAsync();
    }
}
