using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLLTipo
    {
        public MapperCuerpos MapperCuerpos = new MapperCuerpos();
        public MapperTipo MapperTipo = new MapperTipo();

        public List<TipoCuerpo> Listar()
        {
            return MapperTipo.Listar();
        }

    }
}
