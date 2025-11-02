namespace JrInvestments.Infrastructure.Authentication;

/// <summary>
/// EXEMPLO de configuração OAuth
/// 
/// INSTRUÇÕES:
/// 1. Copie este arquivo e renomeie para OAuthConfiguration.cs
/// 2. Substitua YOUR_CLIENT_ID_HERE pelo Client ID do Google Cloud Console
/// 3. Mantenha .Example.cs no .gitignore (não commitar credenciais reais)
/// 
/// OBTER CLIENT ID:
/// - Siga o guia: docs/GOOGLE_OAUTH_SETUP.md
/// - Google Cloud Console > APIs & Services > Credentials
/// - Criar OAuth 2.0 Client ID (tipo Android ou iOS)
/// </summary>
public static class OAuthConfigurationExample
{
    // ⚠️ SUBSTITUA PELOS VALORES REAIS
    public const string ClientId = "123456789-abcdefghijklmnop.apps.googleusercontent.com";
    
    // Endpoints (NÃO MODIFICAR)
    public const string AuthorizationEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
    public const string TokenEndpoint = "https://oauth2.googleapis.com/token";
    public const string UserInfoEndpoint = "https://www.googleapis.com/oauth2/v3/userinfo";
    
    // Redirect URI (NÃO MODIFICAR - deve coincidir com WebAuthCallbackActivity)
    public const string RedirectUri = "com.jrinvestments.open.app:/oauth2redirect";
    
    // Escopos solicitados (pode adicionar mais se necessário)
    public const string Scope = "openid email profile";
    
    // Configurações de token
    public const int TokenExpirationHours = 1;
}

