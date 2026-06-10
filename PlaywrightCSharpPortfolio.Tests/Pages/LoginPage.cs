using Microsoft.Playwright;
using PlaywrightCSharpPortfolio.Utils;

namespace PlaywrightCSharpPortfolio.Pages;

public class LoginPage : BasePage
{
    private ILocator UsernameInput => Page.Locator("[data-test='username']");
    private ILocator PasswordInput => Page.Locator("[data-test='password']");
    private ILocator LoginButton => Page.Locator("[data-test='login-button']");
    private ILocator ErrorMessage => Page.Locator("[data-test='error']");

    public LoginPage(IPage page) : base(page) { }

    public async Task NavigateAsync()
    {
        await Page.GotoAsync(TestConfig.BaseUrl);
        await WaitForPageLoadAsync();
    }

    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public async Task<string> GetErrorMessageAsync() =>
        (await ErrorMessage.TextContentAsync())?.Trim() ?? string.Empty;
}
