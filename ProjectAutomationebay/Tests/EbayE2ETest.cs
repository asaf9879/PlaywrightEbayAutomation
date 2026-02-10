using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightEbayAutomation.Pages;
using PlaywrightEbayAutomation.Utils;

namespace PlaywrightEbayAutomation.Tests
{
    public class EbayE2ETest
    {
        private IPlaywright _playwright;
        private IBrowser _browser;
        private IPage _page;

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new()
            {
                Headless = false
            });

            _page = await _browser.NewPageAsync();

            await _page.GotoAsync("https://www.ebay.com");
        }

        [Test]
        public async Task FullE2ETest()
        {
            var data = ConfigReader.Load();

            var home = new HomePage(_page);
            var search = new SearchPage(_page);
            var product = new ProductPage(_page);
            var cart = new CartPage(_page);

            // Search
            await home.Search(data.SearchQuery);

            // Filter
            await search.ApplyMaxPrice(data.MaxPrice.ToString());

            // Get URLs
            var urls = await search.GetItemsUnderPrice(
                data.MaxPrice,
                data.Limit);

            // Add to cart
            int i = 1;

            foreach (var url in urls)
            {
                await _page.GotoAsync(url);

                await product.AddToCart();

                await _page.ScreenshotAsync(new()
                {
                    Path = $"Reports/item_{i}.png"
                });

                i++;
            }

            // Validate cart
            await _page.GotoAsync("https://cart.ebay.com");

            var total = await cart.GetTotal();

            Assert.That(
                total,
                Is.LessThanOrEqualTo(data.MaxPrice * urls.Count),
                "Cart total exceeds budget"
            );
        }

        [TearDown]
        public async Task Cleanup()
        {
            await _browser.CloseAsync();
            _playwright.Dispose();
        }
    }
}
