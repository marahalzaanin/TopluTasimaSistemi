using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopluTasimaSistemi
{
    public class Metro : ITasimaAraci
    {
        public int Kapasite { get; set; }
        public int GuzergahNo { get; set; }

        public string YolcuAl()
        {
            return "Metro yolcu aldi.";
        }

        public string UcretTahsilEt()
        {
            return "Metro turnike kullanarak ucret tahsil etti.";
        }
    }
}
