using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;

namespace JrInvestments.Open
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        // Código de requisição para Google Sign-In
        public const int GoogleSignInRequestCode = 9001;

        // Callback para resultado de autenticação
        public static Action<int, Result, Intent?>? AuthResultCallback;

        protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
        {
            base.OnActivityResult(requestCode, resultCode, data);

            // Notificar serviço de autenticação
            AuthResultCallback?.Invoke(requestCode, resultCode, data);
        }
    }
}
