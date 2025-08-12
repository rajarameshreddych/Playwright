using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightPractice.Pages
{
    public abstract class BasePage
    {
        protected readonly IPage Page;

        protected BasePage(IPage page) => Page = page;

        public virtual Task GotoAsync(string url) =>
            string.IsNullOrWhiteSpace(url) ? Task.CompletedTask : Page.GotoAsync(url);
    }
}
