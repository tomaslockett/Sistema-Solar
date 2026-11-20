using BE;
using System;
using System.Collections.Generic;
using System.Data;

namespace DAL
{
    public class MapperCuerpos
    {
        public Acceso Acceso = Acceso.Instancia;

        public MapperTipo MapperTipo = new MapperTipo();

        public List<CuerpoCeleste> Listar()
        {
            Acceso.Cargar();
            List<CuerpoCeleste> Lista = new List<CuerpoCeleste>();
            List<TipoCuerpo> Tipos = MapperTipo.Listar();
            foreach (DataRow FILA in Acceso.DS.Tables["CUERPO_CELESTE"].Rows)
            {
                int id = Convert.ToInt32(FILA["ID_TIPO"]);
                CuerpoCeleste cuerpo = new CuerpoCeleste();
                cuerpo.Id = Convert.ToInt32(FILA["ID_CUERPO"]);
                cuerpo.Nombre = FILA["NOMBRE"].ToString();
                cuerpo.TipoCuerpo = Tipos.Find(t => t.Id == id);
                Lista.Add(cuerpo);
            }

            foreach (DataRow FILA in Acceso.DS.Tables["SATELITE"].Rows)
            {
                int idPlaneta = Convert.ToInt32(FILA["ID_PLANETA"]);
                int idSatelite = Convert.ToInt32(FILA["ID_SATELITE"]);

                CuerpoCeleste planeta = Lista.Find(p => p.Id == idPlaneta);
                CuerpoCeleste satelite = Lista.Find(s => s.Id == idSatelite);

                if (planeta != null && satelite != null)
                {
                    planeta.Satelites.Add(satelite);
                }
            }
            return Lista;

        }

        public void Alta(CuerpoCeleste cuerpo)
        {
            DataTable DT = Acceso.DS.Tables["CUERPO_CELESTE"];
            DataRow fila = DT.NewRow();
            fila["NOMBRE"] = cuerpo.Nombre;
            fila["ID_TIPO"] = cuerpo.TipoCuerpo.Id;
            DT.Rows.Add(fila);
            Acceso.Guardar("CUERPO_CELESTE");
        }
        public void Modificar(CuerpoCeleste cuerpo)
        {
            DataRow Fila = Acceso.DS.Tables["CUERPO_CELESTE"].Rows.Find(cuerpo.Id);
            Fila["NOMBRE"] = cuerpo.Nombre;
            Fila["ID_TIPO"] = cuerpo.TipoCuerpo.Id;
            Acceso.Guardar("CUERPO_CELESTE");

        }

        public void Baja(CuerpoCeleste cuerpo)
        {
            DataRow Fila = Acceso.DS.Tables["CUERPO_CELESTE"].Rows.Find(cuerpo.Id);
            if (Fila != null)
            {
                Fila.Delete();
                Acceso.Guardar("CUERPO_CELESTE");
            }
        }

        public void AgregarSatelite(int idPlaneta, int idSatelite)
        {
            DataTable DT = Acceso.DS.Tables["SATELITE"];
            if (DT.Rows.Find(new object[] { idPlaneta, idSatelite }) != null)
            {
                throw new Exception("El satelite ya existe para este planeta");
            }
            DT.Rows.Add(idPlaneta, idSatelite);
            Acceso.Guardar("SATELITE");
        }

        public void QuitarSatelite(int idPlaneta, int idSatelite)
        {
            DataRow fila = Acceso.DS.Tables["SATELITE"].Rows.Find(new Object[] { idPlaneta, idSatelite });
            if (fila != null)
            {
                fila.Delete();
                Acceso.Guardar("SATELITE");
            }
        }
    }
}
