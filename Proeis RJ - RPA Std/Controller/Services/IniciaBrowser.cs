using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;

namespace Proeis_RJ___RPA_Std.Controller.Services
{
    internal abstract class IniciaBrowser
    {
        protected internal static IWebDriver IniciarBrowser(string perfilFF)
        {
            FirefoxOptions options = new FirefoxOptions
            {
                BrowserExecutableLocation = @"C:\Program Files\Mozilla Firefox\firefox.exe",
            };

            FirefoxProfile firefoxProfile = string.IsNullOrEmpty(perfilFF) ? new FirefoxProfile() : new FirefoxProfile(perfilFF.Trim());

            if (string.IsNullOrEmpty(perfilFF.Trim()))
            {
                firefoxProfile.SetPreference("browser.privatebrowsing.autostart", true);
            }

            options.Profile = firefoxProfile;
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");

            FirefoxDriverService driverService = FirefoxDriverService.CreateDefaultService();
            driverService.HideCommandPromptWindow = true;

            
            FirefoxDriver driver = new FirefoxDriver(driverService, options, TimeSpan.FromMinutes(10));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromMinutes(10);

            return driver;
        }
    }
}
