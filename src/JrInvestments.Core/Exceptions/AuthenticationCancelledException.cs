namespace JrInvestments.Core.Exceptions;

/// <summary>
/// Exceção lançada quando o usuário cancela a autenticação
/// </summary>
public class AuthenticationCancelledException : AuthenticationException
{
    public AuthenticationCancelledException()
    {
    }

    public AuthenticationCancelledException(string message) : base(message)
    {
    }

    public AuthenticationCancelledException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}

