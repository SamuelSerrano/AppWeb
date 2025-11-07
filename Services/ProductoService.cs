using AppWeb.Models;
using AppWeb.Repositories;

namespace AppWeb.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repo;
        public ProductoService(IProductoRepository repo)
        {
            _repo = repo;
        }

        public async Task CreateAsync(Producto producto)
        {
            await _repo.AddAsync(producto);
            await _repo.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return;
            _repo.Remove(p);
            await _repo.SaveChangesAsync();
        }

        public async Task<IEnumerable<Producto>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Producto?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task UpdateAsync(Producto producto)
        {
            _repo.Update(producto);
            await _repo.SaveChangesAsync();
        }
    }
}
