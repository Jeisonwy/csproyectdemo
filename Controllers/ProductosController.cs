using Microsoft.AspNetCore.Mvc;
using DemoApi.Models;

namespace DemoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private static List<Producto> productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Mouse", Precio = 50000 },
            new Producto { Id = 2, Nombre = "Teclado", Precio = 120000 }
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(productos);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Producto producto)
        {
            productos.Add(producto);
            return Ok(producto);
        }
    }
}