using System.ComponentModel;
using System.Data;
using Microsoft.EntityFrameworkCore;
using obrazo.Models.Entities;
using obrazo.Models.Enum;
using obrazo.Services;
using Obrazo.Tests.Helpers;

namespace Obrazo.Tests;

public class MediaServiceTests
{
    private static readonly MediaType ValidType = Enum.GetValues(typeof(MediaType)).Cast<MediaType>().First();
    private static readonly MediaType InvalidType = (MediaType)999;

    [Fact]
    public async Task GetById_DeveLancarExcecao_QuandoIdInvalido()
    {
        using var database = new SQLTestDatabase();
        var service = new MediaService(database.Context);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.GetById(999)
        );
    }

    [Fact]
    public async Task GetById_DeveRetornarMedia_QuandoIdValido()
    {
        using var database = new SQLTestDatabase();
        var media = new Media { Name = "Teste", Type = ValidType };
        database.Context.Medias.Add(media);
        await database.Context.SaveChangesAsync();
        var service = new MediaService(database.Context);
        var found = await service.GetById(media.Id);
        Assert.Equal(media.Id, found.Id);
    }

    [Fact]
    public async Task GetByType_DeveLancarExcecao_QuandoTipoInvalido()
    {
        using var database = new SQLTestDatabase();
        var service = new MediaService(database.Context);
        await Assert.ThrowsAsync<InvalidEnumArgumentException>(
            () => service.GetByType((int)InvalidType)
        );
    }

    [Fact]
    public async Task GetByType_DeveLancarExcecao_QuandoNaoHaMidiaDoTipo()
    {
        using var database = new SQLTestDatabase();
        var service = new MediaService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetByType((int)ValidType)
        );
    }

    [Fact]
    public async Task GetByType_DeveRetornarLista_QuandoExisteMidiaDoTipo()
    {
        using var database = new SQLTestDatabase();
        var media = new Media { Name = "Teste", Type = ValidType };
        database.Context.Medias.Add(media);
        await database.Context.SaveChangesAsync();
        var service = new MediaService(database.Context);
        var list = await service.GetByType((int)ValidType);
        Assert.Single(list);
        Assert.Equal(media.Id, list[0].Id);
    }


    [Fact]
    public async Task Search_DeveLancarExcecao_QuandoNenhumResultado()
    {
        using var database = new SQLTestDatabase();
        var service = new MediaService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Search("inexistente", null)
        );
    }

    [Fact]
    public async Task Search_DeveLancarExcecao_QuandoTipoInvalido()
    {
        using var database = new SQLTestDatabase();
        var service = new MediaService(database.Context);
        await Assert.ThrowsAsync<InvalidEnumArgumentException>(
            () => service.Search(null, (int)InvalidType)
        );
    }

    [Fact]
    public async Task Search_DeveRetornarLista_QuandoExisteResultado()
    {
        using var database = new SQLTestDatabase();
        database.Context.Medias.Add(new Media { Name = "Teste", Type = ValidType });
        await database.Context.SaveChangesAsync();
        var service = new MediaService(database.Context);
        var list = await service.Search("Teste", null);
        Assert.Single(list);
        Assert.Equal("Teste", list[0].Name);
    }

    [Fact]
    public async Task Create_DeveRetornarMedia_QuandoTudoValido()
    {
        using var database = new SQLTestDatabase();
        var media = new Media { Name = "Teste", Type = ValidType };
        var service = new MediaService(database.Context);
        var created = await service.Create(media);
        var saved = await database.Context.Medias.FirstOrDefaultAsync(m => m.Name == created.Name);
        Assert.NotNull(saved);
        Assert.Equal(media.Name, saved.Name);
        Assert.Equal(media.Type, saved.Type);
    }

    [Fact]
    public async Task Create_DeveLancarExcecao_QuandoNomeVazio()
    {
        using var database = new SQLTestDatabase();
        var media = new Media { Name = "", Type = ValidType };
        var service = new MediaService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Create(media)
        );
    }

    [Fact]
    public async Task Create_DeveLancarExcecao_QuandoTipoInvalido()
    {
        using var database = new SQLTestDatabase();
        var media = new Media { Name = "Teste", Type = InvalidType };
        var service = new MediaService(database.Context);
        await Assert.ThrowsAsync<InvalidEnumArgumentException>(
            () => service.Create(media)
        );
    }

    [Fact]
    public async Task Create_DeveLancarExcecao_QuandoMidiaDuplicada()
    {
        using var database = new SQLTestDatabase();
        database.Context.Medias.Add(new Media { Name = "Teste", Type = ValidType });
        await database.Context.SaveChangesAsync();
        var service = new MediaService(database.Context);
        var media = new Media { Name = "Teste", Type = ValidType };
        await Assert.ThrowsAsync<DuplicateNameException>(
            () => service.Create(media)
        );
    }

    [Fact]
    public async Task Update_DeveLancarExcecao_QuandoIdInvalido()
    {
        using var database = new SQLTestDatabase();
        var service = new MediaService(database.Context);
        var updated = new Media { Name = "Teste", Type = ValidType };
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.Update(999, updated)
        );
    }

    [Fact]
    public async Task Update_DeveLancarExcecao_QuandoNomeVazio()
    {
        using var database = new SQLTestDatabase();
        var media = new Media { Name = "Teste", Type = ValidType };
        database.Context.Medias.Add(media);
        await database.Context.SaveChangesAsync();
        var service = new MediaService(database.Context);
        var updated = new Media { Name = "", Type = ValidType };
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => service.Update(media.Id, updated)
        );
    }

    [Fact]
    public async Task Update_DeveLancarExcecao_QuandoTipoInvalido()
    {
        using var database = new SQLTestDatabase();
        var media = new Media { Name = "Teste", Type = ValidType };
        database.Context.Medias.Add(media);
        await database.Context.SaveChangesAsync();
        var service = new MediaService(database.Context);
        var updated = new Media { Name = "Teste", Type = InvalidType };
        await Assert.ThrowsAsync<InvalidEnumArgumentException>(
            () => service.Update(media.Id, updated)
        );
    }

    [Fact]
    public async Task Update_DeveLancarExcecao_QuandoMidiaDuplicada()
    {
        using var database = new SQLTestDatabase();
        var media1 = new Media { Name = "Teste", Type = ValidType };
        var media2 = new Media { Name = "Teste2", Type = ValidType };
        database.Context.Medias.AddRange(media1, media2);
        await database.Context.SaveChangesAsync();
        var service = new MediaService(database.Context);
        var updated = new Media { Name = "Teste", Type = ValidType };
        await Assert.ThrowsAsync<DuplicateNameException>(
            () => service.Update(media2.Id, updated)
        );
    }

    [Fact]
    public async Task Update_DeveRetornarTrue_QuandoTudoValido()
    {
        using var database = new SQLTestDatabase();
        var media = new Media { Name = "Teste", Type = ValidType };
        database.Context.Medias.Add(media);
        await database.Context.SaveChangesAsync();
        var service = new MediaService(database.Context);
        var updated = new Media { Name = "Teste2", Type = ValidType };
        Assert.True(await service.Update(media.Id, updated));
        var saved = await database.Context.Medias.FindAsync(media.Id);
        Assert.NotNull(saved);
        Assert.Equal("Teste2", saved.Name);
    }

    [Fact]
    public async Task Delete_DeveRetornarTrue_QuandoIdValido()
    {
        using var database = new SQLTestDatabase();
        var media = new Media { Name = "Teste", Type = ValidType };
        database.Context.Medias.Add(media);
        await database.Context.SaveChangesAsync();
        var service = new MediaService(database.Context);
        Assert.True(await service.Delete(media.Id));
        Assert.Null(await database.Context.Medias.FindAsync(media.Id));
    }

    [Fact]
    public async Task Delete_DeveLancarExcecao_QuandoIdInvalido()
    {
        using var database = new SQLTestDatabase();
        var service = new MediaService(database.Context);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.Delete(999)
        );
    }
}