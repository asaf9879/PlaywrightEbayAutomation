using Microsoft.Playwright;

namespace PlaywrightEbayAutomation.Pages
{
    public class SearchPage : BasePage
    {
        public SearchPage(IPage page) : base(page) { }

        private string MaxPrice => "input[name='_udhi']";
        private string NextBtn => "a.pagination__next";
        private string Items => "//a[contains(@class,'s-item__link')]";
        private string Prices => "//span[@class='s-item__price']";

        public async Task ApplyMaxPrice(string price)
        {
            await Page.FillAsync(MaxPrice, price);
            await Page.Keyboard.PressAsync("Enter");
        }

        public async Task<List<string>> GetItemsUnderPrice(decimal max, int limit)
        {
            var results = new List<string>();

            while (results.Count < limit)
            {
                var itemHandles = await Page.QuerySelectorAllAsync(Items);
                var priceHandles = await Page.QuerySelectorAllAsync(Prices);

                for (int i = 0; i < itemHandles.Count && i < priceHandles.Count; i++)
                {
                    var priceText = await priceHandles[i].InnerTextAsync();
                    var price = ParsePrice(priceText);

                    if (price <= max)
                    {
                        var url = await itemHandles[i].GetAttributeAsync("href");
                        results.Add(url);
                    }

                    if (results.Count == limit)
                        break;
                }

                if (await Page.Locator(NextBtn).IsVisibleAsync())
                    await Page.ClickAsync(NextBtn);
                else
                    break;
            }

            return results;
        }

        private decimal ParsePrice(string text)
        {
            text = text.Replace("$", "")
                       .Replace(",", "")
                       .Split(' ')[0];

            return decimal.Parse(text);
        }
    }
}

