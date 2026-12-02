using System.Data;
using System.Security.Authentication;
using Microsoft.EntityFrameworkCore;
using obrazo.DTO;
using obrazo.Models.Entities;
using obrazo.Services;
using Obrazo.Tests.Helpers;

namespace Obrazo.Tests;

public class UserServiceTests
{
    [Fact]
    public async Task GetById_DeveLancarExcecao_QuandoIdInvalido()
    {
        using var database = new SQLTestDatabase();

        var service = new UserService(database.Context);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.GetById(999)
        );
    }

    [Fact]
    public async Task GetById_DeveRetornarUser_QuandoIdValido()
    {
        using var database = new SQLTestDatabase();
        var user = new User();
        database.Context.Users.Add(user);
        await database.Context.SaveChangesAsync();
        var service = new UserService(database.Context);
        var testUser = await service.GetById(user.Id);
        Assert.Equal(user.Id, testUser.Id);
    }

    [Fact]
    public async Task Create_DeveRetornarUser_QuandoTudoValido()
    {
        using var database = new SQLTestDatabase();
        var register = new RegisterRequest()
        {
            Name = "Teste",
            Password = "Senha123"
        };
        var service = new UserService(database.Context);
        var createdUser = await service.Create(register);
        var savedUser = await database.Context.Users.FirstOrDefaultAsync(u => u.Name == createdUser.Name);
        Assert.NotNull(savedUser);
        Assert.Equal(register.Name, savedUser.Name);
        Assert.NotEqual(register.Password, savedUser.PasswordHash);
    }

    [Fact]
    public async Task Create_DeveRetornarException_QuandoNomeInvalido()
    {
        using var database = new SQLTestDatabase();
        var register = new RegisterRequest()
        {
            Name = "",
            Password = "Senha123"
        };
        var service = new UserService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Create(register)
        );
    }


    [Fact]
    public async Task Create_DeveRetornarException_QuandoNomeDuplicado()
    {
        using var database = new SQLTestDatabase();
        var register = new RegisterRequest()
        {
            Name = "Teste",
            Password = "Senha123"
        };
        var user = new User()
        {
            Name = "Teste",
            PasswordHash = "Senha123"
        };
        database.Context.Users.Add(user);
        await database.Context.SaveChangesAsync();
        var service = new UserService(database.Context);
        await Assert.ThrowsAsync<DuplicateNameException>(
            () => service.Create(register)
        );
    }

    [Fact]
    public async Task ChangePassword_DeveRetornarException_QuandoIdInvalido()
    {
        using var database = new SQLTestDatabase();
        var newPass = new ChangePasswordRequest()
        {
            NewPassword = "Teste1234"
        };
        var service = new UserService(database.Context);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.ChangePassword(9, newPass)
        );
    }

    [Fact]
    public async Task ChangePassword_DeveRetornarException_QuandoSenhaIncorreta()
    {
        using var database = new SQLTestDatabase();
        var user = new User()
        {
            Name = "Teste",
            PasswordHash = PasswordService.HashPassword("Senha123")
        };
        database.Context.Users.Add(user);
        await database.Context.SaveChangesAsync();
        var dataUser = await database.Context.Users.FirstOrDefaultAsync(x => x.Name == user.Name);
        var newPass = new ChangePasswordRequest()
        {
            NewPassword = "Teste1234",
            OldPassword = "Senha"
        };
        var service = new UserService(database.Context);
        Assert.NotNull(dataUser);
        string originalHash = dataUser.PasswordHash;
        await Assert.ThrowsAsync<InvalidCredentialException>(
            () => service.ChangePassword(dataUser.Id, newPass)
        );
        Assert.Equal(originalHash, user.PasswordHash);
    }

    [Theory]
    [InlineData("A")]
    [InlineData("Ab1")]
    [InlineData("12345")]
    public async Task ChangePassword_DeveRetornarException_QuandoSenhaInvalida(string senha)
    {
        using var database = new SQLTestDatabase();

        var user = new User()
        {
            Name = "Teste",
            PasswordHash = PasswordService.HashPassword("Senha123")
        };

        database.Context.Users.Add(user);
        await database.Context.SaveChangesAsync();

        var originalHash = user.PasswordHash;

        var newPass = new ChangePasswordRequest()
        {
            NewPassword = senha,
            OldPassword = "Senha123"
        };

        var service = new UserService(database.Context);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.ChangePassword(user.Id, newPass)
        );

        Assert.Equal(originalHash, user.PasswordHash);
    }

    [Fact]
    public async Task ChangePassword_DeveRetornarTrue_QuandoSenhaValida()
    {
        using var database = new SQLTestDatabase();

        var user = new User()
        {
            Name = "Teste",
            PasswordHash = PasswordService.HashPassword("Senha123")
        };

        database.Context.Users.Add(user);
        await database.Context.SaveChangesAsync();

        var originalHash = user.PasswordHash;

        var newPass = new ChangePasswordRequest()
        {
            NewPassword = "Teste1234",
            OldPassword = "Senha123"
        };

        var service = new UserService(database.Context);

        Assert.True(await service.ChangePassword(user.Id, newPass));

        Assert.NotEqual(originalHash, user.PasswordHash);
        Assert.NotEqual(newPass.NewPassword, user.PasswordHash);
    }


    [Fact]
    public async Task Create_DeveRetornarException_QuandoSenhaNula()
    {
        using var database = new SQLTestDatabase();
        var register = new RegisterRequest()
        {
            Name = "Teste",
        };
        var service = new UserService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Create(register)
        );
    }

    [Fact]
    public async Task Create_DeveRetornarException_QuandoSenhaEmBranco()
    {
        using var database = new SQLTestDatabase();
        var register = new RegisterRequest()
        {
            Name = "Teste",
            Password = ""
        };
        var service = new UserService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Create(register)
        );
    }

    [Theory]
    [InlineData("A")]
    [InlineData("Ab1")]
    [InlineData("12345")]
    public async Task Create_DeveRetornarException_QuandoSenhaInvalida(string password)
    {
        using var database = new SQLTestDatabase();
        var register = new RegisterRequest()
        {
            Name = "Teste",
            Password = password
        };
        var service = new UserService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Create(register)
        );
    }

    [Fact]
    public async Task Delete_DeveRetornarTrue_QuandoIdValido()
    {
        using var database = new SQLTestDatabase();
        var user = new User();
        database.Context.Users.Add(user);
        await database.Context.SaveChangesAsync();
        var service = new UserService(database.Context);
        Assert.True(await service.Delete(user.Id));
        Assert.Null(await database.Context.Users.FindAsync(user.Id));
    }

    [Fact]
    public async Task Delete_DeveLancarExcecao_QuandoIdInvalido()
    {
        using var database = new SQLTestDatabase();

        var service = new UserService(database.Context);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.Delete(999)
        );
    }
}
