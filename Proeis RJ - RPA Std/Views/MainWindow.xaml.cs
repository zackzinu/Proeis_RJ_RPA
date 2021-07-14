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
using System.Windows.Navigation;
using System.Windows.Shapes;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using Proeis_RJ___RPA_Std.Controller;
using Proeis_RJ___RPA_Std.Controller.Interfaces;
using Proeis_RJ___RPA_Std.Controller.Services;
using Proeis_RJ___RPA_Std.Entities;
using Proeis_RJ___RPA_Std.Views;

namespace Proeis_RJ___RPA_Std.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            View.MW = this;

            Autenticacao autenticacao = new Autenticacao();
            View.MW.GdPrincipal.Children.Clear();
            _ = View.MW.GdPrincipal.Children.Add(autenticacao);
                 
        }
    }
}
