using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopluTasimaSistemi
{
    public interface ITasimaAraci
    {
        int Kapasite { get; set; }
        int GuzergahNo { get; set; }

        string YolcuAl();
        string UcretTahsilEt();
    }
}