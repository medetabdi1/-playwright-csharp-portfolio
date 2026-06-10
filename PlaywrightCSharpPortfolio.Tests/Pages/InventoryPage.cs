using Microsoft.Playwright;

namespace PlaywrightCSharpPortfolio.Pages;

public class InventoryPage : BasePage
{
    private ILocator PageTitle => Page.Locator(".title");
    private ILocator InventoryItems => Page.Locator(".inventory_item");
    private ILocator CartLink => Page.Locator(".shopping_cart_link");

    public InventoryPage(IPage page) : base(page) { }

    public async Task<string> GetTitleAsync() =>
        (await PageTitle.TextContentAsync())?.Trim() ?? string.Empty;

    public async Task<int> GetItemCountAsync() =>
        await InventoryItems.CountAsync();

    public async Task AddFirstItemToCartAsync()
    {
        var addButton = Page.Locator(".inventory_item").First
            .Locator("button").Filter(new() { HasText = "Add to cart" });
        await addButton.ClickAsync();
    }

    public async Task<string> GetCartBadgeAsync() =>
        (await CartLink.TextContentAsync())?.Trim() ?? string.Empty;

    public async Task GoToCartAsync() => await CartLink.ClickAsync();
}
