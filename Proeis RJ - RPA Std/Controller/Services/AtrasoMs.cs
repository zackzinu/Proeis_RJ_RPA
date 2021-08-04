using Proeis_RJ___RPA_Std.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proeis_RJ___RPA_Std.Controller.Services
{
    public static class AtrasoMs
    {
        internal static int AtrasoRelogio()
        {
            string txtAtrasoMs = View.MW.Dispatcher.Invoke(() => View.ViewAcesso.txtAtrasoMs.Text);
            return string.IsNullOrEmpty(txtAtrasoMs) ? 0 : int.Parse(txtAtrasoMs);
        }
    }
}
