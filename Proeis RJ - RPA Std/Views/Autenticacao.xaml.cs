using Proeis_RJ___RPA_Std.Entities;
using Proeis_RJ___RPA_Std.Validator;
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

namespace Proeis_RJ___RPA_Std.Views
{
    /// <summary>
    /// Lógica interna para Autenticacao.xaml
    /// </summary>
    public partial class Autenticacao
    {
        public Autenticacao()
        {
            InitializeComponent();
        }

        private void BtnAut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!LicUso.ValidaChave(txtAut.Password))
                {
                    lblAut.Content = "Chave incorreta ou inválida! Tente novamente.";
                    txtAut.Password = "";
                    return;
                }

                Acesso acesso = new Acesso();
                View.MW.GdPrincipal.Children.Clear();
                _ = View.MW.GdPrincipal.Children.Add(acesso);

                acesso.Click(null, null, txtUsuario.Text, txtSenha.Password);
            }
            catch (Exception ex)
            {
                _ = MessageBox.Show("ERRO DE EXECUÇÃO PRIMÁRIA." + ex.Message, "FALHA", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
