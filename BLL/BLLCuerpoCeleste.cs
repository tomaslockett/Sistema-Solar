using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLLCuerpoCeleste
    {
        public MapperCuerpos MapperCuerpos = new MapperCuerpos();
 
        public List<CuerpoCeleste> Listar()
        {
            return MapperCuerpos.Listar();
        }

        public List<CuerpoCeleste> ListarSatelite()
        {
            return MapperCuerpos.Listar().Where(c => c.TipoCuerpo.Nombre == "Satelite").ToList();
        }

        public void Agregar(CuerpoCeleste cuerpo)
        {
            MapperCuerpos.Alta(cuerpo);
        }

        public void Modificar(CuerpoCeleste cuerpo)
        {
            MapperCuerpos.Modificar(cuerpo);
        }

        public void Baja(CuerpoCeleste cuerpo)
        {
            if(cuerpo.Satelites.Count > 0)
            {
                throw new Exception("No se puede eliminar un cuerpo celeste que tenga satelites asociados.");
            }
            MapperCuerpos.Baja(cuerpo);
        }

        public void Asignarsatelite(CuerpoCeleste cuerpo, CuerpoCeleste satelite)
        {
            if(cuerpo == null || satelite == null)
            {
                throw new Exception("No se puede asignar un satelite a un cuerpo celeste nulo.");
            }
            if(cuerpo.TipoCuerpo.Nombre == "Estrella")
            {
                throw new Exception("No se puede asignar un estrella a nada");
            }
            if (cuerpo.TipoCuerpo.Nombre != "Planeta")
            {
                throw new Exception("No se puede asignar un satelite a otro satelite.");
            }
            if(satelite.TipoCuerpo.Nombre != "Satelite")
            {
                throw new Exception("No se puede asignar un satelite a otro satelite.");
            }
            
            if (MapperCuerpos.Listar().Any(c => c.Satelites.Any(s => s.Id == satelite.Id)))
            {
                throw new Exception("No se puede asignar un satelite a otro satelite.");
            }
            MapperCuerpos.AgregarSatelite(cuerpo.Id, satelite.Id);
        }

        public void QuitarSatelite(CuerpoCeleste cuerpo, CuerpoCeleste satelite)
        {
            if(cuerpo == null || satelite == null)
            {
                throw new Exception("No se puede quitar un satelite de un cuerpo celeste nulo.");
            }
            MapperCuerpos.QuitarSatelite(cuerpo.Id, satelite.Id);
        }
    }
}
