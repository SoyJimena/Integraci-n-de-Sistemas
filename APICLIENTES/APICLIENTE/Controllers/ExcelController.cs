using Microsoft.AspNetCore.Mvc;
using Services;

namespace APICLIENTE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExcelController : ControllerBase
    {
        private readonly ExcelService _excelService;

        // Constructor con inyección de dependencias
        public ExcelController(ExcelService excelService)
        {
            _excelService = excelService;
        }

        // Acción que utiliza ExcelService
        [HttpGet("leer")]
        public IActionResult LeerArchivosYRelacionar()
        {
            var datos = _excelService.LeerArchivosYRelacionar();
            return Ok(datos);
        }
    }
}
