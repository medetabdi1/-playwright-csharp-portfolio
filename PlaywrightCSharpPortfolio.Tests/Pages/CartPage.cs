using Microsoft.Playwright;

namespace PlaywrightCSharpPortfolio.Pages;

public class CartPage : BasePage
{
    private ILocator CartItems => Page.Locator(".cart_item");
    private ILocator CheckoutButton => Page.Locator("[data-test='checkout']");

    public CartPage(IPage page) : base(page) { }

    public async Task<int> GetItemCountAsync() =>
        await CartItems.CountAsync();

    public async Task ProceedToCheckoutAsync() =>
        await CheckoutButton.ClickAsync();
}
