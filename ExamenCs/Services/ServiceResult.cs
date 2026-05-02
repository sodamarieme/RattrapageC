namespace ExamenCs.Services;

/// <summary>
/// Résultat générique pour les opérations de service.
/// Suit le principe DIP (Dependency Inversion Principle).
/// </summary>
/// <typeparam name="T">Type de la donnée retournée</typeparam>
public class ServiceResult<T>
{
    /// <summary>
    /// Indique si l'opération a réussi.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Message associé au résultat.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Données du résultat (null si l'opération échoue).
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Erreurs détaillées (pour validation).
    /// </summary>
    public Dictionary<string, string[]> Errors { get; set; } = new();

    /// <summary>
    /// Crée un résultat réussi.
    /// </summary>
    public static ServiceResult<T> SuccessResult(T? data, string message = "Opération réussie")
    {
        return new ServiceResult<T>
        {
            Success = true,
            Data = data,
            Message = message
        };
    }

    /// <summary>
    /// Crée un résultat d'erreur.
    /// </summary>
    public static ServiceResult<T> ErrorResult(string message, Dictionary<string, string[]>? errors = null)
    {
        return new ServiceResult<T>
        {
            Success = false,
            Message = message,
            Errors = errors ?? new()
        };
    }

    /// <summary>
    /// Crée un résultat d'exception.
    /// </summary>
    public static ServiceResult<T> ExceptionResult(Exception ex)
    {
        return new ServiceResult<T>
        {
            Success = false,
            Message = ex.Message,
            Data = default
        };
    }
}

/// <summary>
/// Variante non-générique du ServiceResult pour les opérations sans retour.
/// </summary>
public class ServiceResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, string[]> Errors { get; set; } = new();

    public static ServiceResult SuccessResult(string message = "Opération réussie")
    {
        return new ServiceResult { Success = true, Message = message };
    }

    public static ServiceResult ErrorResult(string message, Dictionary<string, string[]>? errors = null)
    {
        return new ServiceResult
        {
            Success = false,
            Message = message,
            Errors = errors ?? new()
        };
    }

    public static ServiceResult ExceptionResult(Exception ex)
    {
        return new ServiceResult { Success = false, Message = ex.Message };
    }
}
