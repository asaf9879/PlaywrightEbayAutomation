using Microsoft.Playwright;

namespace PlaywrightEbayAutomation.Pages
{
    public class HomePage : BasePage
    {
        public HomePage(IPage page) : base(page) { }

        private string SearchBox => "#gh-ac";
        private string SearchButton => "#gh-btn";

        public async Task Search(string text)
        {
            await Page.FillAsync(SearchBox, text);
            await Page.ClickAsync(SearchButton);
        }
    }
}
