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
using System.Text.RegularExpressions;
using System.Windows;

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

            try
            {
                Logon.CaptchaExibir();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Logon.Preencher1();


            View.MW.Dispatcher.Invoke(() =>
            {
                DataObject.AddPastingHandler(View.ViewAcesso.txtHora, OnPaste);
                DataObject.AddPastingHandler(View.ViewAcesso.txtMinuto, OnPaste);
                DataObject.AddPastingHandler(View.ViewAcesso.txtAtrasoMs, OnPaste);
                View.ViewAcesso.txtCaptcha.KeyDown += TxtCaptcha_KeyDown;
                View.ViewAcesso.btnAcao.Click += BtnAcao_Click;
                View.ViewAcesso.txtHora.PreviewTextInput += ApenasNum_KeyDown;
                View.ViewAcesso.txtMinuto.PreviewTextInput += ApenasNum_KeyDown;
                View.ViewAcesso.txtAtrasoMs.PreviewTextInput += ApenasNum_KeyDown;

                View.ViewAcesso.txtCaptcha.IsEnabled = true;
                View.ViewAcesso.btnAcao.IsEnabled = true;
                View.ViewAcesso.txtAtrasoMs.IsEnabled = true;
                View.ViewAcesso.txtHora.IsEnabled = true;
                View.ViewAcesso.txtMinuto.IsEnabled = true;
            });

        }

        private void OnPaste(object sender, DataObjectPastingEventArgs e)
        {
            e.CancelCommand();
            //var isText = e.SourceDataObject.GetDataPresent(DataFormats.UnicodeText, true);
            //if (!isText) return;
            //var text = e.SourceDataObject.GetData(DataFormats.UnicodeText) as string;
        }

        private void ApenasNum_KeyDown(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("^[0-9]+$");

            e.Handled = !regex.IsMatch(e.Text);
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

            try
            {
                Logon.Preencher2(captcha);
            }
            catch (Exception) { }

            return Web.WebDriver.FindElements(By.Id("FrmMenuVoluntario")).Count >= 1;
        }
    }
}
