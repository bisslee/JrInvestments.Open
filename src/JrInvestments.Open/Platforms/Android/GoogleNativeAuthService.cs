using Android.Content;
using Android.Gms.Auth.Api;
using Android.Gms.Auth.Api.SignIn;
using Android.Gms.Common.Api;
using JrInvestments.Core.Abstractions;
using JrInvestments.Core.Exceptions;
using JrInvestments.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.ApplicationModel;

namespace JrInvestments.Open.Platforms.Android;

/// <summary>
/// Implementação nativa do Google Sign-In para Android
/// </summary>
public class GoogleNativeAuthService : IAuthenticationService
{
    private readonly ISecureStorageService _secureStorage;
    private readonly ILogger<GoogleNativeAuthService> _logger;
    private GoogleSignInClient? _googleSignInClient;
    private TaskCompletionSource<GoogleSignInAccount>? _taskCompletionSource;

    // Client ID da credencial Android do Google Cloud Console
    private const string AndroidClientId = "540346644997-763bn1keraejskgi8sjq7jjm9kod04a1.apps.googleusercontent.com";

    public GoogleNativeAuthService(
        ISecureStorageService secureStorage,
        ILogger<GoogleNativeAuthService> logger)
    {
        _secureStorage = secureStorage ?? throw new ArgumentNullException(nameof(secureStorage));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<AuthenticationResult> SignInWithGoogleAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Iniciando Google Sign-In nativo (Android)");

            // 1. Configurar Google Sign-In Options
            var gso = new GoogleSignInOptions.Builder(GoogleSignInOptions.DefaultSignIn)
                .RequestEmail()
                .RequestId()
                .RequestProfile()
                .RequestIdToken(AndroidClientId) // Para obter ID token
                .Build();

            // 2. Obter cliente Google Sign-In
            var activity = Platform.CurrentActivity 
                ?? throw new InvalidOperationException("Activity atual não disponível");

            _googleSignInClient = GoogleSignIn.GetClient(activity, gso);

            // 3. Verificar se já está logado
            var existingAccount = GoogleSignIn.GetLastSignedInAccount(activity);
            if (existingAccount != null && !existingAccount.IsExpired)
            {
                _logger.LogInformation("Usuário já autenticado: {Email}", existingAccount.Email);
                return await BuildAuthResult(existingAccount);
            }

            // 4. Iniciar fluxo de login
            _taskCompletionSource = new TaskCompletionSource<GoogleSignInAccount>();

            var signInIntent = _googleSignInClient.SignInIntent;
            
            // Registrar callback para receber resultado
            MainActivity.AuthResultCallback = OnAuthResult;

            activity.StartActivityForResult(signInIntent, MainActivity.GoogleSignInRequestCode);

            // 5. Aguardar resultado
            var account = await _taskCompletionSource.Task;

            if (account == null)
            {
                throw new AuthenticationCancelledException("Login cancelado pelo usuário");
            }

            _logger.LogInformation("Autenticação bem-sucedida: {Email}", account.Email);

            return await BuildAuthResult(account);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogInformation("Autenticação cancelada pelo usuário");
            throw new AuthenticationCancelledException("Autenticação cancelada", ex);
        }
        catch (AuthenticationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro durante autenticação nativa: {Message}", ex.Message);
            throw new AuthenticationException($"Falha na autenticação: {ex.Message}", ex);
        }
    }

    public async Task SignOutAsync()
    {
        try
        {
            _logger.LogInformation("Realizando logout");

            if (_googleSignInClient != null)
            {
                await _googleSignInClient.SignOutAsync();
            }

            await _secureStorage.RemoveAsync("access_token");
            await _secureStorage.RemoveAsync("id_token");
            await _secureStorage.RemoveAsync("user_email");

            _logger.LogInformation("Logout concluído");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro durante logout: {Message}", ex.Message);
            throw;
        }
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await _secureStorage.GetAsync("access_token");
        return !string.IsNullOrEmpty(token);
    }

    private void OnAuthResult(int requestCode, global::Android.App.Result resultCode, Intent? data)
    {
        _logger.LogInformation("OnAuthResult chamado - RequestCode: {RequestCode}, ResultCode: {ResultCode}", 
            requestCode, resultCode);

        if (requestCode == MainActivity.GoogleSignInRequestCode)
        {
            try
            {
                if (resultCode == global::Android.App.Result.Ok)
                {
                    _logger.LogInformation("Resultado OK, extraindo conta...");
                    var task = GoogleSignIn.GetSignedInAccountFromIntent(data);
                    
                    if (task.IsSuccessful)
                    {
                        var account = task.Result as GoogleSignInAccount;
                        _logger.LogInformation("Conta obtida com sucesso: {Email}", account?.Email ?? "null");
                        _taskCompletionSource?.TrySetResult(account!);
                    }
                    else
                    {
                        var exception = task.Exception;
                        _logger.LogError(exception, "Task falhou: {Message}", exception?.Message ?? "Desconhecido");
                        _taskCompletionSource?.TrySetResult(null!);
                    }
                }
                else if (resultCode == global::Android.App.Result.Canceled)
                {
                    _logger.LogWarning("Login cancelado pelo usuário (Result.Canceled)");
                    _taskCompletionSource?.TrySetResult(null!);
                }
                else
                {
                    _logger.LogWarning("Resultado inesperado: {ResultCode}", resultCode);
                    _taskCompletionSource?.TrySetResult(null!);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exceção ao processar resultado do login: {Message}", ex.Message);
                _taskCompletionSource?.TrySetResult(null!);
            }
        }
    }

    private async Task<AuthenticationResult> BuildAuthResult(GoogleSignInAccount account)
    {
        var email = account.Email ?? throw new AuthenticationException("Email não disponível");
        var idToken = account.IdToken;

        // Armazenar de forma segura
        if (!string.IsNullOrEmpty(idToken))
        {
            await _secureStorage.SetAsync("id_token", idToken);
            await _secureStorage.SetAsync("access_token", idToken); // Usar ID token como access token
        }
        await _secureStorage.SetAsync("user_email", email);

        return new AuthenticationResult(
            AccessToken: idToken ?? "",
            IdToken: idToken,
            Email: email,
            Name: account.DisplayName,
            PictureUrl: account.PhotoUrl?.ToString(),
            ExpiresAt: DateTimeOffset.UtcNow.AddHours(1)
        );
    }
}

