using Microsoft.Playwright;

namespace PlaywrightEbayAutomation.Pages
{
    public class CartPage : BasePage
    {
        public CartPage(IPage page) : base(page) { }

        private string Total => ".cart-summary-line-item span";

        public async Task<decimal> GetTotal()
        {
            var text = await Page.InnerTextAsync(Total);

            text = text.Replace("$", "").Replace(",", "");

            return decimal.Parse(text);
        }
    }
}
