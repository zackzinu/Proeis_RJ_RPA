using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proeis_RJ___RPA_Std.Controller.Interfaces
{
    public interface ILogon
    {
        void Acessar();
        void CaptchaExibir();
        void Preencher1();
        void Preencher2(string captcha);
    }
}
