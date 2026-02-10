using Microsoft.Playwright;

namespace PlaywrightEbayAutomation.Pages
{
    public class ProductPage : BasePage
    {
        public ProductPage(IPage page) : base(page) { }

        private string AddToCartSelector => "#atcBtn_btn_1";
        private string Selectors => "select";

        public async Task SelectRandomVariant()
        {
            var selects = await Page.QuerySelectorAllAsync(Selectors);

            var random = new Random();

            foreach (var select in selects)
            {
                var options = await select.QuerySelectorAllAsync("option");

                if (options.Count > 1)
                {
                    var index = random.Next(1, options.Count);
                    await select.SelectOptionAsync(new[] { index.ToString() });
                }
            }
        }

        public async Task AddToCart()
        {
            await SelectRandomVariant();
            await Page.ClickAsync(AddToCartSelector);
        }
    }
}
