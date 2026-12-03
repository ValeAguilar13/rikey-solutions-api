using System.Data;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiWebAPI.Models;

namespace MiWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        // ============================================================
        // 1. INICIO DE SESIÓN (/api/Auth/login)
        // ============================================================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest dto)
        {
            string correo = dto.Correo?.Trim() ?? "";
            string pass = !string.IsNullOrWhiteSpace(dto.Contraseña)
                ? dto.Contraseña.Trim()
                : (dto.Password?.Trim() ?? "");

            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(pass))
            {
                return BadRequest(new { message = "Ingresa tu correo y contraseña." });
            }

            string demoCorreo = _config["DemoLogin:Correo"] ?? "";
            string demoPass = _config["DemoLogin:Password"] ?? "";
            if (!string.IsNullOrEmpty(demoCorreo) &&
                correo.Equals(demoCorreo, StringComparison.OrdinalIgnoreCase) &&
                pass == demoPass)
            {
                return Ok(new
                {
                    idUsuario = 9999,
                    correo = demoCorreo,
                    nombreCompleto = _config["DemoLogin:Nombre"] ?? "Administrador"
                });
            }

            try
            {
                using var conn = new SqlConnection(_config.GetConnectionString("CadenaSQL"));
                using var cmd = new SqlCommand(@"
                    SELECT TOP 1
                        ID_USUARIO,
                        NOMBRE,
                        CORREO,
                        ISNULL(VERIFICADO, 0) AS VERIFICADO
                    FROM dbo.USUARIO
                    WHERE LOWER(CORREO) = LOWER(@CORREO)
                      AND CONTRASEÑA = @CONTRASENA;", conn);

                cmd.Parameters.AddWithValue("@CORREO", correo);
                cmd.Parameters.AddWithValue("@CONTRASENA", pass);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    bool estaVerificado = Convert.ToBoolean(reader["VERIFICADO"]);

                    if (!estaVerificado)
                    {
                        return Unauthorized(new { message = "Tu correo aún no está verificado. Valida el código enviado a tu bandeja." });
                    }

                    return Ok(new
                    {
                        idUsuario = Convert.ToInt32(reader["ID_USUARIO"]),
                        correo = reader["CORREO"]?.ToString() ?? correo,
                        nombreCompleto = reader["NOMBRE"]?.ToString() ?? ""
                    });
                }

                return Unauthorized(new { message = "Correo o contraseña incorrectos." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error SQL en login: {ex.Message}" });
            }
        }

        // ============================================================
        // 2. REGISTRO CON ENVÍO DE CÓDIGO (/api/Auth/registrar)
        // ============================================================
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistroPayload dto)
        {
            string nombre = dto.Nombre?.Trim() ?? "";
            string correo = dto.Correo?.Trim() ?? "";
            string pass = !string.IsNullOrWhiteSpace(dto.Contrasena)
                ? dto.Contrasena.Trim()
                : (!string.IsNullOrWhiteSpace(dto.Contraseña)
                    ? dto.Contraseña.Trim()
                    : (dto.Password?.Trim() ?? ""));

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(pass))
            {
                return BadRequest(new { message = "Todos los campos son obligatorios." });
            }

            string codigo = Random.Shared.Next(100000, 999999).ToString();
            int idUsuario = 0;

            try
            {
                using var conn = new SqlConnection(_config.GetConnectionString("CadenaSQL"));
                await conn.OpenAsync();

                using (var cmdCheck = new SqlCommand(@"
                    SELECT TOP 1 ID_USUARIO, ISNULL(VERIFICADO, 0) AS VERIFICADO
                    FROM dbo.USUARIO
                    WHERE LOWER(CORREO) = LOWER(@CORREO);", conn))
                {
                    cmdCheck.Parameters.AddWithValue("@CORREO", correo);
                    using var rCheck = await cmdCheck.ExecuteReaderAsync();
                    if (await rCheck.ReadAsync())
                    {
                        int idExistente = Convert.ToInt32(rCheck["ID_USUARIO"]);
                        bool estaVerificado = Convert.ToBoolean(rCheck["VERIFICADO"]);

                        if (estaVerificado)
                        {
                            return BadRequest(new { message = "Ese correo ya está registrado y verificado." });
                        }

                        idUsuario = idExistente;
                    }
                }

                if (idUsuario > 0)
                {
                    using var cmdUpd = new SqlCommand(@"
                        UPDATE dbo.USUARIO
                        SET NOMBRE = @NOMBRE,
                            CONTRASEÑA = @CONTRASENA,
                            CODIGO_VERIFICACION = @CODIGO,
                            EXPIRACION_CODIGO = DATEADD(MINUTE, 15, GETUTCDATE()),
                            FECHA_ULTIMA_MODIFICACION = GETDATE()
                        WHERE ID_USUARIO = @ID;", conn);

                    cmdUpd.Parameters.AddWithValue("@NOMBRE", nombre);
                    cmdUpd.Parameters.AddWithValue("@CONTRASENA", pass);
                    cmdUpd.Parameters.AddWithValue("@CODIGO", codigo);
                    cmdUpd.Parameters.AddWithValue("@ID", idUsuario);
                    await cmdUpd.ExecuteNonQueryAsync();
                }
                else
                {
                    using var cmdIns = new SqlCommand(@"
                        INSERT INTO dbo.USUARIO
                            (NOMBRE, CORREO, CONTRASEÑA, FECHA_ULTIMA_MODIFICACION, CODIGO_VERIFICACION, EXPIRACION_CODIGO, VERIFICADO)
                        VALUES
                            (@NOMBRE, @CORREO, @CONTRASENA, GETDATE(), @CODIGO, DATEADD(MINUTE, 15, GETUTCDATE()), 0);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);

                    cmdIns.Parameters.AddWithValue("@NOMBRE", nombre);
                    cmdIns.Parameters.AddWithValue("@CORREO", correo);
                    cmdIns.Parameters.AddWithValue("@CONTRASENA", pass);
                    cmdIns.Parameters.AddWithValue("@CODIGO", codigo);

                    object? scalar = await cmdIns.ExecuteScalarAsync();
                    idUsuario = Convert.ToInt32(scalar);
                }
            }
            catch (Exception dbEx)
            {
                return StatusCode(500, new { message = $"Error SQL al registrar: {dbEx.Message}" });
            }

            try
            {
                await EnviarCorreoCodigoAsync(correo, nombre, codigo);
            }
            catch (Exception smtpEx)
            {
                return StatusCode(500, new { message = $"Usuario guardado, pero falló el envío de correo: {smtpEx.Message}" });
            }

            return Ok(new
            {
                idUsuario,
                correoDestino = correo,
                message = "Código enviado al correo."
            });
        }

        // ============================================================
        // 3. VALIDACIÓN DE CÓDIGO (/api/Auth/verificar-codigo)
        // ============================================================
        [HttpPost("verificar-codigo")]
        public async Task<IActionResult> VerificarCodigo([FromBody] VerificacionCodigoRequest dto)
        {
            try
            {
                using var conn = new SqlConnection(_config.GetConnectionString("CadenaSQL"));
                using var cmd = new SqlCommand(@"
                    UPDATE dbo.USUARIO
                    SET VERIFICADO = 1,
                        CODIGO_VERIFICACION = NULL,
                        EXPIRACION_CODIGO = NULL,
                        FECHA_ULTIMA_MODIFICACION = GETDATE()
                    WHERE ID_USUARIO = @ID
                      AND CODIGO_VERIFICACION = @CODIGO
                      AND EXPIRACION_CODIGO >= GETUTCDATE();", conn);

                cmd.Parameters.AddWithValue("@ID", dto.IdUsuario);
                cmd.Parameters.AddWithValue("@CODIGO", dto.Codigo.Trim());

                await conn.OpenAsync();
                int filas = await cmd.ExecuteNonQueryAsync();

                if (filas == 0)
                {
                    return BadRequest(new { message = "El código es incorrecto o ya expiró." });
                }

                return Ok(new { message = "Cuenta verificada correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error SQL al verificar código: {ex.Message}" });
            }
        }

        // ============================================================
        // 4. ENVÍO DE CORREO POR API HTTPS DE BREVO (Puerto 443)
        // ============================================================
        private async Task EnviarCorreoCodigoAsync(string correoDestino, string nombre, string codigo)
        {
            string apiKey = (_config["SmtpSettings:BrevoApiKey"] ?? "").Trim();
            string correoEmisor = (_config["SmtpSettings:CorreoEmisor"] ?? "").Trim();
            string nombreEmisor = _config["SmtpSettings:NombreEmisor"] ?? "Rikey Solutions MX";

            if (string.IsNullOrWhiteSpace(apiKey) || !apiKey.StartsWith("xkeysib-"))
            {
                throw new InvalidOperationException("Falta configurar una BrevoApiKey válida (empieza con xkeysib-) en appsettings.json.");
            }

            if (string.IsNullOrWhiteSpace(correoEmisor))
            {
                throw new InvalidOperationException("Falta configurar CorreoEmisor en appsettings.json.");
            }

            try
            {
                using var handler = new SocketsHttpHandler
                {
                    ConnectTimeout = TimeSpan.FromSeconds(15),
                    UseProxy = false
                };

                using var http = new HttpClient(handler)
                {
                    Timeout = TimeSpan.FromSeconds(30)
                };

                http.DefaultRequestHeaders.Add("api-key", apiKey);
                http.DefaultRequestHeaders.Add("accept", "application/json");

                var payload = new
                {
                    sender = new { name = nombreEmisor, email = correoEmisor },
                    to = new[] { new { email = correoDestino, name = nombre } },
                    subject = $"{codigo} es tu código de verificación - Rikey Solutions MX",
                    htmlContent = $@"
                        <div style='font-family:Arial,sans-serif;background:#0f1626;color:#e0e0e0;padding:24px;border-radius:10px;max-width:480px;'>
                            <h2 style='color:#00f0ff;margin-top:0;'>Rikey Solutions MX</h2>
                            <p>Hola <strong>{nombre}</strong>,</p>
                            <p>Usa el siguiente código para validar tu correo y activar tu cuenta (expira en 15 minutos):</p>
                            <div style='font-size:32px;font-weight:bold;letter-spacing:6px;color:#0f1626;background:#00f0ff;padding:12px 20px;text-align:center;border-radius:8px;margin:20px 0;'>
                                {codigo}
                            </div>
                            <p style='font-size:12px;color:#94a3b8;'>Si no solicitaste esta cuenta, ignora este mensaje.</p>
                        </div>"
                };

                var response = await http.PostAsJsonAsync("https://api.brevo.com/v3/smtp/email", payload);

                if (!response.IsSuccessStatusCode)
                {
                    string errorDetalle = await response.Content.ReadAsStringAsync();
                    throw new InvalidOperationException($"Error Brevo ({(int)response.StatusCode}): {errorDetalle}");
                }
            }
            catch (Exception ex)
            {
                string detalle = ex.InnerException != null ? $"{ex.Message} -> {ex.InnerException.Message}" : ex.Message;
                throw new InvalidOperationException(detalle, ex);
            }
        }
    }

    public class RegistroPayload : RegistroUsuarioRequest
    {
        public string? Contrasena { get; set; }
        public string? Contraseña { get; set; }
        public string? Password { get; set; }
    }
}