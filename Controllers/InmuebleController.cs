using inmobApi.DTOs;
using inmobApi.Modelo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace inmobApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Requiere autenticación para todos los endpoints
    public class InmuebleController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly IWebHostEnvironment _environment;

        public InmuebleController(DataContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        /// <summary>
        /// Obtiene todos los inmuebles que pertenecen al propietario autenticado.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ObtenerPorPropietario()
        {
            try
            {
                var propietarioId = int.Parse(User.Identity.Name);
                var inmuebles = await _context.Inmueble
                                        .Where(i => i.PropietarioId == propietarioId)
                                        .ToListAsync();
                return Ok(inmuebles);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Mensaje = "Error al obtener los inmuebles.", Error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene un inmueble específico por su ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            try
            {
                var propietarioId = int.Parse(User.Identity.Name);
                var inmueble = await _context.Inmueble
                                        .Include(i => i.Tipo) // Incluye el tipo de inmueble
                                        .FirstOrDefaultAsync(i => i.IdInmueble == id && i.PropietarioId == propietarioId);

                if (inmueble == null)
                {
                    return NotFound("Inmueble no encontrado o no pertenece al propietario.");
                }

                return Ok(inmueble);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Mensaje = "Error al obtener el inmueble.", Error = ex.Message });
            }
        }

        /// <summary>
        /// Agrega un nuevo inmueble para el propietario autenticado.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AgregarInmueble([FromForm] Inmueble inmueble, IFormFile? imagenFile)
        {
            try
            {
                var propietarioId = int.Parse(User.Identity.Name);
                inmueble.PropietarioId = propietarioId;

                if (imagenFile != null && imagenFile.Length > 0)
                {
                    // Genera un nombre de archivo único para evitar colisiones
                    var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsDir))
                    {
                        Directory.CreateDirectory(uploadsDir);
                    }
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + imagenFile.FileName;
                    string filePath = Path.Combine(uploadsDir, uniqueFileName);

                    // Guarda el archivo en el servidor
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imagenFile.CopyToAsync(fileStream);
                    }

                    // Guarda la ruta de acceso al archivo en el modelo
                    // Se guarda la ruta relativa para poder accederla desde el cliente
                    inmueble.Imagen = Path.Combine("/uploads", uniqueFileName).Replace('\\', '/');
                }
                else
                {
                    inmueble.Imagen = "";
                }

                await _context.Inmueble.AddAsync(inmueble);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(ObtenerPorId), new { id = inmueble.IdInmueble }, inmueble);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Mensaje = "Error al agregar el inmueble.", Error = ex.Message });
            }
        }

        /// <summary>
        /// Edita el estado (Habilitado/Deshabilitado) de un inmueble.
        /// </summary>
        [HttpPut("estado/{id}")]
        public async Task<IActionResult> EditarEstado(int id, [FromBody] InmuebleEstadoDto estadoDto)
        {
            try
            {
                var propietarioId = int.Parse(User.Identity.Name);
                var inmueble = await _context.Inmueble.FirstOrDefaultAsync(i => i.IdInmueble == id && i.PropietarioId == propietarioId);

                if (inmueble == null)
                {
                    return NotFound("Inmueble no encontrado o no pertenece al propietario.");
                }

                inmueble.Habilitado = estadoDto.Habilitado;
                _context.Inmueble.Update(inmueble);
                await _context.SaveChangesAsync();

                return Ok(new { Mensaje = "Estado del inmueble actualizado correctamente.", inmueble });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Mensaje = "Error al editar el estado del inmueble.", Error = ex.Message });
            }
        }
    }
}