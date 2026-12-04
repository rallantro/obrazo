using obrazo.Services;

namespace Obrazo.Tests;

public class PasswordServiceTests
{
    [Fact]
    public void HashPassword_DeveRetornarHashDiferenteDaSenhaOriginal()
    {
        const string password = "Senha123";

        var hash = PasswordService.HashPassword(password);

        Assert.NotEqual(password, hash);
        Assert.False(string.IsNullOrWhiteSpace(hash));
    }

    [Fact]
    public void HashPassword_DeveGerarHashesDiferentes_ParaMesmaSenha()
    {
        const string password = "Senha123";

        var hash1 = PasswordService.HashPassword(password);
        var hash2 = PasswordService.HashPassword(password);

        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void VerifyPassword_DeveRetornarTrue_QuandoSenhaCorreta()
    {
        const string password = "Senha123";
        var hash = PasswordService.HashPassword(password);

        var result = PasswordService.VerifyPassword(password, hash);

        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_DeveRetornarFalse_QuandoSenhaIncorreta()
    {
        var hash = PasswordService.HashPassword("Senha123");

        var result = PasswordService.VerifyPassword("SenhaErrada123", hash);

        Assert.False(result);
    }
}