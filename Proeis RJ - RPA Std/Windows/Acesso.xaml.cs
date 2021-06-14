using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Proeis_RJ___RPA_Std.Controller;
using Proeis_RJ___RPA_Std.Controller.Services;
using Proeis_RJ___RPA_Std.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static Proeis_RJ___RPA_Std.Entities.Horarios;

namespace Proeis_RJ___RPA_Std.Windows
{
    /// <summary>
    /// Lógica interna para Acesso.xaml
    /// </summary>
    public partial class Acesso
    {
        //public static Acesso ViewAcesso;

        public Acesso()
        {
            InitializeComponent();
            View.ViewAcesso = this;
        }

        public void Click(object sender, RoutedEventArgs e)
        {
            Task tar = Tarefa();
            tar.ConfigureAwait(false);
        }

        public async Task Tarefa()
        {
            await Task.Run(() => Trabalho());
        }

        public void Trabalho()
        {
            Web.WebDriver = IniciaBrowser.IniciarBrowser();

            LoginSite login = new LoginSite(@"109.985.097-52", "105503", "http://www.proeis.rj.gov.br/");

            Autenticar manipula = new Autenticar(login);

            manipula.Login();

            while (Web.WebDriver.FindElements(By.Id("FrmMenuVoluntario")).Count == 0)
            {
                View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtStatus.Text = "Aguardando você se autenticar..."; });
            }

            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtStatus.Text = "Carregada."; });

            Hr horario = View.MW.Dispatcher.Invoke(() => (Hr)View.ViewAcesso.horario.SelectedItem);

            List<string> lst = View.MW.Dispatcher.Invoke(() => View.ViewAcesso.lstDias.Items.SourceCollection.Cast<CheckBox>().Where(x => x.IsChecked == true).Select(x => x.Content.ToString()).ToList());

            while (true)
            {
                if (horario.Id >= 6 && DateTime.Now.Hour >= 6) //(horario.Id == 6 && DateTime.Now.Hour == 6) //<- CORRETO
                {

                    foreach (string dia in lst)
                    {
                        Web.WebElement = Web.WebDriver.FindElement(By.XPath(@"//*[@id=""btnEscala""]"));
                        Web.WebElement.Click();

                        while (Web.WebDriver.FindElements(By.Id("FrmVoluntarioInscricoesConsultar")).Count == 0)
                        {
                            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtStatus.Text = "Aguardando carregar..."; });
                        }

                        Web.WebElement = Web.WebDriver.FindElement(By.XPath(@"//*[@id=""btnNovaInscricao""]"));
                        Web.WebElement.Click();

                        while (Web.WebDriver.FindElements(By.Id("FrmEventoAssociar")).Count == 0)
                        {
                            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtStatus.Text = "Aguardando carregar..."; });
                        }

                        Web.WebElement = Web.WebDriver.FindElement(By.XPath(@"//*[@id=""select2-chosen-1""]"));
                        Web.WebElement.Click();

                        string convCpa = View.MW.Dispatcher.Invoke(() => View.ViewAcesso.txtConvCpa.Text); ;
                        string id = (bool)View.MW.Dispatcher.Invoke(() => View.ViewAcesso.rdbConv.IsChecked) ? "s2id_autogen1_search" : "s2id_autogen2_search";

                        Web.WebElement = Web.WebDriver.FindElement(By.XPath($@"//*[@id=""{id}""]"));
                        Web.WebElement.SendKeys(convCpa);
                        Web.WebElement.SendKeys(Keys.Enter);

                        //Seleciona a data
                        SelectElement selectElement = new SelectElement(Web.WebDriver.FindElement(By.Name("ddlDataEvento")));
                        selectElement.SelectByText("2021-06-13");
                    }


                    //SelectElement selectElement = new SelectElement(Web.WebElement);
                    //selectElement.SelectByText("UNIVERSIDADE DO ESTADO DO NORTE FLUMINENSE");

                    break;
                }
            }

        }
    }
}
