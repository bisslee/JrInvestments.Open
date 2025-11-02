namespace JrInvestments.Core.Models;

/// <summary>
/// Informações básicas do usuário
/// </summary>
public record UserInfo(
    string Email,
    string? Name = null,
    string? PictureUrl = null
);

