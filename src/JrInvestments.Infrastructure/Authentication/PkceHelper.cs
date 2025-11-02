namespace JrInvestments.Infrastructure.Authentication;

using System.Security.Cryptography;
using System.Text;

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

