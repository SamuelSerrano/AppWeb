using AppWeb.Data;
using AppWeb.Models;

namespace AppWeb.Repositories
{
    public class ProductoRepository : Repository<Producto>, IProductoRepository
    {
        public ProductoRepository(ApplicationDbContext context) : base(context) { }
    }
}
