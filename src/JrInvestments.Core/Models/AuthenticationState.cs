namespace JrInvestments.Core.Models;

/// <summary>
/// Estados possíveis da autenticação
/// </summary>
public enum AuthenticationState
{
    Idle,
    Authenticating,
    Authenticated,
    Failed,
    Cancelled
}

