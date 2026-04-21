using Microsoft.AspNetCore.Mvc;
using PracticaProgramacion.Models;
using System.Collections.Generic;
using System.Linq;

namespace PracticaProgramacion.Controllers
{
    public class ListadoController : Controller
    {
        private List<ProductosCredito> GetProductos()
        {
            return new List<ProductosCredito>
            {
                new ProductosCredito { Id = 1, Nombre = "Crédito Personal", Tea = 25.5m, ComisionPct = 2.0m, MinMeses = 6, MaxMeses = 60 },
                new ProductosCredito { Id = 2, Nombre = "Crédito Hipotecario", Tea = 8.5m, ComisionPct = 1.5m, MinMeses = 120, MaxMeses = 360 },
                new ProductosCredito { Id = 3, Nombre = "Crédito Vehicular", Tea = 15.0m, ComisionPct = 3.0m, MinMeses = 12, MaxMeses = 84 }
            };
        }

        private ProductosCredito GetProductoById(int id)
        {
            return GetProductos().FirstOrDefault(p => p.Id == id);
        }

        public IActionResult Productos()
        {
            var productos = GetProductos();
            return View(productos);
        }

        public IActionResult Simular(int id)
        {
            var producto = GetProductoById(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        public IActionResult Calcular(int id, decimal monto, int plazo)
        {
            var producto = GetProductoById(id);
            if (producto == null || plazo < producto.MinMeses || plazo > producto.MaxMeses || monto <= 0)
                return BadRequest("Datos inválidos");

            decimal teaAnual = producto.Tea / 100;
            decimal teaMensual = teaAnual / 12;
            decimal comision = monto * (producto.ComisionPct / 100);

            decimal r = teaMensual;
            int n = plazo;
            decimal cuota = monto * (r * (decimal)Math.Pow(1 + (double)r, n)) / ((decimal)Math.Pow(1 + (double)r, n) - 1);
            decimal costoTotal = cuota * n + comision;

            var resultado = new SimulacionViewModel
            {
                Producto = producto,
                Monto = monto,
                Plazo = plazo,
                CuotaMensual = cuota,
                Comision = comision,
                CostoTotal = costoTotal
            };

            return View("Resultado", resultado);
        }
    }
}