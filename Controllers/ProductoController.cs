using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamenParcial2.Models;

namespace ExamenParcial2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly ProductosContext _baseDatos;

        public ProductosController(ProductosContext baseDatos)
        {
            _baseDatos = baseDatos;
        }

        // Método GET ListaProductos para consultar todos los productos de la BD.
        [HttpGet]
        [Route("ListaProductos")]
        public async Task<IActionResult> Lista()
        {
            var listaProductos = await _baseDatos.Productos.ToListAsync();
            return Ok(listaProductos);
        }

        // Método GET para consultar un producto puntual por su Id.
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var producto = await _baseDatos.Productos
                .FirstOrDefaultAsync(p => p.idProducto == id);

            if (producto == null)
            {
                return NotFound();
            }

            return Ok(producto);
        }

        // Método GET para filtrar por nombre y categoria
        [HttpGet]
        [Route("Buscar")]
        public async Task<IActionResult> Buscar([FromQuery] string? nombre, [FromQuery] string? categoria)
        {
            var consulta = _baseDatos.Productos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                consulta = consulta.Where(p => p.Nombre != null && p.Nombre.Contains(nombre));
            }

            if (!string.IsNullOrWhiteSpace(categoria) && categoria != "Todas")
            {
                consulta = consulta.Where(p => p.Categoria != null && p.Categoria.Contains(categoria));
            }

            var resultado = await consulta.ToListAsync();
            return Ok(resultado);
        }
    }
}
