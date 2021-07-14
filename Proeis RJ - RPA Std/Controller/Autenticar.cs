using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using System.Windows.Input;
using Proeis_RJ___RPA_Std.Controller.Interfaces;
using Proeis_RJ___RPA_Std.Entities;

namespace Proeis_RJ___RPA_Std.Controller
{
    internal partial class Autenticar
    {
        public ILogon Logon { get; set; }

        public Autenticar(ILogon logon)
        {
            Logon = logon;
        }

        public void Login()
        {
            Logon.Acessar();
            Logon.CaptchaExibir();
            Logon.Preencher1();

            View.MW.Dispatcher.Invoke(() =>
            {
                View.ViewAcesso.txtCaptcha.IsEnabled = true;
                View.ViewAcesso.btnAcao.IsEnabled = true;
                View.ViewAcesso.txtCaptcha.KeyDown += TxtCaptcha_KeyDown;
                View.ViewAcesso.btnAcao.Click += BtnAcao_Click;
            });

        }

        private void BtnAcao_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            CaptchaEnv();
        }

        private void TxtCaptcha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;

                CaptchaEnv();
            }
        }

        private void CaptchaEnv()
        {
            bool res = Captcha(View.MW.Dispatcher.Invoke(() => View.ViewAcesso.txtCaptcha.Text));

            View.MW.Dispatcher.Invoke(() =>
            {
                View.ViewAcesso.txtCaptcha.IsEnabled = !res;
                View.ViewAcesso.txtCaptcha.Text = "";
                View.ViewAcesso.lblCaptcha.Content = !res ? "Digite o novamente o Captcha!" : "Captcha válido.";
            });

            if (!res) { Login(); }
        }

        private bool Captcha(string captcha)
        {
            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtCaptcha.IsEnabled = false; });
            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.btnAcao.IsEnabled = false; });

            Logon.Preencher2(captcha);

            return Web.WebDriver.FindElements(By.Id("FrmMenuVoluntario")).Count >= 1;
        }
    }
}
