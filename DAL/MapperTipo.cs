using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MapperTipo
    {
        public Acceso Acceso = Acceso.Instancia;
        public List<TipoCuerpo> Listar()
        {
           List<TipoCuerpo> Lista = new List<TipoCuerpo>();
            foreach(DataRow Fila in Acceso.DS.Tables["TIPO"].Rows)
            {
                TipoCuerpo Tipo = new TipoCuerpo();
                Tipo.Id = Convert.ToInt32(Fila["ID_TIPO"]);
                Tipo.Nombre = Fila["TIPO"].ToString();
                Lista.Add(Tipo);
            }
            return Lista;
        }
    }
}
