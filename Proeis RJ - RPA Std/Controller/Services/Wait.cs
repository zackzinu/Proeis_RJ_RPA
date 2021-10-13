using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proeis_RJ___RPA_Std.Controller.Services
{
    internal static class Wait
    {
        internal static IWebElement FindElement(IWebDriver driver, By by, int seconds)
        {
            IWebElement element;

            while (true)
            {
                try
                {
                    element = driver.FindElement(by);
                    break;
                }
                catch (Exception)
                {
                }
            }

            return element;
        }

        internal static IWebElement FindElementN(IWebDriver driver, By by, int seconds)
        {
            if (seconds > 0)
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
                return wait.Until(drv => drv.FindElement(by));
            }
            return driver.FindElement(by);
        }

        internal static IReadOnlyCollection<IWebElement> FindElements(IWebDriver driver, By by, int seconds)
        {
            IReadOnlyCollection<IWebElement> elements;

            while (true)
            {
                try
                {
                    elements = driver.FindElements(by);
                    break;
                }
                catch (Exception)
                {
                }
            }

            return elements;
        }

        internal static IReadOnlyCollection<IWebElement> FindElementsN(IWebDriver driver, By by, int seconds)
        {
            if (seconds > 0)
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
                return wait.Until(drv => drv.FindElements(by));
            }
            return driver.FindElements(by);
        }
    }
}
