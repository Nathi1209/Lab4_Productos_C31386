using System.Collections.Generic;
using System.Linq;

namespace Lab4_Productos_C31386.Models
{
    public static class ProductoRepositorio
    {
        // Lista estática para mantener los datos en memoria mientras la app corre [cite: 8, 12]
        private static List<Producto> _productos = new List<Producto>();

        public static List<Producto> ObtenerTodos()
        {
            return _productos;
        }

        public static Producto ObtenerPorId(int id)
        {
            return _productos.FirstOrDefault(p => p.Id == id);
        }

        public static void Agregar(Producto p)
        {
            // Lógica simple para asignar un ID autoincremental
            p.Id = _productos.Count > 0 ? _productos.Max(x => x.Id) + 1 : 1;
            _productos.Add(p);
        }

        public static void Actualizar(Producto p)
        {
            var index = _productos.FindIndex(x => x.Id == p.Id);
            if (index != -1)
            {
                _productos[index] = p;
            }
        }

        public static void Eliminar(int id)
        {
            var producto = ObtenerPorId(id);
            if (producto != null)
            {
                _productos.Remove(producto);
            }
        }
    }
}