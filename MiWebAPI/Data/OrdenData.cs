using MiWebAPI.Models;
using System.Data;
using System.Data.SqlClient;

namespace MiWebAPI.Data
{
    public class OrdenData
    {
        private readonly string _cadenaSQL;

        public OrdenData(IConfiguration configuration)
        {
            _cadenaSQL = configuration.GetConnectionString("CadenaSQL")!;
        }

        public (bool Exito, int IdOrden, string Folio) RegistrarOrden(OrdenIngreso orden)
        {
            string folioGenerado = string.IsNullOrWhiteSpace(orden.Folio)
                ? $"ORD-{DateTime.Now:yyyyMMddHHmmss}"
                : orden.Folio.Trim();
            if (folioGenerado.Length > 50)
                folioGenerado = folioGenerado.Substring(0, 50);

            string fallaSegura = orden.Falla.Trim();
            if (fallaSegura.Length > 250)
                fallaSegura = fallaSegura.Substring(0, 250);

            string servicioSeguro = string.IsNullOrWhiteSpace(orden.Servicio)
                ? "Diagnóstico / Revisión"
                : orden.Servicio.Trim();
            if (servicioSeguro.Length > 500)
                servicioSeguro = servicioSeguro.Substring(0, 500);

            string refaccionSegura = string.IsNullOrWhiteSpace(orden.Refaccion)
                ? "Original"
                : orden.Refaccion.Trim();
            if (refaccionSegura.Length > 50)
                refaccionSegura = refaccionSegura.Substring(0, 50);

            string esteticaCompleta = $"{orden.Estado} | Firma: {orden.Firma}";
            if (esteticaCompleta.Length > 255)
                esteticaCompleta = esteticaCompleta.Substring(0, 255);

            string imeiSeguro = string.IsNullOrWhiteSpace(orden.Imei)
                ? "N/A"
                : orden.Imei.Trim();
            if (imeiSeguro.Length > 50)
                imeiSeguro = imeiSeguro.Substring(0, 50);

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Orden_RegistrarIngreso", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@NOMBRE_CLIENTE", orden.Nombre.Trim());
                    cmd.Parameters.AddWithValue("@APELLIDO_CLIENTE", string.IsNullOrWhiteSpace(orden.Apellido) ? "S/A" : orden.Apellido.Trim());
                    cmd.Parameters.AddWithValue("@TELEFONO_CLIENTE", orden.Telefono.Trim());
                    cmd.Parameters.AddWithValue("@NOMBRE_MARCA", orden.Marca.Trim());
                    cmd.Parameters.AddWithValue("@NOMBRE_MODELO", orden.Modelo.Trim());
                    cmd.Parameters.AddWithValue("@COLOR", string.IsNullOrWhiteSpace(orden.Color) ? "No especificado" : orden.Color.Trim());
                    cmd.Parameters.AddWithValue("@IMEI", imeiSeguro);
                    cmd.Parameters.AddWithValue("@ESTETICA_DESCRIPCION", esteticaCompleta);
                    cmd.Parameters.AddWithValue("@ID_USUARIO", orden.IdUsuario > 0 ? orden.IdUsuario : 1);
                    cmd.Parameters.AddWithValue("@FOLIO", folioGenerado);
                    cmd.Parameters.AddWithValue("@DESCRIPCION_DE_FALLA", fallaSegura);
                    cmd.Parameters.AddWithValue("@SERVICIO", servicioSeguro);
                    cmd.Parameters.AddWithValue("@COSTO", orden.Costo);
                    cmd.Parameters.AddWithValue("@ID_STATUS_INICIAL", 1);
                    cmd.Parameters.AddWithValue("@ID_REFACCION", refaccionSegura);

                    conexion.Open();

                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            int idOrden = Convert.ToInt32(dr["ID_ORDEN"]);
                            string folio = dr["FOLIO"].ToString()!;
                            return (true, idOrden, folio);
                        }
                    }
                }
            }

            return (false, 0, string.Empty);
        }

        public List<Orden> ListarOrdenes()
        {
            var lista = new List<Orden>();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Orden_Listar", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conexion.Open();

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Orden
                            {
                                IdOrden = Convert.ToInt32(dr["ID_ORDEN"]),
                                Folio = dr["FOLIO"].ToString()!,
                                FechaCreacion = Convert.ToDateTime(dr["FECHA_CREACION"]),
                                Cliente = dr["CLIENTE"].ToString()!,
                                Telefono = dr["TELEFONO"].ToString()!,
                                Marca = dr["MARCA"].ToString()!,
                                Modelo = dr["MODELO"].ToString()!,
                                Color = dr["COLOR"]?.ToString() ?? "",
                                Imei = dr["IMEI"]?.ToString() ?? "N/A",
                                Falla = dr["DESCRIPCION_DE_FALLA"]?.ToString() ?? "",
                                Servicio = dr["SERVICIO"]?.ToString() ?? "",
                                Refaccion = dr["REFACCION"]?.ToString() ?? "",
                                Costo = Convert.ToDecimal(dr["COSTO"]),
                                IdStatus = Convert.ToInt32(dr["ID_STATUS"]),
                                Estatus = dr["ESTATUS"].ToString()!
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public List<StatusItem> ObtenerEstatus()
        {
            var lista = new List<StatusItem>();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("SELECT ID_STATUS, NOMBRE FROM STATUS ORDER BY ID_STATUS", conexion))
                {
                    cmd.CommandType = CommandType.Text;
                    conexion.Open();

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new StatusItem
                            {
                                IdStatus = Convert.ToInt32(dr["ID_STATUS"]),
                                Nombre = dr["NOMBRE"].ToString()!
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool CambiarStatus(int idOrden, int idStatus)
        {
            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Orden_CambiarStatus", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_ORDEN", idOrden);
                    cmd.Parameters.AddWithValue("@ID_STATUS", idStatus);

                    conexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }

        public List<HistorialStatusItem> ObtenerHistorialStatus(int idOrden)
        {
            var historial = new List<HistorialStatusItem>();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Orden_HistorialStatus", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_ORDEN", idOrden);

                    conexion.Open();

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            historial.Add(new HistorialStatusItem
                            {
                                IdOrden = Convert.ToInt32(dr["ID_ORDEN"]),
                                IdStatus = Convert.ToInt32(dr["ID_STATUS"]),
                                StatusNombre = dr["STATUS_NOMBRE"].ToString()!,
                                FechaCambio = Convert.ToDateTime(dr["FECHA_CAMBIO"])
                            });
                        }
                    }
                }
            }

            return historial;
        }

        public object? ObtenerPorId(int idOrden)
        {
            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Orden_ObtenerPorId", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_ORDEN", idOrden);
                    conexion.Open();

                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read()) return null;

                        return new
                        {
                            idOrden = Convert.ToInt32(dr["ID_ORDEN"]),
                            folio = dr["FOLIO"].ToString(),
                            fechaCreacion = Convert.ToDateTime(dr["FECHA_CREACION"]),
                            nombreCliente = dr["NOMBRE_CLIENTE"].ToString(),
                            apellidoCliente = dr["APELLIDO_CLIENTE"].ToString(),
                            cliente = dr["CLIENTE"].ToString(),
                            telefonoCliente = dr["TELEFONO_CLIENTE"].ToString(),
                            marca = dr["MARCA"].ToString(),
                            modelo = dr["MODELO"].ToString(),
                            color = dr["COLOR"].ToString(),
                            imei = dr["IMEI"].ToString(),
                            esteticaDescripcion = dr["ESTETICA_DESCRIPCION"]?.ToString(),
                            descripcionDeFalla = dr["DESCRIPCION_DE_FALLA"].ToString(),
                            servicio = dr["SERVICIO"].ToString(),
                            refaccion = dr["REFACCION"].ToString(),
                            costo = Convert.ToDecimal(dr["COSTO"]),
                            idStatus = Convert.ToInt32(dr["ID_STATUS"]),
                            estatus = dr["ESTATUS"].ToString()
                        };
                    }
                }
            }
        }

        public List<Orden> FiltrarOrdenes(string? busqueda, int? idStatus)
        {
            var lista = new List<Orden>();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Orden_Filtrar", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@BUSQUEDA", string.IsNullOrWhiteSpace(busqueda) ? DBNull.Value : busqueda);
                    cmd.Parameters.AddWithValue("@ID_STATUS", idStatus.HasValue ? idStatus.Value : DBNull.Value);
                    conexion.Open();

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Orden
                            {
                                IdOrden = Convert.ToInt32(dr["ID_ORDEN"]),
                                Folio = dr["FOLIO"].ToString() ?? "",
                                FechaCreacion = Convert.ToDateTime(dr["FECHA_CREACION"]),
                                Cliente = dr["CLIENTE"].ToString() ?? "",
                                Telefono = dr["TELEFONO"].ToString() ?? "",
                                Marca = dr["MARCA"].ToString() ?? "",
                                Modelo = dr["MODELO"].ToString() ?? "",
                                Color = dr["COLOR"]?.ToString() ?? "",
                                Imei = dr["IMEI"]?.ToString() ?? "N/A",
                                Falla = dr["FALLA"]?.ToString() ?? "",
                                Servicio = dr["SERVICIO"]?.ToString() ?? "",
                                Refaccion = dr["REFACCION"]?.ToString() ?? "N/A",
                                Costo = Convert.ToDecimal(dr["COSTO"]),
                                IdStatus = Convert.ToInt32(dr["ID_STATUS"]),
                                Estatus = dr["ESTATUS"].ToString() ?? "Recibido"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool ActualizarOrden(int idOrden, OrdenActualizarRequest req)
        {
            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Orden_Actualizar", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_ORDEN", idOrden);
                    cmd.Parameters.AddWithValue("@NOMBRE_CLIENTE", req.NombreCliente);
                    cmd.Parameters.AddWithValue("@APELLIDO_CLIENTE", req.ApellidoCliente ?? "");
                    cmd.Parameters.AddWithValue("@TELEFONO_CLIENTE", req.TelefonoCliente);
                    cmd.Parameters.AddWithValue("@COLOR", req.Color);
                    cmd.Parameters.AddWithValue("@IMEI", req.Imei);
                    cmd.Parameters.AddWithValue("@DESCRIPCION_DE_FALLA", req.DescripcionDeFalla);
                    cmd.Parameters.AddWithValue("@SERVICIO", req.Servicio);
                    cmd.Parameters.AddWithValue("@COSTO", req.Costo);

                    conexion.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool EliminarOrden(int idOrden)
        {
            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Orden_Eliminar", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_ORDEN", idOrden);

                    conexion.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool AsignarRefaccion(int idOrden, string idRefaccion, decimal? costo)
        {
            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Orden_AsignarRefaccion", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_ORDEN", idOrden);
                    cmd.Parameters.AddWithValue("@ID_REFACCION", string.IsNullOrWhiteSpace(idRefaccion) ? "N/A" : idRefaccion.Trim());
                    cmd.Parameters.AddWithValue("@COSTO", costo.HasValue ? costo.Value : DBNull.Value);

                    conexion.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}