using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proeis_RJ___RPA_Std.Entities
{
    public class Horarios
    {
        public ObservableCollection<Hr> Hrs
        {
            get => new ObservableCollection<Hr>
            {
                new Hr(6, "6 horas"),
                new Hr(7, "7 horas")
            };
        }

        //public ObservableCollection<Hr> Horas()
        //{
        //    ObservableCollection<Hr> hrs = new ObservableCollection<Hr>
        //    {
        //        new Hr(6, "6 horas"),
        //        new Hr(7, "7 horas")
        //    };

        //    return hrs;
        //}

        public class Hr
        {
            public int Id { get; set; }
            public string Valor { get; set; }

            public Hr(int id, string valor)
            {
                Id = id;
                Valor = valor;
            }
        }
    }


}
