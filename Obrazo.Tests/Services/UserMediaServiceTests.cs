using System.ComponentModel;
using System.Data;
using Microsoft.EntityFrameworkCore;
using obrazo.Models.Entities;
using obrazo.Models.Enum;
using obrazo.Services;
using Obrazo.Tests.Helpers;

namespace Obrazo.Tests;

public class UserMediaServiceTests
{
    private static readonly MediaType ValidMediaType = Enum.GetValues(typeof(MediaType)).Cast<MediaType>().First();
    private static readonly MediaType InvalidMediaType = (MediaType)999;
    private static readonly MediaStatus ValidStatus = Enum.GetValues(typeof(MediaStatus)).Cast<MediaStatus>().First();
    private static readonly MediaStatus InvalidStatus = (MediaStatus)999;


    private static async Task<User> SeedUser(SQLTestDatabase database, string name = "User")
    {
        var user = new User { Name = name, PasswordHash = "hash" };
        database.Context.Users.Add(user);
        await database.Context.SaveChangesAsync();
        return user;
    }

    private static async Task<Media> SeedMedia(SQLTestDatabase database, string name = "Teste")
    {
        var media = new Media { Name = name, Type = ValidMediaType };
        database.Context.Medias.Add(media);
        await database.Context.SaveChangesAsync();
        return media;
    }

    private static UserMedia BuildValidUserMedia(int userId, int mediaId) => new()
    {
        UserId = userId,
        MediaId = mediaId,
        Status = ValidStatus,
        Nota = 3,
        DataAssistiu = DateTime.Today
    };

    [Fact]
    public async Task GetById_DeveLancarExcecao_QuandoIdInvalido()
    {
        using var database = new SQLTestDatabase();
        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.GetById(999, 1)
        );
    }

    [Fact]
    public async Task GetById_DeveLancarExcecao_QuandoUserNaoEhDono()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        database.Context.UserMedias.Add(userMedia);
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.GetById(userMedia.Id, user.Id + 999)
        );
    }

    [Fact]
    public async Task GetById_DeveRetornarUserMedia_QuandoIdValido()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        database.Context.UserMedias.Add(userMedia);
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var found = await service.GetById(userMedia.Id, user.Id);

        Assert.Equal(userMedia.Id, found.Id);
        Assert.NotNull(found.Media);
        Assert.Equal(media.Id, found.Media.Id);
    }

    [Fact]
    public async Task GetByUser_DeveLancarExcecao_QuandoNaoHaMidias()
    {
        using var database = new SQLTestDatabase();
        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetByUser(1)
        );
    }

    [Fact]
    public async Task GetByUser_DeveRetornarLista_QuandoExisteMidia()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        database.Context.UserMedias.Add(BuildValidUserMedia(user.Id, media.Id));
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var list = await service.GetByUser(user.Id);

        Assert.Single(list);
        Assert.NotNull(list[0].Media);
    }

    [Fact]
    public async Task GetByStatus_DeveLancarExcecao_QuandoNaoHaMidiasDoStatus()
    {
        using var database = new SQLTestDatabase();
        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetByStatus(1, (int)ValidStatus)
        );
    }

    [Fact]
    public async Task GetByStatus_DeveRetornarLista_QuandoExisteMidiaDoStatus()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        database.Context.UserMedias.Add(BuildValidUserMedia(user.Id, media.Id));
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var list = await service.GetByStatus(user.Id, (int)ValidStatus);

        Assert.Single(list);
        Assert.Equal(ValidStatus, list[0].Status);
    }

    [Fact]
    public async Task GetByType_DeveLancarExcecao_QuandoNaoHaMidiasDoTipo()
    {
        using var database = new SQLTestDatabase();
        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetByType(1, (int)ValidMediaType)
        );
    }

    [Fact]
    public async Task GetByType_DeveRetornarLista_QuandoExisteMidiaDoTipo()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        database.Context.UserMedias.Add(BuildValidUserMedia(user.Id, media.Id));
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var list = await service.GetByType(user.Id, (int)ValidMediaType);
        Assert.Single(list);
        Assert.Equal(ValidMediaType, list[0].Media.Type);
    }

    [Fact]
    public async Task Search_DeveLancarExcecao_QuandoNenhumResultado()
    {
        using var database = new SQLTestDatabase();
        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Search(1, "inexistente", null)
        );
    }

    [Fact]
    public async Task Search_DeveLancarExcecao_QuandoTipoInvalido()
    {
        using var database = new SQLTestDatabase();
        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<InvalidEnumArgumentException>(
            () => service.Search(1, null, (int)InvalidMediaType)
        );
    }

    [Fact]
    public async Task Search_DeveRetornarLista_QuandoExisteResultado()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database, "Teste");
        database.Context.UserMedias.Add(BuildValidUserMedia(user.Id, media.Id));
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var list = await service.Search(user.Id, "Teste", null);

        Assert.Single(list);
        Assert.Equal("Teste", list[0].Media.Name);
    }

    [Fact]
    public async Task Create_DeveRetornarUserMedia_QuandoTudoValido()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);

        var service = new UserMediaService(database.Context);
        var created = await service.Create(BuildValidUserMedia(user.Id, media.Id), user.Id);

        var saved = await database.Context.UserMedias.FirstOrDefaultAsync(um => um.Id == created.Id);
        Assert.NotNull(saved);
        Assert.Equal(media.Id, saved.MediaId);
        Assert.Equal(user.Id, saved.UserId);
    }

    [Fact]
    public async Task Create_DeveLancarExcecao_QuandoMediaNaoExiste()
    {
        using var database = new SQLTestDatabase();
        var service = new UserMediaService(database.Context);
        var userMedia = BuildValidUserMedia(1, 9999);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.Create(userMedia, 1)
        );
    }

    [Fact]
    public async Task Create_DeveLancarExcecao_QuandoMidiaDuplicada()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        database.Context.UserMedias.Add(BuildValidUserMedia(user.Id, media.Id));
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        await Assert.ThrowsAsync<DuplicateNameException>(
            () => service.Create(userMedia, user.Id)
        );
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public async Task Create_DeveLancarExcecao_QuandoNotaInvalida(int nota)
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);

        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        userMedia.Nota = nota;

        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Create(userMedia, user.Id)
        );
    }

    [Fact]
    public async Task Create_DeveLancarExcecao_QuandoStatusInvalido()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);

        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        userMedia.Status = InvalidStatus;

        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Create(userMedia, user.Id)
        );
    }

    [Fact]
    public async Task Create_DeveLancarExcecao_QuandoDataNoFuturo()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);

        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        userMedia.DataAssistiu = DateTime.Today.AddDays(1);

        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Create(userMedia, user.Id)
        );
    }

    [Fact]
    public async Task Update_DeveLancarExcecao_QuandoIdInvalido()
    {
        using var database = new SQLTestDatabase();
        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.Update(999, BuildValidUserMedia(1, 1), 1)
        );
    }

    [Fact]
    public async Task Update_DeveLancarExcecao_QuandoUserNaoEhDono()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        database.Context.UserMedias.Add(userMedia);
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var updated = BuildValidUserMedia(user.Id, media.Id);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.Update(userMedia.Id, updated, user.Id + 999)
        );
    }

    [Fact]
    public async Task Update_DeveLancarExcecao_QuandoStatusInvalido()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        database.Context.UserMedias.Add(userMedia);
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var updated = BuildValidUserMedia(user.Id, media.Id);
        updated.Status = InvalidStatus;
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Update(userMedia.Id, updated, user.Id)
        );
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public async Task Update_DeveLancarExcecao_QuandoNotaInvalida(int nota)
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        database.Context.UserMedias.Add(userMedia);
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var updated = BuildValidUserMedia(user.Id, media.Id);
        updated.Nota = nota;
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Update(userMedia.Id, updated, user.Id)
        );
    }

    [Fact]
    public async Task Update_DeveLancarExcecao_QuandoDataNoFuturo()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        database.Context.UserMedias.Add(userMedia);
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var updated = BuildValidUserMedia(user.Id, media.Id);
        updated.DataAssistiu = DateTime.Today.AddDays(1);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.Update(userMedia.Id, updated, user.Id)
        );
    }

    [Fact]
    public async Task Update_DeveRetornarTrue_QuandoTudoValido()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        database.Context.UserMedias.Add(userMedia);
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        var updated = new UserMedia
        {
            Nota = 5,
            Opiniao = "Muito bom",
            Status = ValidStatus,
            DataAssistiu = DateTime.Today.AddDays(-1)
        };

        Assert.True(await service.Update(userMedia.Id, updated, user.Id));

        var saved = await database.Context.UserMedias.FindAsync(userMedia.Id);
        Assert.NotNull(saved);
        Assert.Equal(updated.Nota, saved.Nota);
        Assert.Equal(updated.Opiniao, saved.Opiniao);
        Assert.Equal(updated.Status, saved.Status);
        Assert.Equal(updated.DataAssistiu, saved.DataAssistiu);
    }

    [Fact]
    public async Task Delete_DeveRetornarTrue_QuandoIdValido()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        database.Context.UserMedias.Add(userMedia);
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        Assert.True(await service.Delete(userMedia.Id, user.Id));
        Assert.Null(await database.Context.UserMedias.FindAsync(userMedia.Id));
    }

    [Fact]
    public async Task Delete_DeveLancarExcecao_QuandoIdInvalido()
    {
        using var database = new SQLTestDatabase();
        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.Delete(999, 1)
        );
    }

    [Fact]
    public async Task Delete_DeveLancarExcecao_QuandoUserNaoEhDono()
    {
        using var database = new SQLTestDatabase();
        var user = await SeedUser(database);
        var media = await SeedMedia(database);
        var userMedia = BuildValidUserMedia(user.Id, media.Id);
        database.Context.UserMedias.Add(userMedia);
        await database.Context.SaveChangesAsync();

        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.Delete(userMedia.Id, user.Id + 999)
        );
    }
}