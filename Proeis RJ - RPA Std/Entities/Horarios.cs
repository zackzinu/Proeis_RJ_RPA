using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proeis_RJ___RPA_Std.Entities
{
    internal class Horarios
    {
        public int Hora { get; set; }
        public int Minuto { get; set; }
        public Horarios(string hora, string minuto)
        {
            Hora = int.Parse(hora);
            Minuto = int.Parse(minuto);
        }
        //public ObservableCollection<Hr> Hrs => new ObservableCollection<Hr>
        //    {
        //        new Hr(6, "6 horas"),
        //        new Hr(7, "7 horas"),
        //        new Hr(8, "8 horas"),
        //        new Hr(9, "9 horas"),
        //        new Hr(10, "10 horas"),
        //        new Hr(11, "11 horas"),
        //        new Hr(12, "12 horas"),
        //        new Hr(13, "13 horas"),
        //        new Hr(14, "14 horas"),
        //        new Hr(15, "15 horas"),
        //        new Hr(16, "16 horas"),
        //        new Hr(17, "17 horas"),
        //        new Hr(18, "18 horas"),
        //        new Hr(19, "19 horas"),
        //        new Hr(20, "20 horas"),
        //        new Hr(21, "21 horas"),
        //        new Hr(22, "22 horas"),
        //        new Hr(23, "23 horas")
        //    };

        //public class Hr
        //{
        //    public int Id { get; set; }
        //    public string Valor { get; set; }

        //    public Hr(int id, string valor)
        //    {
        //        Id = id;
        //        Valor = valor;
        //    }
        //}
    }


}
