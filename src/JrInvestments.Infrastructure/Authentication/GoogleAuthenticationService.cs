namespace JrInvestments.Infrastructure.Authentication;

using System.Net.Http.Headers;
using System.Text.Json;
using JrInvestments.Core.Abstractions;
using JrInvestments.Core.Exceptions;
using JrInvestments.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Authentication;

/// <summary>
/// Implementação do serviço de autenticação com Google OAuth 2.0
/// </summary>
public class GoogleAuthenticationService : IAuthenticationService
{
    private readonly ISecureStorageService _secureStorage;
    private readonly ILogger<GoogleAuthenticationService> _logger;
    private readonly HttpClient _httpClient;
    
    // Configurações OAuth
    private static string ClientId => OAuthConfiguration.ClientId;
    private static string ClientSecret => OAuthConfiguration.ClientSecret;
    private static string AuthorizationEndpoint => OAuthConfiguration.AuthorizationEndpoint;
    private static string UserInfoEndpoint => OAuthConfiguration.UserInfoEndpoint;
    private static string RedirectUri => OAuthConfiguration.RedirectUri;
    private static string Scope => OAuthConfiguration.Scope;

    public GoogleAuthenticationService(
        ISecureStorageService secureStorage,
        ILogger<GoogleAuthenticationService> logger,
        HttpClient httpClient)
    {
        _secureStorage = secureStorage ?? throw new ArgumentNullException(nameof(secureStorage));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<AuthenticationResult> SignInWithGoogleAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Iniciando autenticação com Google");

            // 1. Gerar PKCE code verifier e challenge
            var pkce = PkceHelper.Generate();
            var state = Guid.NewGuid().ToString("N");

            // 2. Construir URL de autorização com Authorization Code Flow + PKCE
            var authUrl = BuildAuthorizationUrl(pkce.CodeChallenge, state);

            _logger.LogInformation("URL de autorização gerada: {AuthUrl}", authUrl);

            // 3. Abrir WebAuthenticator
            var callbackUrl = new Uri(RedirectUri);
            var authResult = await WebAuthenticator.Default.AuthenticateAsync(
                new Uri(authUrl),
                callbackUrl);

            // 4. Validar state
            if (!authResult.Properties.TryGetValue("state", out var returnedState) 
                || returnedState != state)
            {
                throw new AuthenticationException("State inválido - possível ataque CSRF");
            }

            // 5. Obter authorization code
            if (!authResult.Properties.TryGetValue("code", out var authCode))
            {
                throw new AuthenticationException("Authorization code não encontrado na resposta");
            }

            _logger.LogInformation("Authorization code recebido, trocando por tokens...");

            // 6. Trocar code por tokens
            var tokens = await ExchangeCodeForTokensAsync(authCode, pkce.CodeVerifier, cancellationToken);

            // 7. Buscar informações do usuário
            var userInfo = await GetUserInfoAsync(tokens.AccessToken, cancellationToken);

            // 8. Armazenar tokens de forma segura
            await _secureStorage.SetAsync("access_token", tokens.AccessToken);
            await _secureStorage.SetAsync("user_email", userInfo.Email);
            
            if (!string.IsNullOrEmpty(tokens.IdToken))
            {
                await _secureStorage.SetAsync("id_token", tokens.IdToken);
            }

            _logger.LogInformation("Autenticação bem-sucedida para usuário {Email}", 
                userInfo.Email);

            return new AuthenticationResult(
                AccessToken: tokens.AccessToken,
                IdToken: tokens.IdToken,
                Email: userInfo.Email,
                Name: userInfo.Name,
                PictureUrl: userInfo.PictureUrl,
                ExpiresAt: DateTimeOffset.UtcNow.AddSeconds(tokens.ExpiresIn)
            );
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogInformation("Autenticação cancelada pelo usuário");
            throw new AuthenticationCancelledException("Autenticação cancelada", ex);
        }
        catch (AuthenticationException)
        {
            throw; // Re-throw authentication exceptions as-is
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado durante autenticação: {Message}", ex.Message);
            throw new AuthenticationException($"Falha na autenticação: {ex.Message}", ex);
        }
    }

    public async Task SignOutAsync()
    {
        _logger.LogInformation("Realizando logout");
        
        await _secureStorage.RemoveAsync("access_token");
        await _secureStorage.RemoveAsync("id_token");
        await _secureStorage.RemoveAsync("user_email");
        
        _logger.LogInformation("Logout concluído");
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await _secureStorage.GetAsync("access_token");
        return !string.IsNullOrEmpty(token);
    }

    private string BuildAuthorizationUrl(string codeChallenge, string state)
    {
        // OAuth 2.0 Authorization Code Flow com PKCE
        // Credenciais Android requerem Authorization Code, não Implicit Flow
        var parameters = new Dictionary<string, string>
        {
            ["client_id"] = ClientId,
            ["redirect_uri"] = RedirectUri,
            ["response_type"] = "code", // Authorization Code Flow
            ["scope"] = Scope,
            ["state"] = state,
            ["code_challenge"] = codeChallenge,
            ["code_challenge_method"] = "S256", // SHA256
            ["access_type"] = "offline", // Para refresh token (opcional)
            ["prompt"] = "consent" // Força consentimento
        };

        var query = string.Join("&", 
            parameters.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));

        return $"{AuthorizationEndpoint}?{query}";
    }

    private async Task<TokenResponse> ExchangeCodeForTokensAsync(
        string code, 
        string codeVerifier, 
        CancellationToken ct)
    {
        var parameters = new Dictionary<string, string>
        {
            ["client_id"] = ClientId,
            ["code"] = code,
            ["code_verifier"] = codeVerifier,
            ["grant_type"] = "authorization_code",
            ["redirect_uri"] = RedirectUri
        };

        // Client Secret apenas para credenciais Web (não usado em Android)
        if (!string.IsNullOrEmpty(ClientSecret))
        {
            parameters["client_secret"] = ClientSecret;
        }

        var content = new FormUrlEncodedContent(parameters);
        var response = await _httpClient.PostAsync(OAuthConfiguration.TokenEndpoint, content, ct);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(ct);
            _logger.LogError("Erro ao trocar code por tokens: {StatusCode} - {Error}", 
                response.StatusCode, error);
            throw new AuthenticationException($"Falha ao obter tokens: {response.StatusCode}");
        }

        var json = await response.Content.ReadAsStringAsync(ct);
        var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.AccessToken))
        {
            throw new AuthenticationException("Resposta de token inválida");
        }

        return tokenResponse;
    }

    private async Task<UserInfo> GetUserInfoAsync(string accessToken, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, UserInfoEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(ct);
        var userInfo = JsonSerializer.Deserialize<GoogleUserInfoResponse>(json, 
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (userInfo == null || string.IsNullOrEmpty(userInfo.Email))
        {
            throw new AuthenticationException("Resposta inválida do Google");
        }

        return new UserInfo(
            Email: userInfo.Email,
            Name: userInfo.Name,
            PictureUrl: userInfo.Picture
        );
    }

    private record GoogleUserInfoResponse(
        string Email,
        string? Name,
        string? Picture
    );

    private record TokenResponse(
        string Access_Token,
        string? Id_Token,
        int Expires_In,
        string? Refresh_Token
    )
    {
        public string AccessToken => Access_Token;
        public string? IdToken => Id_Token;
        public int ExpiresIn => Expires_In;
    }
}

