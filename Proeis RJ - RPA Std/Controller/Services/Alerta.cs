using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proeis_RJ___RPA_Std.Controller.Services
{
    public static class Alerta
    {
        internal static bool On(IWebDriver driver)
        {
            try
            {
                _ = driver.SwitchTo().Alert();
                return true;
            }
            catch (NoAlertPresentException)
            {
                return false;
            }
        }
    }
}
