using Microsoft.Playwright;

namespace PlaywrightEbayAutomation.Pages
{
    public class BasePage
    {
        protected readonly IPage Page;

        public BasePage(IPage page)
        {
            Page = page;
        }

        protected async Task Screenshot(string name)
        {
            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = $"Reports/{name}.png"
            });
        }
    }
}
