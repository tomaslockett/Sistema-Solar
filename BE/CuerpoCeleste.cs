using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class CuerpoCeleste
    {
        public int Id {get; set; }
        public string Nombre {get; set; }
        public TipoCuerpo TipoCuerpo {get; set; }
        public List<CuerpoCeleste> Satelites {get; set; }
        public CuerpoCeleste()
        {
            Satelites = new List<CuerpoCeleste>();
        }

    }
}
