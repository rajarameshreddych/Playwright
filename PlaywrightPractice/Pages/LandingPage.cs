using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightPractice.Pages
{
    public class LandingPage : BasePage
    {
        public LandingPage(IPage page) : base(page) { }

        public Task OpenAsync() => GotoAsync("https://rahulshettyacademy.com/AutomationPractice/");

    }
}
