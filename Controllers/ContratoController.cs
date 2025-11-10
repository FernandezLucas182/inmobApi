using inmobApi.Modelo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace inmobApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Requiere autenticación para todos los endpoints de este controlador
    public class ContratoController : ControllerBase
    {
        private readonly DataContext _context;

        public ContratoController(DataContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene los contratos y sus pagos para un inmueble específico del propietario autenticado.
        /// </summary>
        /// <param name="idInmueble">El ID del inmueble a consultar.</param>
        /// <returns>Una lista de contratos con sus inquilinos y pagos asociados.</returns>
        [HttpGet("inmuebles/{idInmueble}")]
        public async Task<IActionResult> ListarContratosPorInmueble(int idInmueble)
        {
            try
            {
                var propietarioId = int.Parse(User.Identity?.Name ?? "0");

                // 1. Verificamos que el inmueble pertenece al propietario autenticado
                var inmueble = await _context.Inmueble
                    .FirstOrDefaultAsync(i => i.IdInmueble == idInmueble && i.PropietarioId == propietarioId);

                if (inmueble == null)
                {
                    return Unauthorized("El inmueble no pertenece al propietario o no existe.");
                }

                // 2. Obtenemos los contratos de ese inmueble, incluyendo inquilinos y pagos

                var contratos = await _context.Contrato
                    .Include(c => c.Inmueble)
                    .Include(c => c.Inquilino)
                    .Where(c => c.IdInmueble == idInmueble)
                    .Select(c => new // Usamos Select para dar forma a la respuesta
                    {
                        c.IdContrato,
                        c.FechaInicio,
                        c.FechaFin,
                        c.Monto,
                        c.Estado,
                        Inquilino = new
                        {
                            c.Inquilino.IdInquilino,
                            c.Inquilino.Nombre,
                            c.Inquilino.Apellido,
                            c.Inquilino.Email
                        },
                        Pagos = _context.Pago
                            .Where(p => p.IdContrato == c.IdContrato)
                            .OrderBy(p => p.NroPago)
                            .ToList()
                    })
                    .ToListAsync();

                if (!contratos.Any())
                {
                    return NotFound("No se encontraron contratos para este inmueble.");
                }

                return Ok(contratos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Mensaje = "Ocurrió un error al obtener los contratos.", Error = ex.Message });
            }
        }
    }
}