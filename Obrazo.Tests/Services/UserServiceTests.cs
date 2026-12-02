using System.Data;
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
