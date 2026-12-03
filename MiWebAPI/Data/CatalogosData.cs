using System.Data;
using System.Data.SqlClient;

namespace MiWebAPI.Data
{
    public class CatalogosData
    {
        private readonly string _cadenaSQL;

        public CatalogosData(IConfiguration configuration)
        {
            _cadenaSQL = configuration.GetConnectionString("CadenaSQL")!;
        }

        public List<string> ObtenerMarcas()
        {
            var marcas = new List<string>();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("SELECT NOMBRE FROM MARCA ORDER BY NOMBRE", conexion))
                {
                    cmd.CommandType = CommandType.Text;
                    conexion.Open();

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            marcas.Add(dr["NOMBRE"].ToString()!);
                        }
                    }
                }
            }

            return marcas;
        }

        public List<string> ObtenerModelos(string nombreMarca)
        {
            var modelos = new List<string>();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                string query = @"SELECT m.NOMBRE 
                                 FROM MODELO m 
                                 INNER JOIN MARCA ma ON m.ID_MARCA = ma.ID_MARCA 
                                 WHERE ma.NOMBRE = @NOMBRE_MARCA 
                                 ORDER BY m.NOMBRE";

                using (var cmd = new SqlCommand(query, conexion))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@NOMBRE_MARCA", nombreMarca);
                    conexion.Open();

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            modelos.Add(dr["NOMBRE"].ToString()!);
                        }
                    }
                }
            }

            return modelos;
        }
    }
}