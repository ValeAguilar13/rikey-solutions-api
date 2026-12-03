using Microsoft.AspNetCore.Mvc;
using MiWebAPI.Data;
using MiWebAPI.Models;

namespace MiWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdenController : ControllerBase
    {
        private readonly OrdenData _ordenData;

        public OrdenController(IConfiguration configuration)
        {
            _ordenData = new OrdenData(configuration);
        }

        [HttpGet]
        public IActionResult ObtenerOrdenes()
        {
            try { return Ok(_ordenData.ListarOrdenes()); }
            catch (Exception ex) { return StatusCode(500, new { exito = false, mensaje = $"Error SQL: {ex.Message}" }); }
        }

        [HttpGet("{idOrden:int}")]
        public IActionResult ObtenerOrdenPorId(int idOrden)
        {
            if (idOrden <= 0) return BadRequest(new { exito = false, mensaje = "ID inválido." });
            try
            {
                var orden = _ordenData.ObtenerPorId(idOrden);
                return orden == null
                    ? NotFound(new { exito = false, mensaje = $"No se encontró la orden #{idOrden}." })
                    : Ok(orden);
            }
            catch (Exception ex) { return StatusCode(500, new { exito = false, mensaje = $"Error SQL: {ex.Message}" }); }
        }

        [HttpGet("filtrar")]
        public IActionResult FiltrarOrdenes([FromQuery] string? busqueda, [FromQuery] int? idStatus)
        {
            try { return Ok(_ordenData.FiltrarOrdenes(busqueda, idStatus)); }
            catch (Exception ex) { return StatusCode(500, new { exito = false, mensaje = $"Error SQL: {ex.Message}" }); }
        }

        [HttpGet("estatus")]
        public IActionResult ObtenerEstatus()
        {
            try { return Ok(_ordenData.ObtenerEstatus()); }
            catch (Exception ex) { return StatusCode(500, new { exito = false, mensaje = $"Error SQL: {ex.Message}" }); }
        }

        [HttpGet("{idOrden:int}/historial")]
        public IActionResult ObtenerHistorialStatus(int idOrden)
        {
            if (idOrden <= 0) return BadRequest(new { exito = false, mensaje = "ID inválido." });
            try { return Ok(_ordenData.ObtenerHistorialStatus(idOrden)); }
            catch (Exception ex) { return StatusCode(500, new { exito = false, mensaje = $"Error SQL: {ex.Message}" }); }
        }

        [HttpPost]
        public IActionResult GuardarOrden([FromBody] OrdenIngreso orden)
        {
            if (orden == null)
                return BadRequest(new { exito = false, mensaje = "Datos nulos recibidos." });

            if (orden.Costo < 0)
                return BadRequest(new { exito = false, mensaje = "El costo no puede ser negativo." });

            string telLimpio = (orden.Telefono ?? "").Trim();
            if (telLimpio.Length != 10 || !telLimpio.All(char.IsDigit))
                return BadRequest(new { exito = false, mensaje = "El teléfono debe contener exactamente 10 dígitos numéricos." });

            string imeiLimpio = (orden.Imei ?? "").Trim();
            if (string.IsNullOrWhiteSpace(imeiLimpio) || imeiLimpio.Equals("N/A", StringComparison.OrdinalIgnoreCase) || imeiLimpio.Length < 10)
                return BadRequest(new { exito = false, mensaje = "El IMEI es obligatorio y debe ser válido (mínimo 10 caracteres)." });

            try
            {
                var resultado = _ordenData.RegistrarOrden(orden);
                return resultado.Exito
                    ? Ok(new { exito = true, mensaje = "Orden creada exitosamente", idOrden = resultado.IdOrden, folio = resultado.Folio })
                    : StatusCode(500, new { exito = false, mensaje = "No se obtuvo confirmación de SQL Server." });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase) ||
                    ex.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) ||
                    ex.Message.Contains("duplicada", StringComparison.OrdinalIgnoreCase) ||
                    ex.Message.Contains("folio", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new { exito = false, mensaje = "El folio ya está registrado" });
                }

                return StatusCode(500, new { exito = false, mensaje = $"Error SQL: {ex.Message}" });
            }
        }

        [HttpPut("{idOrden:int}")]
        public IActionResult ActualizarOrden(int idOrden, [FromBody] OrdenActualizarRequest request)
        {
            if (idOrden <= 0 || request == null)
                return BadRequest(new { exito = false, mensaje = "Datos inválidos." });

            if (request.Costo < 0)
                return BadRequest(new { exito = false, mensaje = "El costo no puede ser negativo." });

            string telLimpio = (request.TelefonoCliente ?? "").Trim();
            if (telLimpio.Length != 10 || !telLimpio.All(char.IsDigit))
                return BadRequest(new { exito = false, mensaje = "El teléfono debe contener exactamente 10 dígitos numéricos." });

            string imeiLimpio = (request.Imei ?? "").Trim();
            if (string.IsNullOrWhiteSpace(imeiLimpio) || imeiLimpio.Equals("N/A", StringComparison.OrdinalIgnoreCase) || imeiLimpio.Length < 10)
                return BadRequest(new { exito = false, mensaje = "El IMEI es obligatorio y debe ser válido (mínimo 10 caracteres)." });

            try
            {
                return _ordenData.ActualizarOrden(idOrden, request)
                    ? Ok(new { exito = true, mensaje = "Orden actualizada correctamente." })
                    : NotFound(new { exito = false, mensaje = $"No se pudo actualizar la orden #{idOrden}." });
            }
            catch (Exception ex) { return StatusCode(500, new { exito = false, mensaje = $"Error SQL: {ex.Message}" }); }
        }

        [HttpPut("estatus")]
        public IActionResult CambiarStatus([FromBody] CambioStatusRequest request)
        {
            if (request == null || request.IdOrden <= 0 || request.IdStatus <= 0)
                return BadRequest(new { exito = false, mensaje = "Datos inválidos." });

            try
            {
                return _ordenData.CambiarStatus(request.IdOrden, request.IdStatus)
                    ? Ok(new { exito = true, mensaje = "Estatus actualizado correctamente." })
                    : StatusCode(500, new { exito = false, mensaje = "No se pudo actualizar el estatus." });
            }
            catch (Exception ex) { return StatusCode(500, new { exito = false, mensaje = $"Error SQL: {ex.Message}" }); }
        }

        [HttpPut("{idOrden:int}/refaccion")]
        public IActionResult AsignarRefaccion(int idOrden, [FromBody] AsignarRefaccionRequest request)
        {
            if (idOrden <= 0 || request == null || string.IsNullOrWhiteSpace(request.IdRefaccion))
                return BadRequest(new { exito = false, mensaje = "Debes indicar el ID de orden y la refacción." });

            if (request.Costo.HasValue && request.Costo.Value < 0)
                return BadRequest(new { exito = false, mensaje = "El costo de la refacción no puede ser negativo." });

            try
            {
                if (_ordenData.AsignarRefaccion(idOrden, request.IdRefaccion, request.Costo))
                    return Ok(new { exito = true, mensaje = "Refacción asignada correctamente." });

                return NotFound(new { exito = false, mensaje = $"No se encontró la orden #{idOrden}." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { exito = false, mensaje = $"Error SQL: {ex.Message}" });
            }
        }

        [HttpDelete("{idOrden:int}")]
        public IActionResult EliminarOrden(int idOrden)
        {
            if (idOrden <= 0) return BadRequest(new { exito = false, mensaje = "ID inválido." });
            try
            {
                return _ordenData.EliminarOrden(idOrden)
                    ? Ok(new { exito = true, mensaje = $"Orden #{idOrden} eliminada permanentemente." })
                    : NotFound(new { exito = false, mensaje = $"No se encontró la orden #{idOrden}." });
            }
            catch (Exception ex) { return StatusCode(500, new { exito = false, mensaje = $"Error SQL: {ex.Message}" }); }
        }
    }
}