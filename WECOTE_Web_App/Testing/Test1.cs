namespace Testing
{
    [TestClass]
    public class Test1 : PageTest
    {
        [TestMethod]
        public async Task HomepageHasPlaywrightInTitleAndGetStartedLinkLinkingToTheIntroPage()
        {
            await Page.GotoAsync("https://playwright.dev");

            // Expect a title "to contain" a substring.
            await Expect(Page).ToHaveTitleAsync(new Regex("Playwright"));

            // create a locator
            var getStarted = Page.Locator("text=Get Started");

            // Expect an attribute "to be strictly equal" to the value.
            await Expect(getStarted).ToHaveAttributeAsync("href", "/docs/intro");

            // Click the get started link.
            await getStarted.ClickAsync();

            // Expects the URL to contain intro.
            await Expect(Page).ToHaveURLAsync(new Regex(".*intro"));
        }

        [TestMethod]
        public async Task HomepageLoadsCorrectly()
        {
            // Navigate to the local homepage
            await Page.GotoAsync("http://localhost:5000");

            // Check if the title contains "Welcome"
            await Expect(Page).ToHaveTitleAsync(new Regex("Welcome"));

            // Verify the presence of the main heading
            var heading = Page.Locator("h1");
            await Expect(heading).ToHaveTextAsync("Welcome to WECOTE");
        }
    }
}
