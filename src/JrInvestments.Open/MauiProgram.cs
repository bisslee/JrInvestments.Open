using Microsoft.Extensions.Logging;
using JrInvestments.Core.Abstractions;
using JrInvestments.Infrastructure.Authentication;
using JrInvestments.Infrastructure.Storage;
using JrInvestments.Open.ViewModels;
using JrInvestments.Open.Views;

namespace JrInvestments.Open;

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

        // === Dependency Injection ===
        
        // Serviços da camada Infrastructure
        builder.Services.AddSingleton<ISecureStorageService, SecureStorageAdapter>();
        
        // Serviço de Autenticação (específico por plataforma)
#if ANDROID
        builder.Services.AddSingleton<IAuthenticationService, Platforms.Android.GoogleNativeAuthService>();
#else
        // Para outras plataformas, usa WebAuthenticator
        builder.Services.AddHttpClient<IAuthenticationService, GoogleAuthenticationService>();
#endif
        
        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        
        // Views
        builder.Services.AddTransient<LoginPage>();

        return builder.Build();
    }
}

