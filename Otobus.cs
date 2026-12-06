using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopluTasimaSistemi
{
    public class Otobus : ITasimaAraci
    {
        public int Kapasite { get; set; }
        public int GuzergahNo { get; set; }

        public string YolcuAl()
        {
            return "Otobus yolcu aldi.";
        }

        public string UcretTahsilEt()
        {
            return "Otobus kart okuyarak ucret tahsil etti.";
        }
    }
}