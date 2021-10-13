using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using Tesseract;
using Proeis_RJ___RPA_Std.Entities;
using Wesley.Component.Captcha;
using Proeis_RJ___RPA_Std;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Proeis_RJ___RPA_Std.Controller.Interfaces;
using System.Windows;
using Point = System.Drawing.Point;
using System.Windows.Threading;

namespace Proeis_RJ___RPA_Std.Controller.Services
{
    internal class LoginSite : ILogon
    {
        private string Usuario { get; set; }
        private string Senha { get; set; }
        private string Site { get; set; }
        public string ImgPath => @"C:\Users\Public\Pictures\img.png";

        public LoginSite(string usuario, string senha, string site)
        {
            Usuario = usuario;
            Senha = senha;
            Site = site;
        }

        public void Acessar()
        {
            Web.WebDriver.Url = Site;
            
            Web.WebElement = Wait.FindElement(Web.WebDriver, By.XPath(@"//option[@value='CPF']"), 300);
            Web.WebElement.Click();
        }

        public void CaptchaExibir()
        {
            Thread.Sleep(2000);
            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.imgCaptcha.Source = null; });
            //Dispatcher.CurrentDispatcher.Invoke(() => View.ViewAcesso.imgCaptcha.Source = null);

            //View.Exibir(() => View.MW.imgCaptcha.Source = null);

            File.Delete(ImgPath);
            
            Web.WebElement = Wait.FindElement(Web.WebDriver, By.XPath("/html/body/form/div[4]/div/table[2]/tbody/tr[1]/td/table/tbody/tr[2]/td[1]/div/table[2]/tbody/tr[1]/td/div/div"), 300);

            string base64 = Web.WebElement.GetAttribute("style");
            base64 = base64.Substring(base64.IndexOf("base64,"));
            base64 = base64.Substring(7, base64.IndexOf("\") ") - 7);

            byte[] bytes = Convert.FromBase64String(base64);

            using (MemoryStream ms = new MemoryStream(bytes))
            {
                View.MW.Dispatcher.Invoke(() =>
                {
                    BitmapImage imgSource = new BitmapImage();
                    imgSource.BeginInit();
                    //imgSource.UriSource = new Uri(ImgPath);
                    imgSource.StreamSource = ms;
                    imgSource.CacheOption = BitmapCacheOption.OnLoad;
                    imgSource.EndInit();

                    View.ViewAcesso.imgCaptcha.Source = imgSource;
                });

                View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtCaptcha.IsEnabled = true; });
            }

            //Point location = Web.WebElement.Location;

            //Screenshot screen = ((ITakesScreenshot)Web.WebDriver).GetScreenshot();

            //using (MemoryStream stream = new MemoryStream(screen.AsByteArray))
            //{
            //    using (Bitmap bitmap = new Bitmap(stream))
            //    {
            //        RectangleF part = new RectangleF(location.X, location.Y, Web.WebElement.Size.Width, Web.WebElement.Size.Height);

            //        using (Bitmap bn = bitmap.Clone(part, bitmap.PixelFormat))
            //        {
            //            //bn.Save(ImgPath, System.Drawing.Imaging.ImageFormat.Png);
            //            //
            //            using (MemoryStream stream1 = new MemoryStream())
            //            {
            //                bn.Save(stream1, System.Drawing.Imaging.ImageFormat.Png);
            //                //stream1.Position = 0;                 

            //                View.MW.Dispatcher.Invoke(() =>
            //                {
            //                    BitmapImage imgSource = new BitmapImage();
            //                    imgSource.BeginInit();
            //                    //imgSource.UriSource = new Uri(ImgPath);
            //                    imgSource.StreamSource = stream1;
            //                    imgSource.CacheOption = BitmapCacheOption.OnLoad;
            //                    imgSource.EndInit();

            //                    View.ViewAcesso.imgCaptcha.Source = imgSource;
            //                });

            //                View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtCaptcha.IsEnabled = true; });
            //            }
            //        }
            //    }
            //}
        }

        public void Preencher1()
        {            
            Web.WebElement = Wait.FindElement(Web.WebDriver, By.XPath(@"//*[@id=""txtLogin""]"), 60);
            Web.WebElement.Clear();
            Web.WebElement.SendKeys(Usuario);
            
            Web.WebElement = Wait.FindElement(Web.WebDriver, By.Id("txtSenha"), 60);
            Web.WebElement.SendKeys(Senha);
        }

        public void Preencher2(string captcha)
        {            
            Web.WebElement = Wait.FindElement(Web.WebDriver, By.Id("TextCaptcha"), 0);
            Web.WebElement.SendKeys(captcha);
            
            Web.WebElement = Wait.FindElement(Web.WebDriver, By.Id("btnEntrar"), 0);
            Web.WebElement.Click();
        }
    }
}

