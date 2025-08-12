using Microsoft.VisualStudio.TestTools.UnitTesting;
using PlaywrightPractice.Pages;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightPractice.Tests
{
    [TestClass]
    public class LandingPageTests : PageTest
    {
        [TestMethod]
        public async Task TestURLContainsRequiredSubstring()
        {
            var home = new LandingPage(Page);
            await home.OpenAsync();
            await Expect(Page).ToHaveURLAsync(new Regex("/AutomationPractice/"));
        }

        [TestMethod]
        public async Task TestInteractingElements()
        {
            var home = new LandingPage(Page);
            await home.OpenAsync();
            var textbox = Page.Locator("#name");
            await textbox.FillAsync("Raja");
            Assert.AreEqual("Raja", await textbox.InputValueAsync());
            await textbox.ClearAsync();
            Assert.AreEqual("", await textbox.InputValueAsync());
            await textbox.FillAsync("Ramesh");
            Assert.AreEqual("Ramesh", await textbox.InputValueAsync());

            var radioBtn = Page.Locator("input[value='radio2']");
            await radioBtn.CheckAsync();
            Assert.IsTrue(await radioBtn.IsCheckedAsync(), "Radio button is not selected");

            var dropdown = Page.Locator("#dropdown-class-example");
            await dropdown.SelectOptionAsync(new[] { "option2" });
            string selected = await dropdown.InputValueAsync();
            Assert.AreEqual("option2", selected);

            //var autoCompleteInput = Page.Locator("#autocomplete");
            //await autoCompleteInput.FillAsync("ind");
            //await Page.Locator("li >> text=India").ClickAsync();
            //Assert.AreEqual("India", await autoCompleteInput.InputValueAsync());

            var checkbox = Page.Locator("#checkBoxOption1");
            await checkbox.CheckAsync();
            Assert.IsTrue(await checkbox.IsCheckedAsync());

            await checkbox.UncheckAsync();
            Assert.IsFalse(await checkbox.IsCheckedAsync());

            await Page.FillAsync("#name", "Raja");
            Page.Dialog += async (_, dialog) =>
            {
                Assert.AreEqual("Hello Raja, share this practice page and share your knowledge", dialog.Message);
                await dialog.AcceptAsync();
            };
            await Page.ClickAsync("#alertbtn");

            var hoverBtn = Page.Locator("#mousehover");
            await hoverBtn.HoverAsync();
            await Page.Locator("a >> text=Top").ClickAsync();
            Assert.IsTrue(Page.Url.Contains("#top"));
        }
    }
}
