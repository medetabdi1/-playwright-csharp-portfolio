using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightCSharpPortfolio.Pages;
using PlaywrightCSharpPortfolio.Utils;

namespace PlaywrightCSharpPortfolio.Tests.Ui;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class CartTests : PageTest
{
    private async Task LoginAsStandardUserAsync()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        await loginPage.LoginAsync(TestUsers.Standard, TestUsers.Password);
        await Expect(Page).ToHaveURLAsync(new Regex(".*/inventory\\.html$"));
    }

    [Test]
    public async Task AddItemToCart_ShouldUpdateCartBadge()
    {
        await LoginAsStandardUserAsync();

        var inventoryPage = new InventoryPage(Page);
        await inventoryPage.AddFirstItemToCartAsync();

        Assert.That(await inventoryPage.GetCartBadgeAsync(), Is.EqualTo("1"));
    }

    [Test]
    public async Task Cart_ShouldContainAddedItem()
    {
        await LoginAsStandardUserAsync();

        var inventoryPage = new InventoryPage(Page);
        await inventoryPage.AddFirstItemToCartAsync();
        await inventoryPage.GoToCartAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(".*/cart\\.html$"));

        var cartPage = new CartPage(Page);
        Assert.That(await cartPage.GetItemCountAsync(), Is.EqualTo(1));
    }
}
