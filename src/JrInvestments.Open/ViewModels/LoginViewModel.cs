namespace JrInvestments.Open.ViewModels;

using JrInvestments.Core.Abstractions;
using JrInvestments.Core.Exceptions;
using JrInvestments.Core.Models;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Mvvm.Input;

/// <summary>
/// ViewModel para a tela de login
/// </summary>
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
                
                // Atualizar CanExecute dos comandos
                LoginCommand.NotifyCanExecuteChanged();
                LogoutCommand.NotifyCanExecuteChanged();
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
            // Recuperar email do storage se necessário
            _logger.LogInformation("Sessão autenticada detectada");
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

