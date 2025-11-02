namespace JrInvestments.Core.Abstractions;

using JrInvestments.Core.Models;
using JrInvestments.Core.Exceptions;

/// <summary>
/// Contrato para serviços de autenticação OAuth 2.0
/// </summary>
public interface IAuthenticationService
{
    /// <summary>
    /// Inicia o fluxo de autenticação com Google
    /// </summary>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Resultado da autenticação contendo token e informações do usuário</returns>
    /// <exception cref="AuthenticationException">Quando a autenticação falha</exception>
    /// <exception cref="AuthenticationCancelledException">Quando o usuário cancela</exception>
    Task<AuthenticationResult> SignInWithGoogleAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Realiza logout e limpa dados armazenados
    /// </summary>
    Task SignOutAsync();
    
    /// <summary>
    /// Verifica se há uma sessão autenticada válida
    /// </summary>
    Task<bool> IsAuthenticatedAsync();
}

