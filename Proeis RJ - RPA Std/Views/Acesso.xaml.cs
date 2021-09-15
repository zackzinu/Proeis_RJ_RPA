using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Proeis_RJ___RPA_Std.Controller;
using Proeis_RJ___RPA_Std.Controller.Services;
using Proeis_RJ___RPA_Std.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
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
        private string Usuario { get; set; }
        private string Senha { get; set; }
        private string PerfilFF { get; set; }

        public Acesso()
        {
            InitializeComponent();
            View.ViewAcesso = this;
            View.MW.Title = $"BOT Proeis RJ - Ambiente de produção - Versão de teste {Assembly.GetExecutingAssembly().GetName().Version}";

            Task relogioTask = new Task(() => Relogio());
            relogioTask.Start();
        }

        internal void Status(string txt)
        {
            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtStatus.Text = txt; });
        }

        internal void Relogio()
        {
            while (true)
            {
                View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtRelogio.Text = DateTime.Now.AddMilliseconds(-AtrasoMs.AtrasoRelogio()).ToString("hh:mm:ss:fff"); });
            }
        }

        public void Click(object sender, RoutedEventArgs e, string usuario = "", string senha = "", string perfil = "")
        {
            Usuario = usuario;
            Senha = senha;
            PerfilFF = perfil;

            Task tar = Tarefa();
            _ = tar.ConfigureAwait(false);
        }

        internal async Task Tarefa()
        {
            await Task.Run(() => Trabalho());

            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.txtCaptcha.IsEnabled = true; });
            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.btnAcao.IsEnabled = true; });
        }

        internal void Trabalho()
        {
            Web.WebDriver = IniciaBrowser.IniciarBrowser(PerfilFF);

            LoginSite login = new LoginSite(Usuario, Senha, "http://www.proeis.rj.gov.br/");
            //LoginSite login = new LoginSite(@"109.985.097-52", "105503", "http://www.proeis.rj.gov.br/");
            //LoginSite login = new LoginSite(@"094.013.397-08", "inicio@D", "http://www.proeis.rj.gov.br/");
            Autenticar manipula = new Autenticar(login);
            manipula.Login();

            while (Web.WebDriver.FindElements(By.Id("FrmMenuVoluntario")).Count == 0)
            {
                Status("Aguardando você se autenticar...");
            }

            Status("Carregada.");

            Horarios horario = new Horarios(View.MW.Dispatcher.Invoke(() => View.ViewAcesso.txtHora.Text), View.MW.Dispatcher.Invoke(() => View.ViewAcesso.txtMinuto.Text));

            List<DateTime> lst = View.MW.Dispatcher.Invoke(() => View.ViewAcesso.lstDias.Items.SourceCollection.Cast<Dt>().Where(x => x.IsChecked == true).Select(x => x.Dia).ToList());

            Status($"Aguardando o horário...");

            while (true)
            {
                bool saltar = false;
                string convCpa = "";
                bool iniciar = false;

                Web.WebDriver.Url = "http://www.proeis.rj.gov.br/FrmMenuVoluntario.aspx";

                //Se faltam x minutos para da o tal horário...
                if ((DateTime.Now.Hour == horario.Hora && DateTime.Now.Minute >= horario.Minuto) || ((DateTime.Now.Hour + 1) == horario.Hora && (DateTime.Now.Minute + 1) >= horario.Minuto))
                {
                    IrEscala();

                    if ((bool)View.MW.Dispatcher.Invoke(() => View.ViewAcesso.tel2.IsChecked))
                    {
                        convCpa = AssocVolunt();
                        Filtrar(lst[0]);
                        saltar = true;
                    }

                    Status($"Próx. do horário. Esperando...");
                    while (!(horario.Hora == DateTime.Now.Hour && horario.Minuto >= DateTime.Now.Minute)) { }

                    iniciar = true;
                } 
                else
                {
                    Thread.Sleep(500);
                }

                if (iniciar) //(horario.Id == DateTime.Now.Hour) //<- CORRETO
                {
                    Thread.Sleep(AtrasoMs.AtrasoRelogio());

                    foreach (DateTime dia in lst)
                    {
                        try
                        {
                            if (!saltar)
                            {
                                convCpa = AssocVolunt();
                            }

                            Filtrar(dia);

                            saltar = true;

                            Web.WebElement = Web.WebDriver.FindElement(By.XPath($@"//*[@id=""btnConsultar""]"));
                            Web.WebElement.Click();

                            Thread.Sleep(500);

                            Web.WebElement = Web.WebDriver.FindElement(By.XPath($@"//*[@id=""aguarde""]"));

                            string style = "";

                            while (string.IsNullOrEmpty(value: style))
                            {
                                style = !string.IsNullOrEmpty(Web.WebElement.GetAttribute("style")) && Web.WebElement.GetAttribute("style").Contains("none") ? Web.WebElement.GetAttribute("style") : "";
                            }

                            Thread.Sleep(500);

                            string evento = View.MW.Dispatcher.Invoke(() => View.ViewAcesso.txtEvento.Text);

                            string hrs = View.MW.Dispatcher.Invoke(() => View.ViewAcesso.txtHrs.Text);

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

                                    ReadOnlyCollection<IWebElement> elements = Web.WebDriver.FindElements(By.Id(tabelaId));

                                    if (elements.Count > 0)
                                    {
                                        Web.WebElement = Web.WebDriver.FindElement(By.Id(tabelaId));
                                        IList<IWebElement> tab = Web.WebElement.FindElements(By.TagName("tr")).Count > 0 ? Web.WebElement.FindElements(By.TagName("tr")) : null;

                                        foreach (IWebElement tr in tab)
                                        {
                                            try
                                            {
                                                IList<IWebElement> td = tr?.FindElements(By.TagName("td"))?.Count > 0 ? tr.FindElements(By.TagName("td")) : null;

                                                if (td?.Count >= 10)
                                                {
                                                    if (!string.IsNullOrEmpty(hrs) && !hrs.Contains(td[1].Text.Substring(0, td[1].Text.IndexOf(":"))))
                                                    {
                                                        continue;
                                                    };

                                                    if (!(bool)View.MW.Dispatcher.Invoke(() => View.ViewAcesso.cbReserva.IsChecked) && !string.IsNullOrEmpty(td[7].Text) && td[7].Text.ToUpper().Contains("RESERVA"))
                                                    {
                                                        continue;
                                                    };

                                                    if (string.IsNullOrEmpty(evento) || (!string.IsNullOrEmpty(td[3].Text) && evento.ToUpper().Contains(td[3].Text.ToUpper())))
                                                    {
                                                        IWebElement botao = td[9].FindElement(By.TagName("input"));
                                                        string botaoId = botao.GetAttribute("id");

                                                        Web.WebElement = Web.WebDriver.FindElement(By.XPath($@"//*[@id=""{botaoId}""]"));
                                                        Web.WebElement.Click();

                                                        Espera.Ate(Web.WebDriver, 40, d => Alerta.On(d));

                                                        IAlert alerta = Web.WebDriver.SwitchTo().Alert();
                                                        string alertaTxt = alerta.Text;
                                                        Console.WriteLine(alertaTxt);
                                                        alerta.Accept();
                                                    }
                                                }
                                            }
                                            catch (StaleElementReferenceException ex) //Elemento não existe.
                                            {
                                                Console.WriteLine("Elemento não localizado. " + ex.Message);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }

                    break;
                }
            }
        }

        internal void IrEscala()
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
        }

        internal string AssocVolunt()
        {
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

            return convCpa;
        }

        internal void Filtrar(DateTime dia)
        {
            Web.WebElement = Web.WebDriver.FindElement(By.XPath($@"//*[@id=""ddlDataEvento""]"));
            Web.WebElement.Click();

            SelectElement selectElement = new SelectElement(Web.WebDriver.FindElement(By.Name("ddlDataEvento")));
            string dt = dia.ToString("yyyy-MM-dd");
            selectElement.SelectByText(dt);
        }

        internal static IWebElement FindElement(IWebDriver driver, By by, int timeoutInSeconds)
        {
            if (timeoutInSeconds > 0)
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                return wait.Until(drv => drv.FindElement(by));
            }
            return driver.FindElement(by);
        }
    }
}
