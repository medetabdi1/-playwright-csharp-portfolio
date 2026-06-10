using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightCSharpPortfolio.Utils;

namespace PlaywrightCSharpPortfolio.Tests.Api;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class UsersApiTests : PlaywrightTest
{
    [Test]
    public async Task GetUsers_ShouldReturn200WithData()
    {
        await using var request = await Playwright.APIRequest.NewContextAsync();
        var response = await request.GetAsync($"{TestConfig.ApiBaseUrl}/users");

        Assert.That(response.Status, Is.EqualTo(200));

        var users = await response.JsonAsync();
        Assert.That(users, Is.Not.Null);
        Assert.That(users!.Value.GetArrayLength(), Is.GreaterThan(0));
    }

    [Test]
    public async Task GetUserById_ShouldReturnExpectedUser()
    {
        await using var request = await Playwright.APIRequest.NewContextAsync();
        var response = await request.GetAsync($"{TestConfig.ApiBaseUrl}/users/1");

        Assert.That(response.Status, Is.EqualTo(200));

        var user = await response.JsonAsync();
        Assert.That(user!.Value.GetProperty("id").GetInt32(), Is.EqualTo(1));
        Assert.That(user.Value.GetProperty("username").GetString(), Is.Not.Empty);
    }
}
