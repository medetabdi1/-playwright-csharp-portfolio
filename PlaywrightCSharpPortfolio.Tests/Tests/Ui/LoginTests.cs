using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightCSharpPortfolio.Pages;
using PlaywrightCSharpPortfolio.Utils;

namespace PlaywrightCSharpPortfolio.Tests.Ui;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class LoginTests : PageTest
{
    [Test]
    public async Task ValidLogin_ShouldNavigateToInventory()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        await loginPage.LoginAsync(TestUsers.Standard, TestUsers.Password);

        await Expect(Page).ToHaveURLAsync(new Regex(".*/inventory\\.html$"));

        var inventoryPage = new InventoryPage(Page);
        Assert.That(await inventoryPage.GetTitleAsync(), Is.EqualTo("Products"));
    }

    [Test]
    public async Task LockedOutUser_ShouldShowErrorMessage()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        await loginPage.LoginAsync(TestUsers.LockedOut, TestUsers.Password);

        var error = await loginPage.GetErrorMessageAsync();
        Assert.That(error, Does.Contain("locked out"));
    }
}
