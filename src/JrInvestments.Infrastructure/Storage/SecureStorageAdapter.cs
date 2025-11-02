namespace JrInvestments.Infrastructure.Storage;

using JrInvestments.Core.Abstractions;
using Microsoft.Extensions.Logging;

/// <summary>
/// Adapter para o SecureStorage do MAUI com tratamento de erros
/// </summary>
public class SecureStorageAdapter : ISecureStorageService
{
    private readonly ILogger<SecureStorageAdapter> _logger;

    public SecureStorageAdapter(ILogger<SecureStorageAdapter> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<string?> GetAsync(string key)
    {
        try
        {
            return await Microsoft.Maui.Storage.SecureStorage.Default.GetAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao ler chave {Key} do SecureStorage", key);
            return null;
        }
    }

    public async Task<bool> SetAsync(string key, string value)
    {
        try
        {
            await Microsoft.Maui.Storage.SecureStorage.Default.SetAsync(key, value);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gravar chave {Key} no SecureStorage", key);
            return false;
        }
    }

    public async Task<bool> RemoveAsync(string key)
    {
        try
        {
            return Microsoft.Maui.Storage.SecureStorage.Default.Remove(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao remover chave {Key} do SecureStorage", key);
            return false;
        }
    }

    public Task RemoveAllAsync()
    {
        try
        {
            Microsoft.Maui.Storage.SecureStorage.Default.RemoveAll();
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao limpar SecureStorage");
            return Task.CompletedTask;
        }
    }
}

