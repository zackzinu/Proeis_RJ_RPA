using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proeis_RJ___RPA_Std.Entities
{
    internal abstract class Web
    {
        public static IWebDriver WebDriver { get; set; }
        public static IWebElement WebElement { get; set; }
    }
}
