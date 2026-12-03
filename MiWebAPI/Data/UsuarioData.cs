using MiWebAPI.Models;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;

namespace MiWebAPI.Data
{
    public class UsuarioData
    {
        private readonly string _cadenaSQL;

        public UsuarioData(IConfiguration configuration)
        {
            _cadenaSQL = configuration.GetConnectionString("CadenaSQL")!;
        }

        public async Task<List<USUARIO>> Lista()
        {
            var lista = new List<USUARIO>();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Usuario_Consultar", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conexion.OpenAsync();

                    using (var dr = await cmd.ExecuteReaderAsync())
                    {
                        while (await dr.ReadAsync())
                        {
                            lista.Add(new USUARIO
                            {
                                IdUsuario = Convert.ToInt32(dr["ID_USUARIO"]),
                                Nombre = dr["NOMBRE"].ToString()!,
                                Correo = dr["CORREO"].ToString()!,
                                FechaUltimaModificacion = dr["FECHA_ULTIMA_MODIFICACION"] != DBNull.Value
                                    ? Convert.ToDateTime(dr["FECHA_ULTIMA_MODIFICACION"])
                                    : null
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<USUARIO> Obtener(int id)
        {
            var objeto = new USUARIO();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Usuario_Consultar", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_USUARIO", id);

                    await conexion.OpenAsync();

                    using (var dr = await cmd.ExecuteReaderAsync())
                    {
                        if (await dr.ReadAsync())
                        {
                            objeto.IdUsuario = Convert.ToInt32(dr["ID_USUARIO"]);
                            objeto.Nombre = dr["NOMBRE"].ToString()!;
                            objeto.Correo = dr["CORREO"].ToString()!;
                            objeto.FechaUltimaModificacion = dr["FECHA_ULTIMA_MODIFICACION"] != DBNull.Value
                                ? Convert.ToDateTime(dr["FECHA_ULTIMA_MODIFICACION"])
                                : null;
                        }
                    }
                }
            }
            return objeto;
        }

        public async Task<RespuestaOperacion> Crear(USUARIO objeto)
        {
            var respuesta = new RespuestaOperacion();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Usuario_Guardar", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_USUARIO", DBNull.Value);
                    cmd.Parameters.AddWithValue("@NOMBRE", objeto.Nombre);
                    cmd.Parameters.AddWithValue("@CORREO", objeto.Correo);
                    cmd.Parameters.AddWithValue("@CONTRASEÑA", objeto.Contraseña);

                    await conexion.OpenAsync();

                    using (var dr = await cmd.ExecuteReaderAsync())
                    {
                        if (await dr.ReadAsync())
                        {
                            respuesta.Exito = true;
                            respuesta.Mensaje = "Usuario creado correctamente";
                            respuesta.Objeto = Convert.ToInt32(dr["ID_USUARIO"]);
                        }
                    }
                }
            }
            return respuesta;
        }

        public async Task<RespuestaOperacion> Editar(USUARIO objeto)
        {
            var respuesta = new RespuestaOperacion();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Usuario_Guardar", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_USUARIO", objeto.IdUsuario);
                    cmd.Parameters.AddWithValue("@NOMBRE", objeto.Nombre);
                    cmd.Parameters.AddWithValue("@CORREO", objeto.Correo);
                    cmd.Parameters.AddWithValue("@CONTRASEÑA", string.IsNullOrEmpty(objeto.Contraseña) ? DBNull.Value : objeto.Contraseña);

                    await conexion.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    respuesta.Exito = true;
                    respuesta.Mensaje = "Usuario actualizado correctamente";
                }
            }
            return respuesta;
        }

        public async Task<RespuestaOperacion> Eliminar(int id)
        {
            var respuesta = new RespuestaOperacion();

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Usuario_Eliminar", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_USUARIO", id);

                    await conexion.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    respuesta.Exito = true;
                    respuesta.Mensaje = "Usuario eliminado correctamente";
                }
            }
            return respuesta;
        }

        public async Task<USUARIO?> ValidarLogin(string correo, string contrasena)
        {
            USUARIO? usuario = null;

            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Usuario_ValidarLogin", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CORREO", correo.Trim());
                    cmd.Parameters.AddWithValue("@CONTRASEÑA", contrasena);

                    await conexion.OpenAsync();

                    using (var dr = await cmd.ExecuteReaderAsync())
                    {
                        if (await dr.ReadAsync())
                        {
                            bool tieneVerificado = dr.GetSchemaTable()!
                                .Rows.Cast<DataRow>()
                                .Any(r => r["ColumnName"].ToString() == "VERIFICADO");

                            usuario = new USUARIO
                            {
                                IdUsuario = Convert.ToInt32(dr["ID_USUARIO"]),
                                Nombre = dr["NOMBRE"].ToString()!,
                                Correo = dr["CORREO"].ToString()!,
                                Verificado = !tieneVerificado || Convert.ToBoolean(dr["VERIFICADO"]),
                                FechaUltimaModificacion = dr["FECHA_ULTIMA_MODIFICACION"] != DBNull.Value
                                    ? Convert.ToDateTime(dr["FECHA_ULTIMA_MODIFICACION"])
                                    : null
                            };
                        }
                    }
                }
            }

            return usuario;
        }

        public async Task<(int Resultado, int IdUsuario)> RegistrarUsuarioConCodigo(string nombre, string correo, string contrasena, string codigo)
        {
            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Usuario_RegistrarConCodigo", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NOMBRE", nombre.Trim());
                    cmd.Parameters.AddWithValue("@CORREO", correo.Trim());
                    cmd.Parameters.AddWithValue("@CONTRASEÑA", contrasena);
                    cmd.Parameters.AddWithValue("@CODIGO", codigo);

                    await conexion.OpenAsync();

                    using (var dr = await cmd.ExecuteReaderAsync())
                    {
                        if (await dr.ReadAsync())
                        {
                            int res = Convert.ToInt32(dr["Resultado"]);
                            int idUsuario = Convert.ToInt32(dr["ID_USUARIO"]);
                            return (res, idUsuario);
                        }
                    }
                }
            }

            return (0, 0);
        }

        public async Task<(bool Valido, int IdUsuario, string Nombre, string Correo)> VerificarCodigo(int idUsuario, string codigo)
        {
            using (var conexion = new SqlConnection(_cadenaSQL))
            {
                using (var cmd = new SqlCommand("sp_Usuario_VerificarCodigo", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_USUARIO", idUsuario);
                    cmd.Parameters.AddWithValue("@CODIGO", codigo.Trim());

                    await conexion.OpenAsync();

                    using (var dr = await cmd.ExecuteReaderAsync())
                    {
                        if (await dr.ReadAsync() && Convert.ToInt32(dr["Valido"]) == 1)
                        {
                            int id = Convert.ToInt32(dr["ID_USUARIO"]);
                            string nombre = dr["NOMBRE"].ToString()!;
                            string correo = dr["CORREO"].ToString()!;
                            return (true, id, nombre, correo);
                        }
                    }
                }
            }

            return (false, 0, string.Empty, string.Empty);
        }

        public async Task EnviarCodigoPorCorreoAsync(string correoDestino, string codigo, IConfiguration config)
        {
            string host = config["SmtpSettings:Host"]!;
            int port = int.Parse(config["SmtpSettings:Port"] ?? "587");
            string emisor = config["SmtpSettings:CorreoEmisor"]!;
            string password = config["SmtpSettings:PasswordApp"]!;
            string nombreEmisor = config["SmtpSettings:NombreEmisor"] ?? "Rikey Solutions MX";

            using var mensaje = new MailMessage();
            mensaje.From = new MailAddress(emisor, nombreEmisor);
            mensaje.To.Add(correoDestino);
            mensaje.Subject = $"Código de verificación: {codigo} - Rikey Solutions MX";
            mensaje.IsBodyHtml = true;
            mensaje.Body = $@"
                <div style='font-family: Segoe UI, sans-serif; background:#0f1626; color:#e0e0e0; padding:24px; border-radius:8px; max-width:480px;'>
                    <h2 style='color:#00f0ff; margin-top:0;'>Confirma tu correo</h2>
                    <p>Ingresa el siguiente código de 6 dígitos para activar tu cuenta:</p>
                    <div style='font-size:32px; font-weight:bold; letter-spacing:6px; color:#00f0ff; background:#1b2436; padding:14px; text-align:center; border-radius:6px; margin:16px 0;'>
                        {codigo}
                    </div>
                    <p style='font-size:12px; color:#94a3b8;'>Este código expira en 10 minutos.</p>
                </div>";

            using var smtp = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(emisor, password),
                EnableSsl = true
            };

            await smtp.SendMailAsync(mensaje);
        }
    }
}