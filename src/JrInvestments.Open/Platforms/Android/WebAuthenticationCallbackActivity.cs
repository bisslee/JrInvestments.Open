using Android.App;
using Android.Content.PM;
using Microsoft.Maui.Authentication;

namespace JrInvestments.Open;

/// <summary>
/// Activity de callback para autenticação OAuth com localhost redirect
/// </summary>
[Activity(NoHistory = true, LaunchMode = LaunchMode.SingleTop, Exported = true)]
public class WebAuthenticationCallbackActivity : WebAuthenticatorCallbackActivity
{
}

