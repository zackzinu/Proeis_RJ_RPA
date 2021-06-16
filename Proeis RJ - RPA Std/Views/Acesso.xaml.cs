using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Proeis_RJ___RPA_Std.Controller;
using Proeis_RJ___RPA_Std.Controller.Services;
using Proeis_RJ___RPA_Std.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static Proeis_RJ___RPA_Std.Entities.Dias;
using static Proeis_RJ___RPA_Std.Entities.Horarios;

namespace Proeis_RJ___RPA_Std.Views
{
    /// <summary>
    /// Lógica interna para Acesso.xaml
    /// </summary>
    public partial class Acesso
    {

        public Acesso()
        {
            InitializeComponent();
            View.ViewAcesso = this;
        }

        public void Status(string txt)
        {
            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtStatus.Text = txt; });
        }

        public void Click(object sender, RoutedEventArgs e)
        {
            Task tar = Tarefa();
            _ = tar.ConfigureAwait(false);
        }

        public async Task Tarefa()
        {
            await Task.Run(() => Trabalho());

            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtCaptcha.IsEnabled = true; });
            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.btnAcao.IsEnabled = true; });
        }

        public void Trabalho()
        {
            Web.WebDriver = IniciaBrowser.IniciarBrowser();

            LoginSite login = new LoginSite(@"109.985.097-52", "105503", "http://www.proeis.rj.gov.br/");
            Autenticar manipula = new Autenticar(login);
            manipula.Login();

            while (Web.WebDriver.FindElements(By.Id("FrmMenuVoluntario")).Count == 0)
            {
                Status("Aguardando você se autenticar...");
            }

            Status("Carregada.");

            Hr horario = View.MW.Dispatcher.Invoke(() => (Hr)View.ViewAcesso.horario.SelectedItem);

            List<DateTime> lst = View.MW.Dispatcher.Invoke(() => View.ViewAcesso.lstDias.Items.SourceCollection.Cast<Dt>().Where(x => x.IsChecked == true).Select(x => x.Dia).ToList());

            while (true)
            {
                if (true) //(horario.Id == DateTime.Now.Hour) //<- CORRETO
                {
                    foreach (DateTime dia in lst)
                    {
                        if (Web.WebDriver.FindElements(By.Id("FrmMenuVoluntario")).Count == 0)
                        {
                            Web.WebDriver.Url = "http://www.proeis.rj.gov.br/FrmMenuVoluntario.aspx";

                            Status("Aguardando você se autenticar...");
                            Espera.Ate(Web.WebDriver, 40, d => d.FindElements(By.Id("FrmMenuVoluntario")).Count > 0);
                        }

                        Web.WebElement = Web.WebDriver.FindElement(By.XPath(@"//*[@id=""btnEscala""]"));
                        Web.WebElement.Click();

                        Status("Aguardando carregar...");
                        Espera.Ate(Web.WebDriver, 40, d => d.FindElements(By.Id("FrmVoluntarioInscricoesConsultar")).Count > 0);

                        Web.WebElement = Web.WebDriver.FindElement(By.XPath(@"//*[@id=""btnNovaInscricao""]"));
                        Web.WebElement.Click();

                        Status("Aguardando carregar...");
                        Espera.Ate(Web.WebDriver, 40, d => d.FindElements(By.Id("FrmEventoAssociar")).Count > 0);

                        string convCpaCh = (bool)View.MW.Dispatcher.Invoke(() => View.ViewAcesso.rdbConv.IsChecked) ? "select2-chosen-1" : "select2-chosen-2";

                        Web.WebElement = Web.WebDriver.FindElement(By.XPath($@"//*[@id=""{convCpaCh}""]"));
                        Web.WebElement.Click();

                        string convCpa = View.MW.Dispatcher.Invoke(() => View.ViewAcesso.txtConvCpa.Text);
                        string id = (bool)View.MW.Dispatcher.Invoke(() => View.ViewAcesso.rdbConv.IsChecked) ? "s2id_autogen1_search" : "s2id_autogen2_search";

                        Web.WebElement = Web.WebDriver.FindElement(By.XPath($@"//*[@id=""{id}""]"));
                        Web.WebElement.SendKeys(convCpa);
                        Web.WebElement.SendKeys(Keys.Enter);

                        //Seleciona a data
                        Web.WebElement = Web.WebDriver.FindElement(By.XPath($@"//*[@id=""ddlDataEvento""]"));
                        Web.WebElement.Click();

                        SelectElement selectElement = new SelectElement(Web.WebDriver.FindElement(By.Name("ddlDataEvento")));
                        string dt = dia.ToString("yyyy-MM-dd");
                        selectElement.SelectByText(dt);
                        //

                        Web.WebElement = Web.WebDriver.FindElement(By.XPath($@"//*[@id=""btnConsultar""]"));
                        Web.WebElement.Click();

                        string evento = View.MW.Dispatcher.Invoke(() => View.ViewAcesso.txtEvento.Text);

                        for (int i = 0; i < 99; i++)
                        {
                            string cabecalhoId = $"accordionConvenio_Pane_{i}_header_lnkConvenio";
                            string tabelaId = $"accordionConvenio_Pane_{i}_content_GridView1";

                            if (Web.WebDriver.FindElements(By.Id(cabecalhoId)).Count > 0)
                            {
                                Web.WebElement = Web.WebDriver.FindElement(By.Id(cabecalhoId));

                                if (!string.IsNullOrEmpty(convCpa) && !string.IsNullOrEmpty(Web.WebElement.Text) && !Web.WebElement.Text.ToUpper().Contains(convCpa.ToUpper()))
                                {
                                    continue;
                                }

                                Web.WebElement = Web.WebDriver.FindElement(By.Id(tabelaId));
                                IList<IWebElement> tab = Web.WebElement.FindElements(By.TagName("tr")).Count > 0 ? Web.WebElement.FindElements(By.TagName("tr")) : null;

                                foreach (IWebElement tr in tab)
                                {
                                    try
                                    {
                                        IList<IWebElement> td = tr?.FindElements(By.TagName("td"))?.Count > 0 ? tr.FindElements(By.TagName("td")) : null;

                                        if (td?.Count >= 10)
                                        {
                                            if (!string.IsNullOrEmpty(td[3]?.Text) && td[3].Text.ToUpper().Contains(evento.ToUpper()) && !string.IsNullOrEmpty(td[7]?.Text) && td[7].Text.ToUpper().Contains("RESERVA"))
                                            {
                                                IWebElement botao = td[9].FindElement(By.TagName("input"));
                                                string botaoId = botao.GetAttribute("id");

                                                Web.WebElement = Web.WebDriver.FindElement(By.XPath($@"//*[@id=""{botaoId}""]"));
                                                Web.WebElement.Click();

                                                Espera.Ate(Web.WebDriver, 40, d => Alerta.On(d));

                                                IAlert alerta = Web.WebDriver.SwitchTo().Alert();
                                                string alertaTxt = alerta.Text;
                                                alerta.Accept();
                                            }
                                        }
                                    }
                                    catch (StaleElementReferenceException ex) //Elemento não existe.
                                    {
                                        Console.WriteLine(ex.Message);
                                    }
                                    
                                }
                            }
                        }
                    }

                    break;
                }
            }
        }
    }
}
