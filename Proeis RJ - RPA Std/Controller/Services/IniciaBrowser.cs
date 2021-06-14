using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;

namespace Proeis_RJ___RPA_Std.Controller.Services
{
    abstract class IniciaBrowser
    {
        protected internal static IWebDriver IniciarBrowser()
        {
            FirefoxOptions options = new FirefoxOptions
            {
                BrowserExecutableLocation = @"C:\Program Files\Mozilla Firefox\firefox.exe",
            };
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");

            FirefoxDriverService driverService = FirefoxDriverService.CreateDefaultService();
            driverService.HideCommandPromptWindow = true;
            
            FirefoxDriver driver = new FirefoxDriver(driverService, options);

            return driver;
        }
    }
}
