using obrazo.Services;
using Obrazo.Tests.Helpers;

namespace Obrazo.Tests;

public class UserServiceTests
{
    [Fact]
    public async Task GetById_DeveLancarExcecao_QuandoIdInvalido()
    {
        using var database = new SQLTestDatabase();

        var service = new UserMediaService(database.Context);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.GetById(999, 1)
        );
    }
}
