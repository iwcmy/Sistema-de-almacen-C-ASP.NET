using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AlmacenApp.Domain.Entities;
using AlmacenApp.Domain.Interfaces;
using AlmacenApp.Data.Context;

namespace AlmacenApp.Data.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AlmacenDbContext _context;

        public ProductoRepository(AlmacenDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            return await _context.Productos
                .Where(p => p.Activo)
                .ToListAsync();
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AgregarAsync(Producto producto)
        {
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var producto = await ObtenerPorIdAsync(id);
            if (producto != null)
            {
                producto.Activo = false; // Soft delete
                await _context.SaveChangesAsync();
            }
        }
    }
}
