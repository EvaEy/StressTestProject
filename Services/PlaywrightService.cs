using Microsoft.Extensions.Options;
using Microsoft.Playwright;
using StressTestProject.DTOs;
using StressTestProject.Interfaces;

namespace StressTestProject.Services
{
    public class PlaywrightService : IPlaywrightService
    {
        private readonly UserSettings _settings;
        private readonly UserCompSettings _settingsComp;

        public PlaywrightService(IOptions<UserSettings> options, IOptions<UserCompSettings> optionsComp)
        {
            _settings = options.Value;
            _settingsComp = optionsComp.Value;
        }

        public async Task<string> RunConsentFlowAsync(string redirectUrl, string scope)
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 100
            });

            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            string? authCode = null;

            // Listen for navigations to capture redirect with "code="
            page.Request += (sender, request) =>
            {
                var url = request.Url;
                if (url.Contains("code="))
                {
                    var uri = new Uri(url);
                    authCode = System.Web.HttpUtility.ParseQueryString(uri.Query).Get("code");
                }
            };

            try
            {
                await page.GotoAsync(redirectUrl);

                await FillTheInputs(page, scope);

                // Wait until authCode is set or timeout
                var timeout = DateTime.Now.AddSeconds(60);
                while (authCode == null && DateTime.Now < timeout)
                {
                    await Task.Delay(100);
                }

                await context.CloseAsync();
                await browser.CloseAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            if (string.IsNullOrEmpty(authCode))
                throw new ApplicationException("Authorization code was not found in the URL.");

            return authCode;
        }

        public async Task FillTheInputs(IPage page, string scope)
        {
            if (scope.Contains("mass", StringComparison.OrdinalIgnoreCase))
            {
                await page.Locator("#UserName").FillAsync(_settingsComp.UsersCompany.FirstOrDefault().Username);
                await page.Locator("#Password").FillAsync(_settingsComp.UsersCompany.FirstOrDefault().Password);
            }
            else
            {
                await page.Locator("#UserName").FillAsync(_settings.UsersIndividual.FirstOrDefault().Username);
                await page.Locator("#Password").FillAsync(_settings.UsersIndividual.FirstOrDefault().Password);
            }
            await page.Locator("button[type='submit'][name='submit.grant']").First.ClickAsync();

            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Optional: Secondary Grant/Consent button
            await ClickIfVisible(page.Locator("button[type='submit'][name='submit.grant']"));

            // Optional: OTP Request button
            await ClickIfVisible(page.Locator("#checkotpbutton"));

            // Optional: OTP Field and final submission
            if (await FillIfVisible(page.Locator("#otpfield"), "000000"))
            {
                await page.Locator("button[type='submit'][name='submit.grant']").ClickAsync();
            }
        }

        private async Task<bool> ClickIfVisible(ILocator locator, int timeoutMs = 100)
        {
            try
            {
                await locator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
                await locator.ClickAsync();
                return true;
            }
            catch (TimeoutException)
            {
                return false;
            }
        }

        private async Task<bool> FillIfVisible(ILocator locator, string text, int timeoutMs = 100)
        {
            try
            {
                await locator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
                await locator.FillAsync(text);
                return true;
            }
            catch (TimeoutException)
            {
                return false;
            }
        }
    }
}
