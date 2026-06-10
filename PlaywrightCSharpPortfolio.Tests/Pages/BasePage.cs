using Microsoft.Playwright;

namespace PlaywrightCSharpPortfolio.Pages;

public abstract class BasePage
{
    protected IPage Page { get; }

    protected BasePage(IPage page) => Page = page;

    protected async Task WaitForPageLoadAsync() =>
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
}
