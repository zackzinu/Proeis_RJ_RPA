using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Proeis_RJ___RPA_Std.Entities
{
    internal class Dias
    {
        public ObservableCollection<Dt> Dts => DtsLst();

        public ObservableCollection<Dt> DtsLst()
        {
            DateTime hj = DateTime.Now;
            DayOfWeek diaAtual = hj.DayOfWeek;
            int dias = (int)diaAtual;
            DateTime dom = hj.AddDays(-dias);

            List<DateTime> dts = Enumerable.Range(0, 15).Select(d => dom.AddDays(d)).Where(d => d >= hj).ToList();

            ObservableCollection<Dt> dtLst = new ObservableCollection<Dt>();

            foreach (DateTime d in dts)
            {
                Dt dt = new Dt((int)d.DayOfWeek, new CultureInfo("pt-BR").DateTimeFormat.GetDayName(d.DayOfWeek) + " " + d.Day, d);
                dtLst.Add(dt);
            }

            return dtLst;
        }

        public class Dt : CheckBox
        {
            public int Id { get; set; }
            public string Valor { get; set; }
            public DateTime Dia { get; set; }

            public Dt(int id, string valor, DateTime dia)
            {
                Id = id;
                Valor = valor;
                Dia = dia;
            }

            public override string ToString()
            {
                return Valor;
            }
        }
    }


}
