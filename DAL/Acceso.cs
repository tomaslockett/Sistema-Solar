using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class Acceso
    {
        public static Acceso Instancia = new Acceso();
        public DataSet DS = new DataSet();
        public string Conexion = @"Data Source=.;Initial Catalog=Parcial;Integrated Security=True;";

        public Acceso()
        {
            Cargar();
        }

        public void Cargar()
        {
            try
            {
                DS = new DataSet();
                foreach (string tabla in new[] { "TIPO", "CUERPO_CELESTE", "SATELITE" })
                {
                    using (SqlDataAdapter DA = new SqlDataAdapter($"SELECT * FROM {tabla}", Conexion))
                    {
                        DA.FillSchema(DS, SchemaType.Source, tabla);
                        DA.Fill(DS, tabla);
                        DataTable DT = DS.Tables[tabla];

                        if (DT.PrimaryKey.Length == 1 && !DT.PrimaryKey[0].AutoIncrement)
                        {
                            int MAX = 0;
                            foreach (DataRow ROW in DT.Rows)
                            {
                                int VAL = Convert.ToInt32(ROW[DT.PrimaryKey[0]]);
                                if (VAL > MAX)
                                {
                                    MAX = VAL;
                                }
                                DT.PrimaryKey[0].AutoIncrement = true;
                                DT.PrimaryKey[0].AutoIncrementSeed = MAX + 1;
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void Guardar(string Tabla)
        {
            try
            {
                using (SqlDataAdapter DA = new SqlDataAdapter($"SELECT * FROM {Tabla}", Conexion))
                using (SqlCommandBuilder CB = new SqlCommandBuilder(DA))
                {
                    DA.Update(DS, Tabla);
                }
                Cargar();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
