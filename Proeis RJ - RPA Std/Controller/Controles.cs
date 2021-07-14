using Proeis_RJ___RPA_Std.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proeis_RJ___RPA_Std.Controller
{
    static class Controles
    {
        public static void ViewAcesso(bool on)
        {
            View.MW.Dispatcher.Invoke(() => { View.ViewAcesso.GdPrincipal.IsEnabled = on; });
        }
    }
}
