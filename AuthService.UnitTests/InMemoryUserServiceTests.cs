using AuthService.Services;
using Microsoft.Extensions.Configuration;

namespace AuthService.UnitTests;

public class InMemoryUserServiceTests
{
    private static InMemoryUserService CreateService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Auth:DemoUser:Username"] = "Admin",
                ["Auth:DemoUser:Password"] = "Admin#2026",
            })
            .Build();

        return new InMemoryUserService(configuration);
    }

    [Fact]
    public void ValidateCredentialsAcceptsUsernameInAnyCase()
    {
        var user = CreateService().ValidateCredentials("aDMIN", "Admin#2026");

        Assert.NotNull(user);
        Assert.Equal("Admin", user.Username);
    }

    [Fact]
    public void ValidateCredentialsStillRejectsPasswordWithWrongCase()
    {
        var user = CreateService().ValidateCredentials("Admin", "admin#2026");

        Assert.Null(user);
    }
}
