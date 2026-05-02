using System.Linq.Expressions;

namespace ExamenCs.Data.Repositories;

/// <summary>
/// Interface générique pour le pattern Repository.
/// Suit les principes SOLID : SRP, DIP, LSP.
/// </summary>
/// <typeparam name="TEntity">Type d'entité</typeparam>
public interface IRepository<TEntity> where TEntity : class
{
    /// <summary>
    /// Récupère une entité par sa clé primaire.
    /// </summary>
    Task<TEntity?> GetByIdAsync(int id);

    /// <summary>
    /// Récupère toutes les entités.
    /// </summary>
    Task<IEnumerable<TEntity>> GetAllAsync();

    /// <summary>
    /// Récupère les entités selon un filtre.
    /// </summary>
    Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Compte les entités selon un filtre.
    /// </summary>
    Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Ajoute une entité.
    /// </summary>
    Task<TEntity> AddAsync(TEntity entity);

    /// <summary>
    /// Ajoute plusieurs entités.
    /// </summary>
    Task AddRangeAsync(IEnumerable<TEntity> entities);

    /// <summary>
    /// Met à jour une entité.
    /// </summary>
    void Update(TEntity entity);

    /// <summary>
    /// Supprime une entité.
    /// </summary>
    void Delete(TEntity entity);

    /// <summary>
    /// Supprime plusieurs entités.
    /// </summary>
    void DeleteRange(IEnumerable<TEntity> entities);

    /// <summary>
    /// Enregistre les changements.
    /// </summary>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// Démarre une transaction.
    /// </summary>
    Task<IAsyncDisposable> BeginTransactionAsync();
}
