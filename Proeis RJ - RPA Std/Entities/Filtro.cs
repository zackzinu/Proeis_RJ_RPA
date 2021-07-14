using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proeis_RJ___RPA_Std.Entities
{
    internal abstract class Filtro
    {
        public string Convenio { get; set; }
        public string CPA { get; set; }
        public DateTime DataEvento { get; set; }
    }
}
