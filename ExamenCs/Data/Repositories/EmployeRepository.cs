using ExamenCs.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenCs.Data.Repositories;

/// <summary>
/// Interface spécialisée pour le repository des employés.
/// Respecte le principe ISP (Interface Segregation Principle).
/// </summary>
public interface IEmployeRepository : IRepository<Employe>
{
    /// <summary>
    /// Récupère un employé par son matricule.
    /// </summary>
    Task<Employe?> GetByMatriculeAsync(string matricule);

    /// <summary>
    /// Récupère un employé par son email.
    /// </summary>
    Task<Employe?> GetByEmailAsync(string email);

    /// <summary>
    /// Récupère les employés d'un département.
    /// </summary>
    Task<IEnumerable<Employe>> GetByDepartementAsync(int departementId);

    /// <summary>
    /// Récupère les employés d'un poste.
    /// </summary>
    Task<IEnumerable<Employe>> GetByPosteAsync(int posteId);

    /// <summary>
    /// Récupère un employé avec ses contrats et évaluations.
    /// </summary>
    Task<Employe?> GetWithDetailsAsync(int employeId);
}

/// <summary>
/// Implémentation du repository pour les employés.
/// </summary>
public class EmployeRepository : Repository<Employe>, IEmployeRepository
{
    public EmployeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Employe?> GetByMatriculeAsync(string matricule)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Matricule == matricule);
    }

    public async Task<Employe?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Email == email);
    }

    public async Task<IEnumerable<Employe>> GetByDepartementAsync(int departementId)
    {
        return await _dbSet
            .Where(e => e.DepartementId == departementId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Employe>> GetByPosteAsync(int posteId)
    {
        return await _dbSet
            .Where(e => e.PosteId == posteId)
            .ToListAsync();
    }

    public async Task<Employe?> GetWithDetailsAsync(int employeId)
    {
        return await _dbSet
            .Include(e => e.Contrats)
            .Include(e => e.Evaluations)
            .Include(e => e.Conges)
            .FirstOrDefaultAsync(e => e.Id == employeId);
    }
}
