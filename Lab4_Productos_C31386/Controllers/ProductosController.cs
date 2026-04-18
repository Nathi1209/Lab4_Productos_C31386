using Microsoft.AspNetCore.Mvc;
using Lab4_Productos_C31386.Models;

namespace Lab4_Productos_C31386.Controllers
{
    public class ProductosController : Controller
    {
        // Muestra la lista de productos [cite: 12, 21]
        public IActionResult Index()
        {
            var lista = ProductoRepositorio.ObtenerTodos();
            return View(lista);
        }

        // GET: Muestra el formulario para crear [cite: 12]
        public IActionResult Crear()
        {
            return View();
        }

        // POST: Procesa los datos del formulario [cite: 12, 27]
        [HttpPost]
        public IActionResult Crear(Producto nuevoProducto)
        {
            // Verifica las Data Annotations [cite: 12, 27]
            if (ModelState.IsValid) // Verifica las Data Annotations [cite: 12, 27]
            {
                ProductoRepositorio.Agregar(nuevoProducto);
                return RedirectToAction("Index"); // Patrón PRG [cite: 26]
            }
            return View(nuevoProducto);
        }

        // Detalles del producto [cite: 12]
        public IActionResult Detalles(int id)
        {
            var producto = ProductoRepositorio.ObtenerPorId(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        // GET: Productos/Editar/5
        public IActionResult Editar(int id)
        {
            var producto = ProductoRepositorio.ObtenerPorId(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        // POST: Productos/Editar/5
        [HttpPost]
        public IActionResult Editar(Producto p)
        {
            if (ModelState.IsValid) // Validación obligatoria [cite: 27]
            {
                ProductoRepositorio.Actualizar(p);
                return RedirectToAction("Index"); // Redirección tras éxito [cite: 26]
            }
            return View(p);
        }

        // GET: Productos/Eliminar/5
        public IActionResult Eliminar(int id)
        {
            var producto = ProductoRepositorio.ObtenerPorId(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        // POST: Productos/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        public IActionResult ConfirmarEliminar(int id)
        {
            ProductoRepositorio.Eliminar(id);
            return RedirectToAction("Index"); // Redirección tras eliminar [cite: 12, 21]
        }


    }
}