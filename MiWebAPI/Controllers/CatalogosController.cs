using Microsoft.AspNetCore.Mvc;
using MiWebAPI.Data;

namespace MiWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogosController : ControllerBase
    {
        private readonly CatalogosData _catalogosData;

        public CatalogosController(IConfiguration configuration)
        {
            _catalogosData = new CatalogosData(configuration);
        }

        [HttpGet("marcas")]
        public IActionResult ObtenerMarcas()
        {
            var marcas = _catalogosData.ObtenerMarcas();
            return Ok(marcas);
        }

        [HttpGet("modelos/{marca}")]
        public IActionResult ObtenerModelos(string marca)
        {
            var modelos = _catalogosData.ObtenerModelos(marca);
            return Ok(modelos);
        }
    }
}