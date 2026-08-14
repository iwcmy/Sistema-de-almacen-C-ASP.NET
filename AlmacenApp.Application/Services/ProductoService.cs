using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlmacenApp.Domain.Entities;
using AlmacenApp.Domain.Interfaces;
using AlmacenApp.Application.Interfaces;

namespace AlmacenApp.Application.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            return await _productoRepository.ObtenerTodosAsync();
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _productoRepository.ObtenerPorIdAsync(id);
        }

        public async Task CrearAsync(Producto producto)
        {
            ValidarProducto(producto);
            await _productoRepository.AgregarAsync(producto);
        }

        public async Task ActualizarAsync(Producto producto)
        {
            ValidarProducto(producto);
            await _productoRepository.ActualizarAsync(producto);
        }

        public async Task EliminarAsync(int id)
        {
            await _productoRepository.EliminarAsync(id);
        }

        // Reglas de negocio centralizadas en un solo lugar
        private void ValidarProducto(Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new ArgumentException("El nombre del producto es obligatorio.");

            if (producto.PrecioVenta < 0)
                throw new ArgumentException("El precio de venta no puede ser negativo.");

            if (producto.PrecioCompra < 0)
                throw new ArgumentException("El precio de compra no puede ser negativo.");

            if (producto.Stock < 0)
                throw new ArgumentException("El stock no puede ser negativo.");
        }
    }
}
