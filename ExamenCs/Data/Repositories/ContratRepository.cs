using ExamenCs.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenCs.Data.Repositories;

/// <summary>
/// Interface spécialisée pour le repository des contrats.
/// </summary>
public interface IContratRepository : IRepository<Contrat>
{
    /// <summary>
    /// Récupère le contrat actif d'un employé.
    /// </summary>
    Task<Contrat?> GetContratActifAsync(int employeId, DateTime date);

    /// <summary>
    /// Récupère tous les contrats d'un employé.
    /// </summary>
    Task<IEnumerable<Contrat>> GetContratsByEmployeAsync(int employeId);

    /// <summary>
    /// Vérifie s'il existe déjà un contrat actif à une date donnée.
    /// </summary>
    Task<bool> HasContratsActifsAsync(int employeId, DateTime date);
}

/// <summary>
/// Implémentation du repository pour les contrats.
/// </summary>
public class ContratRepository : Repository<Contrat>, IContratRepository
{
    public ContratRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Contrat?> GetContratActifAsync(int employeId, DateTime date)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => 
                c.EmployeId == employeId &&
                c.DateDebut <= date &&
                (c.DateFin == null || c.DateFin >= date));
    }

    public async Task<IEnumerable<Contrat>> GetContratsByEmployeAsync(int employeId)
    {
        return await _dbSet
            .Where(c => c.EmployeId == employeId)
            .OrderByDescending(c => c.DateDebut)
            .ToListAsync();
    }

    public async Task<bool> HasContratsActifsAsync(int employeId, DateTime date)
    {
        return await _dbSet.AnyAsync(c =>
            c.EmployeId == employeId &&
            c.DateDebut <= date &&
            (c.DateFin == null || c.DateFin >= date));
    }
}
