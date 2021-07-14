using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proeis_RJ___RPA_Std.Controller.Services
{
    public static class Espera
    {
        internal static void Ate(IWebDriver driver, int seg, Func<IWebDriver, bool> func)
        {
            _ = new WebDriverWait(driver, TimeSpan.FromSeconds(seg)).Until(func);
        }
    }
}
