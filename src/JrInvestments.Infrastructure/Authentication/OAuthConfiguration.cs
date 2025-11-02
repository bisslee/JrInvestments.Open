namespace JrInvestments.Infrastructure.Authentication;

/// <summary>
/// Configurações OAuth 2.0 para Google
/// TODO: Mover para IConfiguration ou variáveis de ambiente em produção
/// </summary>
public static class OAuthConfiguration
{
    // Client IDs obtidos do Google Cloud Console
    // Para Android: Usa credencial Android (não requer secret)
    public const string ClientId = "540346644997-763bn1keraejskgi8sjq7jjm9kod04a1.apps.googleusercontent.com";
    public const string ClientSecret = ""; // Não usado em Android
    
    public const string AuthorizationEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
    public const string TokenEndpoint = "https://oauth2.googleapis.com/token";
    public const string UserInfoEndpoint = "https://www.googleapis.com/oauth2/v3/userinfo";
    
    // Loopback IP address - funciona em Android
    public const string RedirectUri = "http://127.0.0.1:8080/";
    public const string Scope = "openid email profile";

    // Configurações adicionais
    public const int TokenExpirationHours = 1; // Google default
}

