namespace JrInvestments.Core.Abstractions;

/// <summary>
/// Contrato para serviços de armazenamento seguro
/// </summary>
public interface ISecureStorageService
{
    /// <summary>
    /// Recupera um valor do armazenamento seguro
    /// </summary>
    /// <param name="key">Chave do valor</param>
    /// <returns>Valor armazenado ou null se não existir</returns>
    Task<string?> GetAsync(string key);
    
    /// <summary>
    /// Armazena um valor de forma segura
    /// </summary>
    /// <param name="key">Chave do valor</param>
    /// <param name="value">Valor a ser armazenado</param>
    /// <returns>True se bem-sucedido</returns>
    Task<bool> SetAsync(string key, string value);
    
    /// <summary>
    /// Remove um valor do armazenamento
    /// </summary>
    /// <param name="key">Chave do valor</param>
    /// <returns>True se bem-sucedido</returns>
    Task<bool> RemoveAsync(string key);
    
    /// <summary>
    /// Remove todos os valores do armazenamento
    /// </summary>
    Task RemoveAllAsync();
}

