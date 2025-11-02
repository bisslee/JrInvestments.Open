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

