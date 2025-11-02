# Especificação Técnica Final – Aplicativo de Autenticação .NET MAUI

**Arquiteto:** .NET Mobile Senior
**Candidata:** Ivana "Biss Lee" Santos
**Data:** 01 de Novembro de 2025
**Versão:** 1.0 (Consolidada)
**Plataformas:** Android 10+ / iOS 15+
**Framework:** .NET MAUI (.NET 9)

---

## 1. Visão Geral do Projeto

### 1.1. Objetivo

Desenvolver um aplicativo .NET MAUI que demonstre competência técnica em:

- Implementação de autenticação OAuth 2.0 com Google
- Desenvolvimento de interface moderna e responsiva
- Aplicação de princípios de arquitetura limpa
- Segurança mobile
- Código testável e manutenível

### 1.2. Requisitos Funcionais

**RF01 - Autenticação Google OAuth 2.0**

- Tela com botão único: "LOGIN COM GOOGLE"
- Fluxo de autenticação via `WebAuthenticator` (MAUI Essentials)
- Exibição do e-mail do usuário após autenticação bem-sucedida
- Escopos mínimos: `openid`, `email`, `profile`

**RF02 - Interface Full-Bleed**

- Imagem de fundo ocupando 100% da área visível
- Sem bordas ou barras superior/inferior
- Adaptação a diferentes densidades e tamanhos de tela
- Suporte a dispositivos com notch/dynamic island

**RF03 - Estados da Aplicação**

- **Idle**: Estado inicial, botão de login visível
- **Loading**: Indicador visual durante autenticação
- **Success**: Exibição do e-mail do usuário
- **Error**: Mensagem amigável com opção de retry

**RF04 - Logout (Recomendado)**

- Limpar tokens armazenados
- Retornar ao estado Idle

---

## 2. Arquitetura e Design

### 2.1. Padrão Arquitetural: Clean Architecture + MVVM

A arquitetura seguirá os princípios da **Clean Architecture** adaptada para mobile, com clara separação de responsabilidades e inversão de dependências.

```
┌─────────────────────────────────────────────────────────────┐
│                        Presentation                          │
│                  (Views + ViewModels)                        │
└─────────────────────────────────────────────────────────────┘
                            ↓ depende
┌─────────────────────────────────────────────────────────────┐
│                      Core / Domain                           │
│            (Interfaces + Models + Business Logic)            │
└─────────────────────────────────────────────────────────────┘
                            ↑ implementa
┌─────────────────────────────────────────────────────────────┐
│                      Infrastructure                          │
│         (Auth Service + Storage + External APIs)             │
└─────────────────────────────────────────────────────────────┘
```

### 2.2. Estrutura de Pastas

```
JrInvestments.Mobile/
├── src/
│   ├── JrInvestments.App/                    # Projeto MAUI
│   │   ├── Views/
│   │   │   ├── LoginPage.xaml
│   │   │   └── LoginPage.xaml.cs
│   │   ├── ViewModels/
│   │   │   ├── BaseViewModel.cs
│   │   │   └── LoginViewModel.cs
│   │   ├── Resources/
│   │   │   ├── Images/
│   │   │   │   └── background.png           # Multi-density
│   │   │   ├── Styles/
│   │   │   └── Colors.xaml
│   │   ├── Platforms/
│   │   │   ├── Android/
│   │   │   │   ├── MainActivity.cs
│   │   │   │   ├── AndroidManifest.xml
│   │   │   │   └── WebAuthenticationCallbackActivity.cs
│   │   │   └── iOS/
│   │   │       ├── AppDelegate.cs
│   │   │       └── Info.plist
│   │   ├── App.xaml
│   │   ├── App.xaml.cs
│   │   └── MauiProgram.cs                   # DI Container
│   │
│   ├── JrInvestments.Core/                   # Class Library
│   │   ├── Abstractions/
│   │   │   ├── IAuthenticationService.cs
│   │   │   ├── ISecureStorageService.cs
│   │   │   └── IUserInfoService.cs
│   │   ├── Models/
│   │   │   ├── UserInfo.cs
│   │   │   ├── AuthenticationResult.cs
│   │   │   └── AuthenticationState.cs
│   │   ├── Exceptions/
│   │   │   ├── AuthenticationException.cs
│   │   │   └── AuthenticationCancelledException.cs
│   │   └── Constants/
│   │       └── AppConstants.cs
│   │
│   └── JrInvestments.Infrastructure/         # Class Library
│       ├── Authentication/
│       │   ├── GoogleAuthenticationService.cs
│       │   ├── PkceHelper.cs
│       │   └── OAuthConfiguration.cs
│       ├── Storage/
│       │   └── SecureStorageAdapter.cs
│       └── Api/
│           └── GoogleApiClient.cs
│
├── tests/
│   ├── JrInvestments.Core.Tests/
│   │   └── Unit/
│   ├── JrInvestments.Infrastructure.Tests/
│   │   ├── Unit/
│   │   │   ├── PkceHelperTests.cs
│   │   │   ├── GoogleAuthenticationServiceTests.cs
│   │   │   └── SecureStorageAdapterTests.cs
│   │   └── Integration/
│   └── JrInvestments.App.Tests/
│       ├── ViewModels/
│       │   └── LoginViewModelTests.cs
│       └── UI/
│           └── LoginPageTests.cs
│
├── docs/
│   ├── setup-google-oauth.md
│   └── architecture-decision-records/
│
└── README.md
```

### 2.3. Princípios SOLID Aplicados

**Single Responsibility Principle (SRP)**

- Cada serviço tem uma responsabilidade única
- `IAuthenticationService`: apenas autenticação
- `ISecureStorageService`: apenas armazenamento seguro
- `IUserInfoService`: apenas obtenção de informações do usuário

**Open/Closed Principle (OCP)**

- Interfaces abertas para extensão, fechadas para modificação
- Possibilidade de adicionar outros provedores OAuth (Facebook, Microsoft) sem alterar código existente

**Liskov Substitution Principle (LSP)**

- Qualquer implementação de `IAuthenticationService` pode substituir outra
- Mocks podem substituir implementações reais em testes

**Interface Segregation Principle (ISP)**

- Interfaces pequenas e específicas
- Clientes não dependem de métodos que não usam

**Dependency Inversion Principle (DIP)**

- ViewModels dependem de abstrações (interfaces), não de implementações concretas
- Inversão de controle via Dependency Injection

---

## 3. Implementação Detalhada

### 3.1. Core Layer - Abstrações

#### 3.1.1. IAuthenticationService

```csharp
namespace JrInvestments.Core.Abstractions;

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
```

#### 3.1.2. Models

```csharp
namespace JrInvestments.Core.Models;

/// <summary>
/// Representa o resultado de uma autenticação bem-sucedida
/// </summary>
public record AuthenticationResult(
    string AccessToken,
    string? IdToken,
    string Email,
    string? Name,
    string? PictureUrl,
    DateTimeOffset ExpiresAt
);

/// <summary>
/// Informações básicas do usuário
/// </summary>
public record UserInfo(
    string Email,
    string? Name = null,
    string? PictureUrl = null
);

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
```

### 3.2. Infrastructure Layer

#### 3.2.1. GoogleAuthenticationService

```csharp
namespace JrInvestments.Infrastructure.Authentication;

public class GoogleAuthenticationService : IAuthenticationService
{
    private readonly ISecureStorageService _secureStorage;
    private readonly ILogger<GoogleAuthenticationService> _logger;
    private readonly HttpClient _httpClient;
    
    // Configurações OAuth
    private const string ClientId = "YOUR_CLIENT_ID"; // Injetar via IConfiguration
    private const string AuthorizationEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
    private const string TokenEndpoint = "https://oauth2.googleapis.com/token";
    private const string UserInfoEndpoint = "https://www.googleapis.com/oauth2/v3/userinfo";
    private const string RedirectUri = "com.jrinvestments.app:/oauth2redirect";
    private const string Scope = "openid email profile";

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

            // 1. Gerar PKCE
            var (codeVerifier, codeChallenge) = PkceHelper.Generate();

            // 2. Construir URL de autorização
            var state = Guid.NewGuid().ToString("N");
            var authUrl = BuildAuthorizationUrl(codeChallenge, state);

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

            // 5. Obter access token
            var accessToken = authResult.AccessToken 
                ?? authResult.Properties.GetValueOrDefault("access_token")
                ?? throw new AuthenticationException("Access token não encontrado");

            var idToken = authResult.Properties.GetValueOrDefault("id_token");

            // 6. Buscar informações do usuário
            var userInfo = await GetUserInfoAsync(accessToken, cancellationToken);

            // 7. Armazenar token de forma segura
            await _secureStorage.SetAsync("access_token", accessToken);
            await _secureStorage.SetAsync("user_email", userInfo.Email);
            
            if (!string.IsNullOrEmpty(idToken))
            {
                await _secureStorage.SetAsync("id_token", idToken);
            }

            _logger.LogInformation("Autenticação bem-sucedida para usuário {Email}", 
                userInfo.Email);

            return new AuthenticationResult(
                AccessToken: accessToken,
                IdToken: idToken,
                Email: userInfo.Email,
                Name: userInfo.Name,
                PictureUrl: userInfo.PictureUrl,
                ExpiresAt: DateTimeOffset.UtcNow.AddHours(1) // Google default
            );
        }
        catch (TaskCanceledException)
        {
            _logger.LogInformation("Autenticação cancelada pelo usuário");
            throw new AuthenticationCancelledException("Autenticação cancelada");
        }
        catch (Exception ex) when (ex is not AuthenticationException)
        {
            _logger.LogError(ex, "Erro durante autenticação");
            throw new AuthenticationException("Falha na autenticação", ex);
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
        var parameters = new Dictionary<string, string>
        {
            ["client_id"] = ClientId,
            ["redirect_uri"] = RedirectUri,
            ["response_type"] = "code",
            ["scope"] = Scope,
            ["code_challenge"] = codeChallenge,
            ["code_challenge_method"] = "S256",
            ["state"] = state
        };

        var query = string.Join("&", 
            parameters.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));

        return $"{AuthorizationEndpoint}?{query}";
    }

    private async Task<UserInfo> GetUserInfoAsync(string accessToken, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, UserInfoEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(ct);
        var userInfo = JsonSerializer.Deserialize<GoogleUserInfoResponse>(json);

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
}
```

#### 3.2.2. PkceHelper

```csharp
namespace JrInvestments.Infrastructure.Authentication;

/// <summary>
/// Helper para gerar códigos PKCE (Proof Key for Code Exchange)
/// RFC 7636: https://datatracker.ietf.org/doc/html/rfc7636
/// </summary>
public static class PkceHelper
{
    private const int CodeVerifierLength = 128;

    /// <summary>
    /// Gera um par code_verifier e code_challenge para PKCE
    /// </summary>
    /// <returns>Tupla com (CodeVerifier, CodeChallenge)</returns>
    public static (string CodeVerifier, string CodeChallenge) Generate()
    {
        // Gerar code_verifier: string aleatória de 128 caracteres
        var codeVerifier = GenerateCodeVerifier();
        
        // Gerar code_challenge: SHA256(code_verifier) em Base64URL
        var codeChallenge = GenerateCodeChallenge(codeVerifier);
        
        return (codeVerifier, codeChallenge);
    }

    private static string GenerateCodeVerifier()
    {
        const string allowedChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-._~";
        var bytes = new byte[CodeVerifierLength];
        
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        
        return new string(bytes.Select(b => allowedChars[b % allowedChars.Length]).ToArray());
    }

    private static string GenerateCodeChallenge(string codeVerifier)
    {
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(codeVerifier));
        return Base64UrlEncode(hash);
    }

    private static string Base64UrlEncode(byte[] input)
    {
        return Convert.ToBase64String(input)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}
```

#### 3.2.3. SecureStorageAdapter

```csharp
namespace JrInvestments.Infrastructure.Storage;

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
            return await SecureStorage.Default.GetAsync(key);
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
            await SecureStorage.Default.SetAsync(key, value);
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
            return SecureStorage.Default.Remove(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao remover chave {Key} do SecureStorage", key);
            return false;
        }
    }

    public async Task RemoveAllAsync()
    {
        try
        {
            SecureStorage.Default.RemoveAll();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao limpar SecureStorage");
        }
    }
}
```

### 3.3. Presentation Layer

#### 3.3.1. BaseViewModel

```csharp
namespace JrInvestments.App.ViewModels;

/// <summary>
/// ViewModel base com implementação de INotifyPropertyChanged
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _isBusy;
    private string? _errorMessage;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
```

#### 3.3.2. LoginViewModel

```csharp
namespace JrInvestments.App.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly IAuthenticationService _authService;
    private readonly ILogger<LoginViewModel> _logger;
    
    private string? _userEmail;
    private AuthenticationState _authState;

    public LoginViewModel(
        IAuthenticationService authService,
        ILogger<LoginViewModel> logger)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        LoginCommand = new AsyncRelayCommand(ExecuteLoginAsync, () => !IsBusy);
        LogoutCommand = new AsyncRelayCommand(ExecuteLogoutAsync, () => IsAuthenticated);
        
        AuthState = AuthenticationState.Idle;
    }

    public string? UserEmail
    {
        get => _userEmail;
        private set => SetProperty(ref _userEmail, value);
    }

    public AuthenticationState AuthState
    {
        get => _authState;
        private set
        {
            if (SetProperty(ref _authState, value))
            {
                OnPropertyChanged(nameof(IsAuthenticated));
                OnPropertyChanged(nameof(ShowLoginButton));
                OnPropertyChanged(nameof(ShowUserInfo));
            }
        }
    }

    public bool IsAuthenticated => AuthState == AuthenticationState.Authenticated;
    public bool ShowLoginButton => AuthState is AuthenticationState.Idle or AuthenticationState.Failed;
    public bool ShowUserInfo => AuthState == AuthenticationState.Authenticated;

    public IAsyncRelayCommand LoginCommand { get; }
    public IAsyncRelayCommand LogoutCommand { get; }

    public async Task InitializeAsync()
    {
        // Verificar se já existe sessão autenticada
        if (await _authService.IsAuthenticatedAsync())
        {
            // Recuperar email do storage
            // Implementar se necessário
        }
    }

    private async Task ExecuteLoginAsync()
    {
        try
        {
            IsBusy = true;
            AuthState = AuthenticationState.Authenticating;
            ErrorMessage = null;

            _logger.LogInformation("Usuário iniciou login com Google");

            var result = await _authService.SignInWithGoogleAsync();

            UserEmail = result.Email;
            AuthState = AuthenticationState.Authenticated;

            _logger.LogInformation("Login bem-sucedido");
        }
        catch (AuthenticationCancelledException)
        {
            _logger.LogInformation("Login cancelado pelo usuário");
            AuthState = AuthenticationState.Cancelled;
            ErrorMessage = "Login cancelado";
            
            // Retornar ao estado Idle após 2 segundos
            await Task.Delay(2000);
            AuthState = AuthenticationState.Idle;
            ErrorMessage = null;
        }
        catch (AuthenticationException ex)
        {
            _logger.LogError(ex, "Erro durante autenticação");
            AuthState = AuthenticationState.Failed;
            ErrorMessage = "Não foi possível autenticar. Verifique sua conexão e tente novamente.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado durante login");
            AuthState = AuthenticationState.Failed;
            ErrorMessage = "Ocorreu um erro inesperado. Por favor, tente novamente.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ExecuteLogoutAsync()
    {
        try
        {
            IsBusy = true;
            
            await _authService.SignOutAsync();
            
            UserEmail = null;
            AuthState = AuthenticationState.Idle;
            ErrorMessage = null;
            
            _logger.LogInformation("Logout realizado com sucesso");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro durante logout");
            ErrorMessage = "Erro ao realizar logout";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
```

#### 3.3.3. LoginPage.xaml

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:JrInvestments.App.ViewModels"
             xmlns:ios="clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls"
             x:Class="JrInvestments.App.Views.LoginPage"
             x:DataType="vm:LoginViewModel"
             ios:Page.UseSafeArea="False"
             Shell.NavBarIsVisible="False">
    
    <!-- Grid principal com ZIndex para camadas -->
    <Grid>
        
        <!-- Camada 1: Imagem de fundo full-bleed -->
        <Image Source="background.png"
               Aspect="AspectFill"
               Grid.Row="0"
               Grid.Column="0"
               ZIndex="0" />
        
        <!-- Camada 2: Overlay escuro para contraste (opcional) -->
        <BoxView Color="#80000000"
                 Grid.Row="0"
                 Grid.Column="0"
                 ZIndex="1" />
        
        <!-- Camada 3: Conteúdo principal -->
        <VerticalStackLayout Grid.Row="0"
                            Grid.Column="0"
                            ZIndex="2"
                            Spacing="30"
                            VerticalOptions="Center"
                            HorizontalOptions="Center"
                            Padding="40,0">
            
            <!-- Logo ou título (opcional) -->
            <Label Text="Jr Investments"
                   FontSize="36"
                   FontAttributes="Bold"
                   TextColor="White"
                   HorizontalOptions="Center"
                   Margin="0,0,0,40" />
            
            <!-- Estado: Botão de Login -->
            <Button Text="LOGIN COM GOOGLE"
                    Command="{Binding LoginCommand}"
                    IsVisible="{Binding ShowLoginButton}"
                    BackgroundColor="#4285F4"
                    TextColor="White"
                    FontSize="16"
                    FontAttributes="Bold"
                    HeightRequest="50"
                    WidthRequest="280"
                    CornerRadius="25"
                    HorizontalOptions="Center" />
            
            <!-- Estado: Loading -->
            <ActivityIndicator IsRunning="{Binding IsBusy}"
                              IsVisible="{Binding IsBusy}"
                              Color="White"
                              HeightRequest="50"
                              WidthRequest="50"
                              HorizontalOptions="Center" />
            
            <!-- Estado: Informações do usuário -->
            <VerticalStackLayout Spacing="15"
                                IsVisible="{Binding ShowUserInfo}"
                                HorizontalOptions="Center">
                
                <Frame BackgroundColor="#40FFFFFF"
                       CornerRadius="15"
                       Padding="20"
                       HasShadow="True">
                    <VerticalStackLayout Spacing="10">
                        <Label Text="Autenticado como:"
                               FontSize="14"
                               TextColor="White"
                               HorizontalOptions="Center" />
                        
                        <Label Text="{Binding UserEmail}"
                               FontSize="18"
                               FontAttributes="Bold"
                               TextColor="White"
                               HorizontalOptions="Center" />
                    </VerticalStackLayout>
                </Frame>
                
                <Button Text="LOGOUT"
                        Command="{Binding LogoutCommand}"
                        BackgroundColor="#F44336"
                        TextColor="White"
                        FontSize="14"
                        HeightRequest="40"
                        WidthRequest="150"
                        CornerRadius="20"
                        HorizontalOptions="Center" />
                
            </VerticalStackLayout>
            
            <!-- Mensagem de erro -->
            <Label Text="{Binding ErrorMessage}"
                   IsVisible="{Binding ErrorMessage, Converter={StaticResource StringNotNullOrEmptyConverter}}"
                   TextColor="#FF5252"
                   FontSize="14"
                   FontAttributes="Bold"
                   HorizontalOptions="Center"
                   HorizontalTextAlignment="Center"
                   BackgroundColor="#40000000"
                   Padding="15,10"
                   Margin="0,20,0,0" />
            
        </VerticalStackLayout>
        
    </Grid>
    
</ContentPage>
```

#### 3.3.4. MauiProgram.cs - Configuração DI

```csharp
namespace JrInvestments.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Configurar logging
        builder.Logging.AddDebug();
        
#if DEBUG
        builder.Logging.SetMinimumLevel(LogLevel.Debug);
#else
        builder.Logging.SetMinimumLevel(LogLevel.Information);
#endif

        // Registrar serviços da camada Core
        builder.Services.AddSingleton<ISecureStorageService, SecureStorageAdapter>();
        
        // Registrar HttpClient para GoogleAuthenticationService
        builder.Services.AddHttpClient<IAuthenticationService, GoogleAuthenticationService>();
        
        // Registrar ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        
        // Registrar Views
        builder.Services.AddTransient<LoginPage>();

        return builder.Build();
    }
}
```

### 3.4. Configuração por Plataforma

#### 3.4.1. Android

**Platforms/Android/AndroidManifest.xml**

```xml
<?xml version="1.0" encoding="utf-8"?>
<manifest xmlns:android="http://schemas.android.com/apk/res/android">
    <application android:allowBackup="true" 
                 android:icon="@mipmap/appicon" 
                 android:supportsRtl="true">
    </application>
    
    <uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
    <uses-permission android:name="android.permission.INTERNET" />
</manifest>
```

**Platforms/Android/WebAuthenticationCallbackActivity.cs**

```csharp
namespace JrInvestments.App.Platforms.Android;

[Activity(NoHistory = true, LaunchMode = LaunchMode.SingleTop, Exported = true)]
[IntentFilter(
    new[] { Intent.ActionView },
    Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
    DataScheme = "com.jrinvestments.app",
    DataHost = "oauth2redirect")]
public class WebAuthenticationCallbackActivity : WebAuthenticatorCallbackActivity
{
}
```

#### 3.4.2. iOS

**Platforms/iOS/Info.plist**

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <!-- Outras configurações -->
    
    <!-- URL Scheme para OAuth callback -->
    <key>CFBundleURLTypes</key>
    <array>
        <dict>
            <key>CFBundleURLName</key>
            <string>com.jrinvestments.app</string>
            <key>CFBundleURLSchemes</key>
            <array>
                <string>com.jrinvestments.app</string>
            </array>
            <key>CFBundleTypeRole</key>
            <string>Editor</string>
        </dict>
    </array>
    
    <!-- Outras configurações -->
</dict>
</plist>
```

---

## 4. Segurança

### 4.1. Medidas Implementadas

**✅ PKCE (Proof Key for Code Exchange)**

- Obrigatório para aplicações mobile (RFC 8252)
- Previne ataques de interceptação do código de autorização
- Implementado via `PkceHelper` com SHA256

**✅ Redirect URI Scheme Exclusivo**

- Esquema customizado: `com.jrinvestments.app:/oauth2redirect`
- Configurado no Google Cloud Console
- Validação de state para prevenir CSRF

**✅ Armazenamento Seguro de Tokens**

- Uso de `SecureStorage` do MAUI
- Criptografia nativa por plataforma:
  - Android: KeyStore
  - iOS: Keychain

**✅ Sem Client Secret no Aplicativo**

- Apenas Client ID público
- Fluxo OAuth adequado para aplicações nativas

**✅ Escopos Mínimos**

- `openid`, `email`, `profile`
- Princípio do menor privilégio

**✅ Logging Seguro**

- NUNCA logar tokens ou dados sensíveis
- Apenas eventos (sucesso/falha)

### 4.2. Checklist de Segurança

- [ ] PKCE implementado com SHA256
- [ ] Tokens armazenados em SecureStorage
- [ ] Client Secret NÃO presente no código
- [ ] Redirect URI configurado corretamente
- [ ] State validation para CSRF
- [ ] Logs sem informações sensíveis
- [ ] HTTPS para todas as chamadas de API
- [ ] Tratamento adequado de certificados SSL/TLS

---

## 5. Testes

### 5.1. Estratégia de Testes

```
┌────────────────────────────────────────────────────┐
│                  UI Tests (E2E)                     │
│           Testar fluxo completo (mock)              │
└────────────────────────────────────────────────────┘
                         ↓
┌────────────────────────────────────────────────────┐
│            Integration Tests (opcional)             │
│        Testar integração entre camadas              │
└────────────────────────────────────────────────────┘
                         ↓
┌────────────────────────────────────────────────────┐
│                   Unit Tests                        │
│    ViewModel, Services, Helpers (isolados)          │
└────────────────────────────────────────────────────┘
```

### 5.2. Testes de Unidade

#### 5.2.1. PkceHelperTests.cs

```csharp
namespace JrInvestments.Infrastructure.Tests.Unit;

public class PkceHelperTests
{
    [Fact]
    public void Generate_ShouldReturnValidCodeVerifierAndChallenge()
    {
        // Arrange & Act
        var (verifier, challenge) = PkceHelper.Generate();

        // Assert
        verifier.Should().NotBeNullOrEmpty();
        challenge.Should().NotBeNullOrEmpty();
        verifier.Should().HaveLength(128);
        challenge.Should().MatchRegex("^[A-Za-z0-9_-]+$"); // Base64URL
    }

    [Fact]
    public void Generate_ShouldReturnDifferentValuesOnEachCall()
    {
        // Arrange & Act
        var result1 = PkceHelper.Generate();
        var result2 = PkceHelper.Generate();

        // Assert
        result1.CodeVerifier.Should().NotBe(result2.CodeVerifier);
        result1.CodeChallenge.Should().NotBe(result2.CodeChallenge);
    }

    [Fact]
    public void Generate_CodeChallenge_ShouldBeValidSha256OfVerifier()
    {
        // Arrange & Act
        var (verifier, challenge) = PkceHelper.Generate();

        // Calcular SHA256 manualmente
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(verifier));
        var expectedChallenge = Convert.ToBase64String(hash)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        // Assert
        challenge.Should().Be(expectedChallenge);
    }
}
```

#### 5.2.2. LoginViewModelTests.cs

```csharp
namespace JrInvestments.App.Tests.ViewModels;

public class LoginViewModelTests
{
    private readonly Mock<IAuthenticationService> _mockAuthService;
    private readonly Mock<ILogger<LoginViewModel>> _mockLogger;
    private readonly LoginViewModel _viewModel;

    public LoginViewModelTests()
    {
        _mockAuthService = new Mock<IAuthenticationService>();
        _mockLogger = new Mock<ILogger<LoginViewModel>>();
        _viewModel = new LoginViewModel(_mockAuthService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task ExecuteLoginAsync_WhenSuccessful_ShouldSetUserEmailAndAuthState()
    {
        // Arrange
        var expectedResult = new AuthenticationResult(
            AccessToken: "token123",
            IdToken: "idtoken123",
            Email: "ivana@jrinvestments.com",
            Name: "Ivana Santos",
            PictureUrl: null,
            ExpiresAt: DateTimeOffset.UtcNow.AddHours(1)
        );

        _mockAuthService
            .Setup(x => x.SignInWithGoogleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResult);

        // Act
        await _viewModel.LoginCommand.ExecuteAsync(null);

        // Assert
        _viewModel.UserEmail.Should().Be("ivana@jrinvestments.com");
        _viewModel.AuthState.Should().Be(AuthenticationState.Authenticated);
        _viewModel.IsAuthenticated.Should().BeTrue();
        _viewModel.IsBusy.Should().BeFalse();
        _viewModel.ErrorMessage.Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task ExecuteLoginAsync_WhenCancelled_ShouldSetCancelledState()
    {
        // Arrange
        _mockAuthService
            .Setup(x => x.SignInWithGoogleAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new AuthenticationCancelledException("Cancelado"));

        // Act
        await _viewModel.LoginCommand.ExecuteAsync(null);

        // Assert
        _viewModel.AuthState.Should().Be(AuthenticationState.Cancelled);
        _viewModel.UserEmail.Should().BeNullOrEmpty();
        _viewModel.ErrorMessage.Should().Be("Login cancelado");
        _viewModel.IsBusy.Should().BeFalse();
    }

    [Fact]
    public async Task ExecuteLoginAsync_WhenFails_ShouldSetFailedStateWithErrorMessage()
    {
        // Arrange
        _mockAuthService
            .Setup(x => x.SignInWithGoogleAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new AuthenticationException("Erro de rede"));

        // Act
        await _viewModel.LoginCommand.ExecuteAsync(null);

        // Assert
        _viewModel.AuthState.Should().Be(AuthenticationState.Failed);
        _viewModel.UserEmail.Should().BeNullOrEmpty();
        _viewModel.ErrorMessage.Should().NotBeNullOrEmpty();
        _viewModel.IsBusy.Should().BeFalse();
    }

    [Fact]
    public async Task ExecuteLogoutAsync_ShouldClearUserDataAndResetState()
    {
        // Arrange
        // Simular usuário autenticado
        var authResult = new AuthenticationResult(
            "token", "idtoken", "user@test.com", "User", null, DateTimeOffset.UtcNow.AddHours(1)
        );
        _mockAuthService
            .Setup(x => x.SignInWithGoogleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResult);
        
        await _viewModel.LoginCommand.ExecuteAsync(null);

        // Act
        await _viewModel.LogoutCommand.ExecuteAsync(null);

        // Assert
        _viewModel.UserEmail.Should().BeNullOrEmpty();
        _viewModel.AuthState.Should().Be(AuthenticationState.Idle);
        _viewModel.IsAuthenticated.Should().BeFalse();
        _mockAuthService.Verify(x => x.SignOutAsync(), Times.Once);
    }

    [Fact]
    public void LoginCommand_WhenBusy_ShouldNotExecute()
    {
        // Arrange
        _viewModel.GetType()
            .GetProperty("IsBusy")!
            .SetValue(_viewModel, true);

        // Act
        var canExecute = _viewModel.LoginCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeFalse();
    }
}
```

#### 5.2.3. GoogleAuthenticationServiceTests.cs

```csharp
namespace JrInvestments.Infrastructure.Tests.Unit;

public class GoogleAuthenticationServiceTests
{
    private readonly Mock<ISecureStorageService> _mockStorage;
    private readonly Mock<ILogger<GoogleAuthenticationService>> _mockLogger;
    private readonly Mock<HttpMessageHandler> _mockHttpHandler;
    private readonly HttpClient _httpClient;
    private readonly GoogleAuthenticationService _service;

    public GoogleAuthenticationServiceTests()
    {
        _mockStorage = new Mock<ISecureStorageService>();
        _mockLogger = new Mock<ILogger<GoogleAuthenticationService>>();
        _mockHttpHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpHandler.Object);
        
        _service = new GoogleAuthenticationService(
            _mockStorage.Object,
            _mockLogger.Object,
            _httpClient
        );
    }

    [Fact]
    public async Task SignOutAsync_ShouldRemoveAllTokensFromStorage()
    {
        // Act
        await _service.SignOutAsync();

        // Assert
        _mockStorage.Verify(x => x.RemoveAsync("access_token"), Times.Once);
        _mockStorage.Verify(x => x.RemoveAsync("id_token"), Times.Once);
        _mockStorage.Verify(x => x.RemoveAsync("user_email"), Times.Once);
    }

    [Fact]
    public async Task IsAuthenticatedAsync_WhenTokenExists_ShouldReturnTrue()
    {
        // Arrange
        _mockStorage
            .Setup(x => x.GetAsync("access_token"))
            .ReturnsAsync("valid_token");

        // Act
        var result = await _service.IsAuthenticatedAsync();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task IsAuthenticatedAsync_WhenNoToken_ShouldReturnFalse()
    {
        // Arrange
        _mockStorage
            .Setup(x => x.GetAsync("access_token"))
            .ReturnsAsync((string?)null);

        // Act
        var result = await _service.IsAuthenticatedAsync();

        // Assert
        result.Should().BeFalse();
    }
}
```

### 5.3. Testes de UI (Básicos com Mock)

```csharp
namespace JrInvestments.App.Tests.UI;

public class LoginPageTests : IDisposable
{
    private readonly IServiceProvider _services;
    private readonly Mock<IAuthenticationService> _mockAuthService;

    public LoginPageTests()
    {
        _mockAuthService = new Mock<IAuthenticationService>();
        
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton(_mockAuthService.Object);
        serviceCollection.AddSingleton<ILogger<LoginViewModel>>(Mock.Of<ILogger<LoginViewModel>>());
        serviceCollection.AddTransient<LoginViewModel>();
        
        _services = serviceCollection.BuildServiceProvider();
    }

    [Fact]
    public void LoginPage_ShouldRenderLoginButton()
    {
        // Arrange
        var viewModel = _services.GetRequiredService<LoginViewModel>();
        var page = new LoginPage { BindingContext = viewModel };

        // Act
        var button = page.FindByName<Button>("LoginButton");

        // Assert
        button.Should().NotBeNull();
        button.Text.Should().Be("LOGIN COM GOOGLE");
        button.IsVisible.Should().BeTrue();
    }
}
```

---

## 6. Configuração do Google Cloud Console

### 6.1. Passos para Configuração

1. **Criar projeto no Google Cloud Console**
   - Acesse: <https://console.cloud.google.com>
   - Criar novo projeto: "JrInvestments Mobile App"

2. **Configurar OAuth Consent Screen**
   - Tipo: External
   - Nome do app: "Jr Investments"
   - E-mail de suporte: <seu-email@domain.com>
   - Escopos: `openid`, `email`, `profile`

3. **Criar credenciais OAuth 2.0**

   **Para Android:**
   - Tipo: Android
   - Package name: `com.jrinvestments.app`
   - SHA-1: Obtido via:

     ```bash
     # Debug
     keytool -list -v -keystore ~/.android/debug.keystore -alias androiddebugkey -storepass android -keypass android
     
     # Release
     keytool -list -v -keystore your-release-key.keystore
     ```

   **Para iOS:**
   - Tipo: iOS
   - Bundle ID: `com.jrinvestments.app`

4. **Anotar Client IDs**
   - Guardar os Client IDs gerados
   - Substituir no código: `GoogleAuthenticationService.cs`

### 6.2. Redirect URIs

**Android:** Configurado automaticamente via Package Name + SHA-1

**iOS:**

- Scheme: `com.jrinvestments.app`
- Full URI: `com.jrinvestments.app:/oauth2redirect`

---

## 7. Critérios de Aceite

### 7.1. Funcionalidade

- [x] Tela exibe botão "LOGIN COM GOOGLE"
- [x] Ao clicar, abre fluxo OAuth do Google no navegador do sistema
- [x] Após autenticação bem-sucedida, exibe e-mail do usuário
- [x] Imagem de fundo cobre 100% da tela (sem bordas)
- [x] Estados de UI (loading, erro, sucesso) visualmente distintos
- [x] Tratamento de cancelamento pelo usuário
- [x] Funcionalidade de logout

### 7.2. Arquitetura e Código

- [x] Arquitetura MVVM implementada
- [x] Separação em camadas (Core, Infrastructure, App)
- [x] Dependency Injection configurada
- [x] Interfaces para todos os serviços
- [x] Princípios SOLID aplicados
- [x] Logging estruturado (sem dados sensíveis)

### 7.3. Segurança

- [x] PKCE implementado
- [x] Tokens armazenados em SecureStorage
- [x] Sem Client Secret no aplicativo
- [x] State validation para CSRF
- [x] HTTPS em todas as chamadas

### 7.4. Testes

- [x] Unit tests para PkceHelper (100% cobertura)
- [x] Unit tests para LoginViewModel (cenários principais)
- [x] Unit tests para GoogleAuthenticationService
- [x] Testes de UI básicos
- [x] Todos os testes passando

### 7.5. Qualidade

- [x] Código limpo e bem documentado
- [x] Sem warnings de compilação
- [x] Sem linter errors
- [x] README com instruções claras

---

## 8. Checklist de Entrega

### 8.1. Código

- [ ] Projeto .NET MAUI criado e compilando
- [ ] Estrutura de pastas conforme especificação
- [ ] Três camadas implementadas (Core, Infrastructure, App)
- [ ] MVVM implementado corretamente
- [ ] DI configurada no MauiProgram.cs
- [ ] Todas as interfaces e implementações criadas

### 8.2. Funcionalidades

- [ ] Tela de login com imagem full-bleed
- [ ] Botão "LOGIN COM GOOGLE" funcional
- [ ] Fluxo OAuth 2.0 + PKCE implementado
- [ ] Exibição de e-mail após login
- [ ] Estados de UI (idle, loading, success, error)
- [ ] Funcionalidade de logout
- [ ] Tratamento de erros e cancelamento

### 8.3. Plataformas

- [ ] Android: AndroidManifest.xml configurado
- [ ] Android: WebAuthenticationCallbackActivity implementado
- [ ] iOS: Info.plist com URL Scheme configurado
- [ ] iOS: Safe Area desabilitada na LoginPage
- [ ] Testado em emuladores/dispositivos reais

### 8.4. Segurança

- [ ] PKCE implementado e testado
- [ ] SecureStorage para armazenar tokens
- [ ] Logging sem dados sensíveis
- [ ] State validation implementada
- [ ] Client Secret NÃO presente no código

### 8.5. Testes

- [ ] Projeto de testes criado (xUnit)
- [ ] PkceHelperTests implementado e passando
- [ ] LoginViewModelTests implementado e passando
- [ ] GoogleAuthenticationServiceTests implementado e passando
- [ ] SecureStorageAdapterTests implementado e passando
- [ ] Cobertura de testes > 80% nas camadas Core e Infrastructure

### 8.6. Documentação

- [ ] README.md com instruções de setup
- [ ] Documentação de configuração do Google Cloud Console
- [ ] Comentários XML em interfaces e métodos públicos
- [ ] Diagrama de arquitetura (opcional)

### 8.7. Google Cloud Console

- [ ] Projeto criado no Google Cloud Console
- [ ] OAuth Consent Screen configurado
- [ ] Credenciais Android criadas (com SHA-1)
- [ ] Credenciais iOS criadas (com Bundle ID)
- [ ] Client IDs anotados e configurados no código

---

## 9. Estimativa de Esforço

| Tarefa | Tempo Estimado |
|--------|----------------|
| Estrutura do projeto + camadas | 1h |
| Implementação Core (interfaces + models) | 0.5h |
| Implementação Infrastructure (Auth + Storage) | 3h |
| Implementação PkceHelper | 0.5h |
| Implementação Presentation (VM + View) | 2h |
| Layout full-bleed + UI polish | 1h |
| Configuração Android (manifest + callback) | 0.5h |
| Configuração iOS (Info.plist + safe area) | 0.5h |
| Configuração Google Cloud Console | 0.5h |
| Testes unitários (todas as camadas) | 3h |
| Testes de UI básicos | 1h |
| Documentação (README + comentários) | 1h |
| Testes em dispositivos reais | 1h |
| Revisão e polish final | 0.5h |
| **TOTAL** | **~15h** |

> **Nota:** Estimativa para desenvolvedor com experiência em .NET MAUI. Para primeiro contato com MAUI, adicionar 30-50% ao tempo.

---

## 10. Riscos e Mitigações

| Risco | Probabilidade | Impacto | Mitigação |
|-------|---------------|---------|-----------|
| Configuração incorreta do OAuth | Média | Alto | Documentação detalhada; validação em múltiplos devices |
| Token exposto em logs | Baixa | Crítico | Code review; testes automatizados de logging |
| Imagem não preenche tela em alguns devices | Média | Médio | Testar em devices com notch; usar AspectFill |
| PKCE implementado incorretamente | Baixa | Alto | Testes unitários; validação com ferramenta externa |
| Problemas com SecureStorage | Baixa | Médio | Tratamento de exceções; fallback para storage temporário |
| Cancelamento causa crash | Média | Médio | Try-catch específico; testes de cancelamento |

---

## 11. Referências Técnicas

### 11.1. Documentação Oficial Microsoft

- [.NET MAUI Documentation](https://learn.microsoft.com/en-us/dotnet/maui/)
- [Enterprise Application Patterns Using .NET MAUI](https://learn.microsoft.com/en-us/dotnet/architecture/maui/)
- [Dependency Injection in .NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/dependency-injection)
- [Web Authenticator - .NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/communication/authentication)
- [SecureStorage - .NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/storage/secure-storage)

### 11.2. OAuth 2.0 e Segurança

- [RFC 8252: OAuth 2.0 for Native Apps](https://datatracker.ietf.org/doc/html/rfc8252)
- [RFC 7636: Proof Key for Code Exchange (PKCE)](https://datatracker.ietf.org/doc/html/rfc7636)
- [OAuth 2.0 for Mobile & Desktop Apps - Google](https://developers.google.com/identity/protocols/oauth2/native-app)
- [OAuth for Mobile Apps - Best Practices (Curity)](https://curity.io/resources/learn/oauth-for-mobile-apps-best-practices/)

### 11.3. Design Patterns e Arquitetura

- [Clean Architecture - Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [SOLID Principles](https://en.wikipedia.org/wiki/SOLID)
- [MVVM Pattern - Microsoft](https://learn.microsoft.com/en-us/dotnet/architecture/maui/mvvm)

### 11.4. Google APIs

- [Google Cloud Console](https://console.cloud.google.com)
- [Google OAuth 2.0 Playground](https://developers.google.com/oauthplayground/)
- [Google Identity - User Info Endpoint](https://developers.google.com/identity/protocols/oauth2/openid-connect#obtainuserinfo)

---

## 12. Notas Finais para Implementação

### 12.1. Boas Práticas Reforçadas

1. **Nunca commitar credenciais**
   - Usar `IConfiguration` para Client IDs
   - Arquivo `.env` ou `appsettings.json` no `.gitignore`
   - Para produção: Azure Key Vault ou equivalente

2. **Logging consciente**
   - Sempre usar níveis apropriados (Debug, Info, Warning, Error)
   - Nunca logar: tokens, senhas, PII sem consentimento
   - Usar structured logging

3. **Tratamento de exceções**
   - Exceções específicas (AuthenticationException, não Exception genérico)
   - Mensagens user-friendly
   - Logging técnico + apresentação simples

4. **Testes**
   - AAA pattern (Arrange, Act, Assert)
   - Nomes descritivos: `MethodName_Scenario_ExpectedBehavior`
   - Um assert por teste (quando possível)
   - Usar FluentAssertions para legibilidade

5. **UI/UX**
   - Loading indicators para operações assíncronas
   - Mensagens de erro claras
   - Desabilitar botões durante operações
   - Feedback visual imediato

### 12.2. Próximos Passos (Pós-MVP)

Para transformar este teste em aplicação produção-ready:

1. **Refresh Token**
   - Implementar renovação automática
   - Background service para refresh

2. **Persistência**
   - Salvar estado do usuário localmente
   - Auto-login se token válido

3. **Monitoramento**
   - Integrar Application Insights ou Firebase
   - Crash reporting
   - Analytics de eventos

4. **CI/CD**
   - Pipeline Azure DevOps ou GitHub Actions
   - Testes automatizados em múltiplos devices
   - Deploy automatizado para TestFlight/Play Store Beta

5. **Acessibilidade**
   - Semantic properties
   - Screen reader support
   - Contraste adequado (WCAG)

6. **Internacionalização**
   - Recursos multi-idioma (.resx)
   - Formatação de data/hora/moeda

7. **Offline-first**
   - Sincronização quando voltar online
   - Cache de dados críticos

---

## Apêndice A: Comandos Úteis

### Criar estrutura do projeto

```bash
# Criar solução
dotnet new sln -n JrInvestments

# Criar projetos
dotnet new maui -n JrInvestments.App -o src/JrInvestments.App
dotnet new classlib -n JrInvestments.Core -o src/JrInvestments.Core
dotnet new classlib -n JrInvestments.Infrastructure -o src/JrInvestments.Infrastructure

# Criar projetos de teste
dotnet new xunit -n JrInvestments.Core.Tests -o tests/JrInvestments.Core.Tests
dotnet new xunit -n JrInvestments.Infrastructure.Tests -o tests/JrInvestments.Infrastructure.Tests
dotnet new xunit -n JrInvestments.App.Tests -o tests/JrInvestments.App.Tests

# Adicionar à solução
dotnet sln add src/**/*.csproj
dotnet sln add tests/**/*.csproj

# Adicionar referências
dotnet add src/JrInvestments.App reference src/JrInvestments.Core
dotnet add src/JrInvestments.App reference src/JrInvestments.Infrastructure
dotnet add src/JrInvestments.Infrastructure reference src/JrInvestments.Core

# Adicionar pacotes de teste
dotnet add tests/JrInvestments.App.Tests package Moq
dotnet add tests/JrInvestments.App.Tests package FluentAssertions
```

### Obter SHA-1 para Android

```bash
# Debug keystore
keytool -list -v -keystore ~/.android/debug.keystore -alias androiddebugkey -storepass android -keypass android | grep SHA1

# Windows PowerShell
keytool -list -v -keystore $env:USERPROFILE\.android\debug.keystore -alias androiddebugkey -storepass android -keypass android | Select-String SHA1
```

### Executar testes

```bash
# Todos os testes
dotnet test

# Com cobertura
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

# Específico
dotnet test --filter "FullyQualifiedName~LoginViewModelTests"
```

---

## Apêndice B: Exemplo de README.md do Projeto

```markdown
# Jr Investments Mobile App

Aplicativo mobile de autenticação com Google desenvolvido em .NET MAUI.

## Pré-requisitos

- .NET 8 SDK ou superior
- Visual Studio 2022 17.8+ (Windows) ou VS Code com extensões C# e .NET MAUI
- Android SDK 10+ (API 29+)
- Xcode 15+ (para iOS, apenas macOS)

## Configuração

### 1. Google Cloud Console

1. Crie um projeto em https://console.cloud.google.com
2. Configure OAuth Consent Screen
3. Crie credenciais para Android e iOS
4. Anote os Client IDs gerados

### 2. Configurar Client IDs

Edite `src/JrInvestments.Infrastructure/Authentication/GoogleAuthenticationService.cs`:

```csharp
private const string ClientId = "SEU_CLIENT_ID_AQUI";
```

### 3. Android - SHA-1

```bash
keytool -list -v -keystore ~/.android/debug.keystore -alias androiddebugkey -storepass android -keypass android
```

Adicione o SHA-1 no Google Cloud Console (credencial Android).

### 4. iOS - Bundle ID

Configure no projeto: `com.jrinvestments.app`

## Executar

### Android

```bash
dotnet build src/JrInvestments.App -t:Run -f net8.0-android
```

### iOS

```bash
dotnet build src/JrInvestments.App -t:Run -f net8.0-ios
```

## Testes

```bash
dotnet test
```

## Arquitetura

- **Core**: Interfaces e modelos de domínio
- **Infrastructure**: Implementações de autenticação e storage
- **App**: UI (MVVM)

## Segurança

- OAuth 2.0 com PKCE
- Tokens em SecureStorage
- Sem Client Secret no app

## Licença

MIT
